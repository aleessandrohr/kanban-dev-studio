using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    // Modo com equipe (ADR-0030 a ADR-0032): quem trabalha em qual cartão e quanto rende.
    public partial class GameState
    {
        /// <summary>Equipe da partida; null no modo clássico.</summary>
        public TeamState Team { get; private set; }

        public bool HasTeam => Team != null;

        /// <summary>Antes de aplicar: a pessoa pode ir para o cartão?</summary>
        public AssignResult PreviewAssign(string developerId, string cardId)
        {
            if (!HasTeam || !CanAct) return AssignResult.UnknownDeveloper;

            var card = Board.Find(cardId);
            if (card == null) return AssignResult.CardNotInWork;
            return Team.Check(Team.Find(developerId), card, Board);
        }

        /// <summary>Põe a pessoa no cartão (realocação). Trocar no meio de uma etapa custa troca de contexto.</summary>
        public AssignResult Assign(string developerId, string cardId)
        {
            var check = PreviewAssign(developerId, cardId);
            if (check != AssignResult.Assigned) return check;

            var dev = Team.Find(developerId);
            var card = Board.Find(cardId);
            Team.Assign(dev, card, Board);
            var col = Board.Columns[card.ColumnIndex];
            bool offSkill = !Team.IsHome(dev, col);
            Log.Add(new LogEntry
            {
                Day = Day, Kind = LogKind.Assign, CardId = card.Id, Title = dev.Name,
                Message = $"{dev.Name} foi para \"{card.Title}\" em {col.Title}" + (offSkill ? " (fora da especialidade)." : ".")
            });

            Changed?.Invoke();
            return check;
        }

        void CreateTeam()
        {
            Team = Def.HasTeam ? new TeamState(Def.team) : null;
            workedToday.Clear();
        }

        /// <summary>Quando o cartão anda: quem estava nele fica livre; na coluna de trabalho nova, entra alguém livre da área.</summary>
        void UpdateStaffing(Card card, Column from, Column to)
        {
            if (!HasTeam) return;

            if (from.Kind == ColumnKind.Work) Team.ReleaseAll(card);
            if (to.Kind != ColumnKind.Work) return;

            var dev = Team.Members.Find(d => d.IsFree && Team.IsHome(d, to));
            if (dev != null) Team.Assign(dev, card, Board);
        }

        /// <summary>Trabalho do dia com equipe: cada cartão anda conforme quem está nele.</summary>
        void WorkColumnsWithTeam(DayReport report)
        {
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
            if (card.Remaining[stage] <= 0) return;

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
