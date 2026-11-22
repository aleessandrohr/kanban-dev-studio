using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Quanto cada acontecimento muda a moral (ADR-0034, ADR-0063). Os de equipe valem para todos; os de pessoa, só para quem viveu.</summary>
    public static class MoraleDeltas
    {
        // Equipe inteira
        public const int FastDelivery = 3;
        public const int OrganizedDay = 2;
        public const int CriticalOnTime = 5;
        public const int MoveError = -2;
        public const int CriticalMissed = -8;
        /// <summary>Por dia, para cada cartão pronto e parado há <see cref="WaitingDaysLimit"/> dias ou mais.</summary>
        public const int WaitingCard = -1;
        public const int WaitingDaysLimit = 3;

        // Cada pessoa
        /// <summary>Quem terminou a etapa do cartão.</summary>
        public const int StageDone = 2;
        /// <summary>Quem estava no cartão que atrasou.</summary>
        public const int Delayed = -3;
        /// <summary>Quem estava no cartão que travou por dependência.</summary>
        public const int Blocked = -3;
        /// <summary>Quem trabalhou no cartão que voltou como bug.</summary>
        public const int NewBug = -5;
        public const int OvertimePerPerson = -2;
        public const int TiredWork = -4;
        public const int Rest = 6;
        public const int VacationPerDay = 5;
    }

    // Ritmo sustentável (ADR-0033 a ADR-0036, ADR-0063): stamina, moral de cada pessoa, hora extra automática, folga,
    // faltas, férias e salário. Tudo aqui só vale com equipe; o modo clássico não passa por nenhum destes ganchos.
    public partial class GameState
    {
        readonly List<Developer> workedToday = new List<Developer>();

        /// <summary>Sorteios de faltas e férias, separados dos do quadro para não mudar atrasos, bugs e eventos.</summary>
        Random leaveRng;

        public bool UsesWeeklyAvailability => IsWeekly && Def.projectResults;

        public bool CanSetVacation(Developer dev) => UsesWeeklyAvailability && CanPlanRest && !IsFinalWeekDelivery
            && dev != null && !dev.OnVacation;

        public bool SetVacation(string developerId, bool scheduled)
        {
            var dev = HasTeam ? Team.Find(developerId) : null;
            if (!CanSetVacation(dev) || (dev.VacationStartsIn > 0) == scheduled) return false;
            Record("vacation", developerId, scheduled ? 1 : 0);
            dev.VacationStartsIn = scheduled ? 1 : 0;
            Changed?.Invoke();
            return true;
        }

        int WeeklyCapacityPercent(Developer dev) => dev.PartialAbsence || dev.Resting ? 80 : 100;

        void RollPartialAbsences(DayReport report)
        {
            if (!HasTeam || Team.Def.campaignWeeksPlayed + DaysPlayed < 2 || Team.Def.absenceChance <= 0) return;
            if (leaveRng.NextDouble() >= Team.Def.absenceChance) return;
            var available = Team.Members.FindAll(Team.CanWorkThisTurn);
            if (available.Count == 0) return;
            var dev = available[leaveRng.Next(available.Count)];
            dev.PartialAbsence = true;
            report.Absent.Add(dev);
            Log.Add(new LogEntry
            {
                Day = Day, Kind = LogKind.Setback, Title = GameText.Get("quadro.day_notices.falta"),
                Message = GameText.Format("quadro.availability.partial_absence", dev.Name, Day)
            });
        }

        double AbsenceChance(Developer dev) => Team.Def.absenceChance *
            (dev.Morale < TeamState.CrisisMoraleBelow ? 10 : dev.IsUnhappy ? 3 : 1);

        /// <summary>Custo do próximo dia: salários com equipe (ADR-0035), <c>dailyCost</c> no modo clássico.</summary>
        public int DailyCost => (HasTeam ? Team.DailyCost() : Def.dailyCost) +
            (IsWeekly && Credit != null ? Credit.InstallmentAt(DaysPlayed) : 0) + WeeklyOvertimeCost;

        int WeeklyOvertimeCost
        {
            get
            {
                if (!Def.progressiveContracts || !HasTeam || UsesWeeklyAvailability) return 0;
                int cost = 0;
                foreach (var person in Team.Members)
                    if (person.Overtime && !person.IsFree && Team.CanWorkThisTurn(person) && !person.Resting)
                        cost += Team.SalaryOf(person) / 4;
                return cost;
            }
        }

        /// <summary>
        /// Folga hoje (a única ação sobre a pessoa, ADR-0063): ela não trabalha, recupera stamina e moral e volta amanhã.
        /// Quem está de férias ou faltou não pode ser escalado nem dispensado.
        /// </summary>
        public bool SetRest(string developerId, bool on)
        {
            if (UsesWeeklyAvailability) return false;
            Record("rest", developerId, on ? 1 : 0);
            if (!HasTeam || !CanPlanRest) return false;
            var dev = Team.Find(developerId);
            if (dev == null || dev.Absent || dev.OnVacation) return false;

            dev.Resting = on;
            // Escala automática na hora (ADR-0069): quem folga sai do cartão, e outra pessoa livre da área assume.
            StaffNow();
            Changed?.Invoke();
            return true;
        }

        Developer EditableDeveloper(string id)
        {
            if (!HasTeam || !CanAct) return null;

            var dev = Team.Find(id);
            return dev == null || dev.Absent || dev.OnVacation ? null : dev;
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
        /// Depois do trabalho: stamina e moral de cada um, fim da folga e da falta, hora extra de quem atrasou,
        /// o calendário das férias e o sorteio de quem falta amanhã.
        /// </summary>
        void EndDayForTeam(DayReport report)
        {
            if (!HasTeam) return;

            foreach (var d in Team.Members)
            {
                bool wasExhausted = d.IsExhausted;
                RecoverOrTire(d);
                if (d.IsExhausted && !wasExhausted) report.Exhausted.Add(d);

                if (UsesWeeklyAvailability) d.AbsentLastWeek = d.PartialAbsence;
                d.Resting = d.Absent = d.PartialAbsence = false;
                d.Overtime = d.OvertimeNext;
                d.OvertimeNext = false;
                AdvanceVacation(d, report);
            }
            workedToday.Clear();
            if (!UsesWeeklyAvailability)
            {
                RollAbsences(report);
                RollVacation(report);
            }
        }

        void RecoverOrTire(Developer d)
        {
            var def = Team.Def;
            if (workedToday.Contains(d))
            {
                if (UsesWeeklyAvailability && d.IsTired) TeamState.ChangeMorale(d, MoraleDeltas.TiredWork);
                int cost = UsesWeeklyAvailability
                    ? 8 + Math.Min(4, 4 * d.LastPoints / Math.Max(1, def.pointsPerDay * WorkUnitsPerWeek))
                    : d.Overtime ? def.staminaOvertimeCost : def.staminaWorkCost;
                d.Stamina = TeamState.Clamp(d.Stamina - cost * Team.Tools.staminaCostPercent / 100 * Traits.Get(d.Def.trait).StaminaPercent / 100);
                if (d.Overtime) TeamState.ChangeMorale(d, MoraleDeltas.OvertimePerPerson);
                if (IsWeekly && d.Resting)
                {
                    d.Stamina = TeamState.Clamp(d.Stamina + def.staminaRestGain);
                    TeamState.ChangeMorale(d, MoraleDeltas.Rest);
                }
                return;
            }

            if (UsesWeeklyAvailability && d.OnVacation)
            {
                d.Stamina = Math.Max(80, d.Stamina);
                return;
            }

            if (UsesWeeklyAvailability)
            {
                d.Stamina = TeamState.Clamp(d.Stamina + 4);
                return;
            }

            bool resting = d.Resting || d.OnVacation;
            d.Stamina = TeamState.Clamp(d.Stamina + (resting ? def.staminaRestGain : def.staminaFreeGain) + Team.Tools.restGainBonus);
            if (d.Resting) TeamState.ChangeMorale(d, MoraleDeltas.Rest);
            if (d.OnVacation) TeamState.ChangeMorale(d, MoraleDeltas.VacationPerDay);
        }

        /// <summary>Conta os dias das férias: as marcadas chegam, as em curso terminam.</summary>
        void AdvanceVacation(Developer d, DayReport report)
        {
            if (d.OnVacation)
            {
                d.VacationDaysLeft--;
                if (!d.OnVacation) report.VacationEnded.Add(d);
                return;
            }
            if (d.VacationStartsIn <= 0) return;

            d.VacationStartsIn--;
            if (d.VacationStartsIn > 0) return;

            d.VacationDaysLeft = UsesWeeklyAvailability ? 1 : Team.Def.vacationDays;
            d.Overtime = false;
            if (!UsesWeeklyAvailability) Team.Release(d);
            report.VacationStarts.Add(d);
        }

        /// <summary>Cada pessoa pode faltar amanhã sem avisar; com a moral baixa, bem mais (ADR-0063).</summary>
        void RollAbsences(DayReport report)
        {
            foreach (var d in Team.Members)
            {
                if (d.OnVacation || d.VacationStartsIn > 0) continue;

                double chance = AbsenceChance(d);
                if (leaveRng.NextDouble() >= chance) continue;

                d.Absent = true;
                d.Overtime = false;
                Team.Release(d);
                report.Absent.Add(d);
                Log.Add(new LogEntry { Day = Day, Kind = LogKind.Setback, Title = "Falta", Message = d.Name + (" " + GameText.Get("quadro.game_state_wellbeing.nao_vem_amanha")) });
            }
        }

        /// <summary>Uma pessoa por vez marca férias, com aviso: dá tempo de o jogador se planejar (ADR-0063).</summary>
        void RollVacation(DayReport report)
        {
            if (Team.Members.Exists(d => d.OnVacation || d.VacationStartsIn > 0)) return;
            if (leaveRng.NextDouble() >= Team.Def.vacationChance) return;

            var free = Team.Members.FindAll(d => !d.Absent && !vacationTaken.Contains(d.Id));
            if (free.Count == 0) return;

            var dev = free[leaveRng.Next(free.Count)];
            // Marcadas hoje: o jogador tem os próximos dias de aviso; as férias começam no dia seguinte a eles.
            dev.VacationStartsIn = Team.Def.vacationNotice;
            vacationTaken.Add(dev.Id);
            report.VacationBooked.Add(dev);
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Setback, Title = GameText.Get("quadro.game_state_wellbeing.ferias"), Message = dev.Name + (" " + GameText.Get(IsWeekly ? "quadro.week.vacation_booked" : "quadro.game_state_wellbeing.sai_de_ferias_no_dia") + " ") + (Day + 1 + dev.VacationStartsIn) + "." });
        }

        readonly HashSet<string> vacationTaken = new HashSet<string>();

        /// <summary>Dia em que as férias marcadas começam, visto do dia atual (0 = nenhuma marcada).</summary>
        public int VacationStartDay(Developer d) => d.VacationStartsIn > 0 ? Day + d.VacationStartsIn : 0;

        /// <summary>Último dia das férias em curso (0 = não está de férias).</summary>
        public int VacationEndDay(Developer d) => d.OnVacation ? Day + d.VacationDaysLeft - 1 : 0;

        void ResetLeave()
        {
            leaveRng = new Random(Seed ^ 0x2F6B);
            vacationTaken.Clear();
        }
    }
}
