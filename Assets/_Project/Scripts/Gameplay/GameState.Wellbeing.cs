using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    // Ritmo sustentável (ADR-0033 a ADR-0036, ADR-0063): energia de cada pessoa, hora extra automática, folga,
    // faltas, férias e salário. Tudo aqui só vale com equipe; o modo clássico não passa por nenhum destes ganchos.
    public partial class GameState
    {
        readonly List<Developer> workedToday = new List<Developer>();

        /// <summary>Sorteios de faltas e férias, separados dos do quadro para não mudar atrasos, bugs e eventos.</summary>
        Random leaveRng;
        int absenceWeek;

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

        void RevealWeeklyAbsence()
        {
            if (!UsesWeeklyAvailability || !HasTeam || IsFinalWeekDelivery || absenceWeek == Day ||
                Team.Def.campaignWeeksPlayed + DaysPlayed < 2 || Team.Def.absenceChance <= 0) return;
            absenceWeek = Day;
            if (leaveRng.NextDouble() >= Team.Def.absenceChance) return;
            var available = Team.Members.FindAll(Team.CanWorkThisTurn);
            if (available.Count == 0) return;
            var dev = available[leaveRng.Next(available.Count)];
            dev.PartialAbsence = true;
            Log.Add(new LogEntry
            {
                Day = Day, Kind = LogKind.Setback, Title = GameText.Get("quadro.day_notices.falta"),
                Message = GameText.Format("quadro.availability.partial_absence", dev.Name, Day)
            });
        }

        double AbsenceChance(Developer dev) => Team.Def.absenceChance;

        /// <summary>Custo do próximo dia: salários com equipe (ADR-0035), <c>dailyCost</c> no modo clássico.</summary>
        public int DailyCost => (HasTeam ? Team.DailyCost() : Def.dailyCost) + WeeklyOvertimeCost;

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
        /// Folga hoje (a única ação sobre a pessoa, ADR-0063): ela não trabalha, recupera energia e volta amanhã.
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

        /// <summary>Cartão pronto esquecido: conta os dias parados.</summary>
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
            }
        }

        /// <summary>
        /// Depois do trabalho: a energia de cada um, fim da folga e da falta, hora extra de quem atrasou,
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
            else BookAutomaticVacation(report);
        }

        /// <summary>Abaixo disto, com férias automáticas (beta.76), a pessoa sem cartão sai de férias na semana seguinte.</summary>
        public const int AutoVacationBelow = 40;

        /// <summary>
        /// Férias automáticas: uma pessoa por semana, a de menos energia entre as que estão
        /// abaixo de <see cref="AutoVacationBelow"/>, sem cartão e sem férias marcadas. Nos contratos novos, exige cobertura na área.
        /// </summary>
        void BookAutomaticVacation(DayReport report)
        {
            if (!Team.Tools.autoVacation || !CanPlanRest || IsFinalWeekDelivery) return;
            if (Team.Members.Exists(d => d.VacationStartsIn > 0 || d.OnVacation)) return;

            Developer tired = null;
            foreach (var d in Team.Members)
                if (d.Stamina < AutoVacationBelow && d.IsFree
                    && (!Def.revisedContractRules || Team.Members.Exists(other => other != d
                        && other.Def.skill == d.Def.skill && Team.CanWorkThisTurn(other)
                        && !other.OnVacation && other.VacationStartsIn == 0))
                    && (tired == null || d.Stamina < tired.Stamina)) tired = d;
            if (tired == null) return;

            tired.VacationStartsIn = 1;
            report.VacationBooked.Add(tired);
        }

        void RecoverOrTire(Developer d)
        {
            var def = Team.Def;
            if (workedToday.Contains(d))
            {
                int cost = UsesWeeklyAvailability
                    ? 8 + Math.Min(4, 4 * d.LastPoints / Math.Max(1, def.pointsPerDay * WorkUnitsPerWeek))
                    : d.Overtime ? def.staminaOvertimeCost : def.staminaWorkCost;
                d.Stamina = TeamState.Clamp(d.Stamina - cost * Team.Tools.staminaCostPercent / 100 * Traits.Get(d.Def.trait).StaminaPercent / 100);
                if (IsWeekly && d.Resting) d.Stamina = TeamState.Clamp(d.Stamina + def.staminaRestGain);
                return;
            }


            if (UsesWeeklyAvailability)
            {
                int recovery = Def.contractRulesVersion >= OfficeContent.SingleDeliveryRules ? Team.Tools.restGainBonus : 0;
                d.Stamina = d.OnVacation
                    ? TeamState.Clamp(Math.Max(80, d.Stamina) + recovery)
                    : TeamState.Clamp(d.Stamina + 4 + recovery);
                return;
            }

            bool resting = d.Resting || d.OnVacation;
            d.Stamina = TeamState.Clamp(d.Stamina + (resting ? def.staminaRestGain : def.staminaFreeGain) + Team.Tools.restGainBonus);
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

        /// <summary>Cada pessoa pode faltar amanhã sem avisar (ADR-0063).</summary>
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
            absenceWeek = 0;
            vacationTaken.Clear();
        }
    }
}
