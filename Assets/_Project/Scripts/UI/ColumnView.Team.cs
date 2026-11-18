using System;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.UI
{
    // Modo com equipe (ADR-0030, ADR-0031): a faixa da coluna mostra as pessoas reais, não as vagas de WIP.
    public partial class ColumnView
    {
        RectTransform crewStrip;
        TeamState team;
        Board board;
        Action<Developer> developerClicked;
        readonly List<string> shownIds = new List<string>();

        /// <summary>Liga a faixa da equipe ao modelo: quem está em cartão desta coluna, ou livre e desta área.</summary>
        /// <param name="onStaffToggle">Clique no botão Manual/Automático da coluna (ADR-0068).</param>
        public void UseTeam(TeamState teamState, Board boardState, Action<Developer> onClick, Action<Column> onStaffToggle = null)
        {
            team = teamState;
            board = boardState;
            developerClicked = onClick;
            staffToggled = onStaffToggle;
            ClearWorkers();
            BuildStaffToggle();
        }

        // ---- Escala manual ou automática (ADR-0068) ----------------------------------------------

        Action<Column> staffToggled;
        Ui.UiButton staffToggle;

        /// <summary>Botão no canto da faixa da equipe: "MANUAL" (amarelo se dá para trocar, apagado sem a melhoria) ou "AUTO".</summary>
        void BuildStaffToggle()
        {
            if (crewStrip == null || staffToggle != null) return;

            staffToggle = Ui.Button("StaffMode" + Column.Id, crewStrip, "", Ui.ButtonStyle.Ghost, () => staffToggled?.Invoke(Column), 11);
            staffToggle.Rect.Place(new Vector2(1, 1), new Vector2(-4, -6), new Vector2(74, 22));
            staffToggle.Rect.SetAsLastSibling();
        }

        void RefreshStaffToggle()
        {
            if (staffToggle == null) return;

            var role = TeamState.RoleOf(Column);
            bool auto = team.IsAuto(role), can = team.CanAutomate(role);
            // Curto para caber na coluna estreita; o clique explica o modo e onde está a melhoria.
            staffToggle.Label.text = auto ? "AUTO" : "MANUAL";
            staffToggle.Label.color = auto ? Theme.Ok : can ? Theme.Safety : Theme.TextMuted;
            staffToggle.Rect.SetAsLastSibling();
        }

        void SyncTeamCrew()
        {
            if (crewStrip == null) return;

            var shown = team.Members.FindAll(IsShownHere);
            if (!IsSameList(shown)) RebuildTeamSlots(shown);

            RefreshStaffToggle();
            for (int i = 0; i < shown.Count; i++)
                ShowDeveloper(workers[i], shown[i]);
        }

        /// <summary>Cada pessoa fica sempre na coluna da própria área (ADR-0063): ninguém troca de área.</summary>
        bool IsShownHere(Developer d) => team.HomeColumn(d, board) == Column;

        bool IsSameList(List<Developer> shown)
        {
            if (shown.Count != shownIds.Count) return false;

            RefreshStaffToggle();
            for (int i = 0; i < shown.Count; i++)
                if (shown[i].Id != shownIds[i]) return false;
            return true;
        }

        void RebuildTeamSlots(List<Developer> shown)
        {
            ClearWorkers();
            int n = Mathf.Max(1, shown.Count);
            RefreshStaffToggle();
            for (int i = 0; i < shown.Count; i++)
            {
                var dev = shown[i];
                var slot = Ui.Rect("Slot" + i, crewStrip);
                slot.Anchor(i / (float)n, 0, (i + 1) / (float)n, 1);
                var w = WorkerView.Create(slot, dev.Def.appearance, 4, true);
                w.Rect.Place(new Vector2(0.5f, 0), new Vector2(0, 2), w.Rect.sizeDelta);
                w.SetClickable(true);
                w.Clicked += () => developerClicked?.Invoke(dev);
                workers.Add(w);
                shownIds.Add(dev.Id);
            }
        }

        /// <summary>
        /// Fim do dia (ADR-0065): "+XP" sobe da cabeça de quem concluiu etapa, e quem ficou pronto para promover
        /// ganha o aviso dourado. Devolve se alguém daqui ficou pronto (para o som).
        /// </summary>
        public bool ShowXp(DayReport report)
        {
            if (team == null) return false;

            bool ready = false;
            for (int i = 0; i < workers.Count && i < shownIds.Count; i++)
            {
                int xp = 0;
                foreach (var g in report.Xp)
                    if (g.Developer.Id == shownIds[i]) xp += g.Amount;
                if (xp > 0) workers[i].FloatText("+" + xp + " XP", Theme.Safety, i * 0.12f);
                // Promover só existe na campanha (RH do escritório).
                if (GameSession.OfficeRun && report.ReadyToPromote.Exists(d => d.Id == shownIds[i]))
                {
                    workers[i].FloatText("PRONTO P/ PROMOVER", Theme.Ok, 1.2f + i * 0.12f, 13);
                    ready = true;
                }
            }
            return ready;
        }

        void ClearWorkers()
        {
            foreach (var w in workers) Destroy(w.transform.parent.gameObject);
            workers.Clear();
            shownIds.Clear();
        }

        /// <summary>
        /// Nome, as duas barras e o estado da pessoa (ADR-0063). O cartão não aparece: quem pega cada um o jogo decide
        /// ao encerrar o dia, e o perfil conta o que a pessoa fez.
        /// </summary>
        void ShowDeveloper(WorkerView w, Developer d)
        {
            w.SetName(d.Name + " · " + SeniorityTag(d.Def.seniority));
            w.SetSelected(false);
            w.SetWellbeing(d.Stamina, d.Morale);

            if (d.OnVacation) w.Set(Pose.Absent, "FÉRIAS", Theme.Steel);
            else if (d.Absent) w.Set(Pose.Absent, "FALTOU", Theme.Error);
            else if (d.Resting) w.Set(Pose.Idle, "FOLGA", Theme.Ok);
            else if (Column.Stopped) w.Set(Pose.Stuck, "SEM AMBIENTE", Theme.Error);
            else if (d.Overtime) w.Set(WorkPose(d), LastWork(d, "HORA EXTRA"), Theme.Safety);
            // Exausto (abaixo de 25) troca a pose (ADR-0033); cansado e infeliz só mostram o aviso no texto.
            else if (d.IsTired) w.Set(d.IsExhausted ? Pose.Tired : WorkPose(d), LastWork(d, Texts.Get(d.IsExhausted ? "crew.exhausted" : "crew.tired")), Theme.Partial);
            else if (d.IsUnhappy) w.Set(Pose.Stuck, LastWork(d, "DESANIMADO"), Theme.Partial);
            else if (d.VacationStartsIn > 0) w.Set(WorkPose(d), "FÉRIAS EM " + d.VacationStartsIn + " D", Theme.Partial);
            // Escala manual (ADR-0068): quem está livre fica em destaque, esperando o jogador escolher o cartão.
            else if (d.IsFree && !team.IsAuto(Column)) w.Set(Pose.Idle, "LIVRE · ATRIBUIR", Theme.Safety);
            else if (!d.IsFree && !team.IsAuto(Column)) w.Set(WorkPose(d), "EM " + d.CardId + " · " + team.PerformancePercentOf(d) + "%", Theme.Text);
            else if (d.LastCardId != null) w.Set(WorkPose(d), LastWork(d, team.PerformancePercentOf(d) + "%"), Theme.Text);
            else w.Set(Pose.Idle, "SEM CARTÃO · " + team.PerformancePercentOf(d) + "%", Theme.TextMuted);
        }

        /// <summary>O que a pessoa fez no último dia (ADR-0063): cartão e pontos, seguido do estado.</summary>
        static string LastWork(Developer d, string state) =>
            d.LastCardId == null ? state : d.LastCardId + " +" + d.LastPoints + " · " + state;

        /// <summary>Quem trabalha com IA ganha a tela cor de aço (ADR-0037).</summary>
        static Pose WorkPose(Developer d) => d.UsingAi ? Pose.AiWork : Pose.Work;


        /// <summary>
        /// Rosto no cartão: quem trabalhou nele no último dia (ADR-0063). Puxar não escala ninguém; o rosto aparece
        /// depois de encerrar o dia e some quando o cartão muda de etapa.
        /// </summary>
        int TeamMemberOf(Card card)
        {
            // Escala manual (ADR-0068): o rosto é de quem o jogador pôs no cartão, já antes de encerrar o dia.
            bool manual = !team.IsAuto(board.Columns[card.ColumnIndex]);
            var dev = team.Members.Find(d => (manual || d.LastCardId == card.Id) && d.CardId == card.Id && !d.Helping);
            dev ??= team.Members.Find(d => (manual || d.LastCardId == card.Id) && d.CardId == card.Id);
            return dev != null ? dev.Def.appearance : -1;
        }

        internal static string SeniorityTag(Seniority s)
        {
            switch (s)
            {
                case Seniority.Junior: return "JR";
                case Seniority.Senior: return "SR";
                case Seniority.TechLead: return "TL";
                default: return "PL";
            }
        }
    }
}
