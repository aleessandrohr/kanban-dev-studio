using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Quanto cada acontecimento muda a moral da equipe (ADR-0034).</summary>
    public static class MoraleDeltas
    {
        public const int FastDelivery = 3;
        public const int OrganizedDay = 2;
        public const int CriticalOnTime = 5;
        public const int MoveError = -2;
        public const int NewBug = -3;
        public const int CriticalMissed = -8;
        public const int OvertimePerPerson = -2;
        /// <summary>Por dia, para cada cartão pronto e parado há <see cref="WaitingDaysLimit"/> dias ou mais.</summary>
        public const int WaitingCard = -1;
        public const int WaitingDaysLimit = 3;
    }

    // Ritmo sustentável (Fase 7: ADR-0033 a ADR-0036): stamina, hora extra, descanso, moral e salário.
    // Tudo aqui só vale com equipe; o modo clássico não passa por nenhum destes ganchos.
    public partial class GameState
    {
        readonly List<Developer> workedToday = new List<Developer>();

        /// <summary>Custo do próximo dia: salários com equipe (ADR-0035), <c>dailyCost</c> no modo clássico.</summary>
        public int DailyCost => HasTeam ? Team.DailyCost() : Def.dailyCost;

        /// <summary>Hora extra pedida no menu da pessoa (ADR-0062): vale todo dia até desligar. Tira a folga, se houver.</summary>
        public bool SetOvertime(string developerId, bool on)
        {
            var dev = EditableDeveloper(developerId);
            if (dev == null) return false;

            dev.Overtime = on;
            if (on) dev.Resting = false;
            Restaff();
            Changed?.Invoke();
            return true;
        }

        /// <summary>Folga hoje: a pessoa não trabalha, recupera stamina e volta amanhã. Tira a hora extra; o cartão passa para outra pessoa.</summary>
        public bool SetRest(string developerId, bool on)
        {
            var dev = EditableDeveloper(developerId);
            if (dev == null) return false;

            dev.Resting = on;
            if (on) dev.Overtime = false;
            Restaff();
            Changed?.Invoke();
            return true;
        }

        Developer EditableDeveloper(string id)
        {
            if (!HasTeam || !CanAct) return null;

            var dev = Team.Find(id);
            return dev == null || dev.Absent ? null : dev;
        }

        void ChangeMorale(int delta)
        {
            if (HasTeam) Team.ChangeMorale(delta);
        }

        /// <summary>Entrega rápida e crítico no prazo animam a equipe.</summary>
        void ScoreDeliveryMorale(Card card, MoveOutcome outcome)
        {
            if (!HasTeam || card.Def.rework) return;

            if (outcome.FastCycle) ChangeMorale(MoraleDeltas.FastDelivery);
            if (card.IsCritical && !card.MissedDue) ChangeMorale(MoraleDeltas.CriticalOnTime);
        }

        /// <summary>Cartão pronto esquecido: conta os dias parados e cobra moral a partir do limite.</summary>
        void TrackWaitingCards(DayReport report)
        {
            if (!HasTeam) return;

            foreach (var card in Board.AllCards)
            {
                if (!report.Waiting.Contains(card))
                {
                    card.WaitingDays = 0;
                    continue;
                }
                card.WaitingDays++;
                if (card.WaitingDays >= MoraleDeltas.WaitingDaysLimit) ChangeMorale(MoraleDeltas.WaitingCard);
            }
        }

        /// <summary>
        /// Depois do trabalho: stamina de cada um, moral da hora extra, fim das escolhas do dia e,
        /// com moral em crise, o sorteio de quem falta amanhã.
        /// </summary>
        void EndDayForTeam(DayReport report)
        {
            if (!HasTeam) return;

            var def = Team.Def;
            foreach (var d in Team.Members)
            {
                bool wasExhausted = d.IsExhausted;
                bool worked = workedToday.Contains(d);
                if (worked)
                    d.Stamina = TeamState.Clamp(d.Stamina - (d.Overtime ? def.staminaOvertimeCost : def.staminaWorkCost) * Team.Tools.staminaCostPercent / 100 *
                        Traits.Get(d.Def.trait).StaminaPercent / 100);
                else
                    d.Stamina = TeamState.Clamp(d.Stamina + (d.Resting ? def.staminaRestGain : def.staminaFreeGain) + Team.Tools.restGainBonus);
                if (d.Overtime && worked) ChangeMorale(MoraleDeltas.OvertimePerPerson);
                if (d.IsExhausted && !wasExhausted) report.Exhausted.Add(d);
                // A hora extra continua até o jogador desligar (ADR-0062); folga e falta valem um dia.
                d.Resting = d.Absent = false;
            }
            workedToday.Clear();
            RollAbsence(report);
        }

        void RollAbsence(DayReport report)
        {
            if (Team.Morale >= TeamState.CrisisMoraleBelow || rng.NextDouble() >= Team.Def.absenceChance) return;

            var dev = Team.Members[rng.Next(Team.Members.Count)];
            dev.Absent = true;
            string text = dev.Name + " não vem amanhã: a moral da equipe está muito baixa. O cartão fica parado se ninguém assumir.";
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Setback, Title = "Falta", Message = text });
            report.Setbacks.Add(new SetbackResult { Title = "FALTA NA EQUIPE", Text = text });
        }
    }
}
