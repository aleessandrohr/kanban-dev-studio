using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    // Modo com equipe (ADR-0030, ADR-0062): o jogo escala quem trabalha em cada cartão; o limite de WIP das
    // colunas de trabalho é o tamanho da equipe da área; cartões podem depender de outros sem avisar.
    public partial class GameState
    {
        /// <summary>Equipe da partida; null no modo clássico.</summary>
        public TeamState Team { get; private set; }

        public bool HasTeam => Team != null;

        void CreateTeam()
        {
            Team = Def.HasTeam ? new TeamState(Def.team) : null;
            workedToday.Clear();
            if (!HasTeam) return;

            // WIP = pessoas da área (ADR-0062): Code Review conta quem desenvolve; Deploy, quem testa.
            foreach (var col in Board.Columns)
                if (col.Kind == ColumnKind.Work) col.WipLimit = System.Math.Max(1, Team.AreaCount(col.Area));
        }

        /// <summary>Refaz o arranjo da equipe depois de qualquer mudança no quadro ou nas pessoas.</summary>
        void Restaff()
        {
            if (HasTeam) Team.Staff(Board);
        }

        /// <summary>Quando o cartão sai de uma coluna de trabalho, quem estava nele fica livre; depois a equipe se rearranja.</summary>
        void UpdateStaffing(Card card, Column from)
        {
            if (!HasTeam) return;

            if (from.Kind == ColumnKind.Work) Team.ReleaseAll(card);
            Restaff();
        }

        /// <summary>Trabalho do dia com equipe: cada cartão anda conforme quem está nele.</summary>
        void WorkColumnsWithTeam(DayReport report)
        {
            Restaff();
            foreach (var col in Board.Columns)
            {
                if (col.Kind != ColumnKind.Work) continue;

                if (col.Stopped)
                {
                    col.Stopped = false;
                    continue;
                }

                foreach (var card in col.Cards)
                    WorkCardWithTeam(card, col, report);
            }

            foreach (var d in Team.Members)
                if (!d.IsFree && d.WorksToday) d.SwitchedContext = false;
        }

        void WorkCardWithTeam(Card card, Column col, DayReport report)
        {
            int stage = col.WorkStage;
            if (card.Remaining[stage] <= 0 || card.IsBlocked) return;

            var devs = Team.WorkingOn(card);
            if (devs.Count == 0)
            {
                report.Unstaffed.Add(card);
                return;
            }
            workedToday.AddRange(devs);
            MarkAiWork(card, devs, col);

            int points = GetTeamOutput(devs, card);
            int perDay = Team.Def.pointsPerDay;
            bool finishesToday = card.Remaining[stage] == 1 && card.Points[stage] + points >= perDay;
            if (finishesToday && TryBlock(card, col, devs, report)) return;
            if (finishesToday && RollDelay(card, col))
            {
                report.Delayed.Add(card);
                return;
            }

            card.Delayed = false;
            card.Points[stage] += points;
            while (card.Points[stage] >= perDay && card.Remaining[stage] > 0)
            {
                card.Points[stage] -= perDay;
                card.Remaining[stage]--;
            }
            report.Progressed++;
            // Quem desenvolve (ou revisa) define o risco de bug; teste e deploy não acrescentam.
            if (col.Area == Skill.Development) card.BugModifier = System.Math.Max(card.BugModifier, Team.GetBugModifier(devs, card, Board));
            if (card.Remaining[stage] > 0) return;

            card.Points[stage] = 0;
            foreach (var d in devs) d.StagesDone++;
            report.Finished.Add(card);
        }

        // ---- Dependências escondidas (ADR-0062) ----------------------------------------------

        /// <summary>
        /// No último ponto do desenvolvimento, o cartão que depende de outro ainda não desenvolvido trava:
        /// o trabalho do dia fica a um ponto do fim, a equipe sai dele e ele ocupa a vaga até destravar.
        /// </summary>
        bool TryBlock(Card card, Column col, List<Developer> devs, DayReport report)
        {
            if (col.WorkStage != 0 || IsDependencyMet(card)) return false;

            var dep = Board.Find(card.Def.dependsOn);
            card.Points[0] = Team.Def.pointsPerDay - 1;
            card.BlockedBy = dep.Id;
            card.DependencyKnown = true;
            report.Blocked.Add(card);
            report.Progressed++;
            string text = Names(devs) + (devs.Count > 1 ? " não conseguiram" : " não conseguiu") + " concluir \"" + card.Title + "\": precisa que \"" + dep.Title + "\" (" + dep.Id +
                          ") esteja desenvolvido antes. O cartão fica travado ocupando a vaga de " + col.Title + " até lá.";
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Delay, CardId = card.Id, Title = "Dependência", Message = text });
            report.Setbacks.Add(new SetbackResult { Title = "DEPENDÊNCIA", Text = text, Card = card });
            foreach (var d in devs) Team.Release(d);
            return true;
        }

        /// <summary>A dependência terminou o desenvolvimento (ou não existe neste quadro).</summary>
        bool IsDependencyMet(Card card)
        {
            var dep = Board.Find(card.Def.dependsOn);
            return dep == null || dep.Remaining[0] == 0;
        }

        /// <summary>No começo do dia de trabalho, destrava quem já pode terminar.</summary>
        void Unblock(DayReport report)
        {
            if (!HasTeam) return;

            foreach (var card in Board.AllCards)
            {
                if (!card.IsBlocked || !IsDependencyMet(card)) continue;

                card.BlockedBy = null;
                report?.Unblocked.Add(card);
            }
        }

        static string Names(List<Developer> devs)
        {
            var names = new List<string>();
            foreach (var d in devs) names.Add(d.Name);
            return string.Join(" e ", names);
        }

        int GetTeamOutput(List<Developer> devs, Card card)
        {
            int points = 0;
            for (int i = 0; i < devs.Count; i++)
                points += Team.GetOutput(devs[i], card, Board, i > 0);
            CountToolPoints(points, Board.Columns[card.ColumnIndex]);
            return points;
        }
    }
}
