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
        Func<string> selectedDeveloper;
        readonly List<string> shownIds = new List<string>();

        /// <summary>Liga a faixa da equipe ao modelo: quem está em cartão desta coluna, ou livre e desta área.</summary>
        public void UseTeam(TeamState teamState, Board boardState, Action<Developer> onClick, Func<string> selected)
        {
            team = teamState;
            board = boardState;
            developerClicked = onClick;
            selectedDeveloper = selected;
            ClearWorkers();
        }

        void SyncTeamCrew()
        {
            if (crewStrip == null) return;

            var shown = team.Members.FindAll(IsShownHere);
            if (!IsSameList(shown)) RebuildTeamSlots(shown);

            string selected = selectedDeveloper?.Invoke();
            for (int i = 0; i < shown.Count; i++)
                ShowDeveloper(workers[i], shown[i], shown[i].Id == selected);
        }

        bool IsShownHere(Developer d)
        {
            if (d.IsFree) return team.HomeColumn(d, board) == Column;

            var card = board.Find(d.CardId);
            return card != null && card.ColumnIndex == Column.Index;
        }

        bool IsSameList(List<Developer> shown)
        {
            if (shown.Count != shownIds.Count) return false;

            for (int i = 0; i < shown.Count; i++)
                if (shown[i].Id != shownIds[i]) return false;
            return true;
        }

        void RebuildTeamSlots(List<Developer> shown)
        {
            ClearWorkers();
            int n = Mathf.Max(1, shown.Count);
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

        void ClearWorkers()
        {
            foreach (var w in workers) Destroy(w.transform.parent.gameObject);
            workers.Clear();
            shownIds.Clear();
        }

        void ShowDeveloper(WorkerView w, Developer d, bool selected)
        {
            w.SetName(d.Name + " · " + SeniorityTag(d.Def.seniority));
            w.SetSelected(selected);
            w.SetStamina(d.Stamina);

            var card = d.IsFree ? null : board.Find(d.CardId);
            bool offSkill = card != null && !team.IsHome(d, Column);
            int stage = Column.WorkStage;

            if (selected) w.Set(Pose.Idle, "ESCOLHA O CARTÃO", Theme.Safety);
            else if (d.Absent) w.Set(Pose.Absent, "FALTOU", Theme.Error);
            else if (d.Resting) w.Set(Pose.Idle, "DESCANSO", Theme.Ok);
            else if (Column.Stopped) w.Set(Pose.Stuck, "SEM AMBIENTE", Theme.Error);
            else if (card == null) w.Set(Pose.Idle, "LIVRE", Theme.TextMuted);
            // Exausto (abaixo de 25) troca a pose (ADR-0033); só cansado mostra o aviso no texto.
            else if (d.IsTired && card.Remaining[stage] > 0)
                w.Set(d.IsExhausted ? Pose.Tired : WorkPose(d), card.Id + " · " + Texts.Get(d.IsExhausted ? "crew.exhausted" : "crew.tired"), Theme.Partial);
            else if (d.Overtime && card.Remaining[stage] > 0) w.Set(WorkPose(d), card.Id + " · HORA EXTRA", Theme.Safety);
            else if (card.Delayed) w.Set(Pose.Stuck, card.Id + " TRAVOU", Theme.Error);
            else if (card.Remaining[stage] == 0) w.Set(Pose.Happy, card.Id + " PRONTO", Theme.Ok);
            else w.Set(WorkPose(d), card.Id + (offSkill ? " · FORA" : "") + (d.UsingAi ? " · IA" : ""), offSkill ? Theme.Partial : d.UsingAi ? Theme.Steel : Theme.Text);
        }

        /// <summary>Quem trabalha com IA ganha a tela cor de aço (ADR-0037).</summary>
        static Pose WorkPose(Developer d) => d.UsingAi ? Pose.AiWork : Pose.Work;

        int TeamMemberOf(Card card)
        {
            var devs = team.On(card);
            return devs.Count > 0 ? devs[0].Def.appearance : -1;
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
