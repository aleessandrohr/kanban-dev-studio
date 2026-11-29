using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Eventos da campanha (ADR-0106, etapa 2): o catálogo sorteado nas semanas, o limite pelo porte, os efeitos que
    /// mudam o contrato (prazo, valor, risco de bug) e as falas da equipe e do cliente que nascem do quadro.
    /// </summary>
    public partial class GameState
    {
        /// <summary>Chance de um evento do catálogo numa semana em que cabe uma decisão.</summary>
        public static double CampaignEventChance = 0.4;

        /// <summary>Semanas por evento com escolha, pelo porte (a Startup tem no máximo 2 por contrato).</summary>
        static readonly int[] WeeksPerDecision = { 0, 5, 5, 4, 3, 3 };

        Random eventRng;
        int choiceEventsRaised, deadlineBonus, contractValueDelta;

        /// <summary>Chance de bug no resto do contrato, em % (100 = sem mudança), pelas escolhas dos eventos.</summary>
        public int BugRiskPercent { get; private set; } = 100;

        /// <summary>Quanto as escolhas somaram ao valor do contrato (aditivos pagos contam à parte).</summary>
        public int ContractValueDelta => contractValueDelta;

        /// <summary>Semanas que o cliente acrescentou ao prazo original nas escolhas.</summary>
        public int DeadlineBonusWeeks => deadlineBonus;

        /// <summary>O prazo original do contrato com as semanas que o cliente concedeu nos eventos.</summary>
        public int ContractDeadline => Def.totalDays + deadlineBonus;

        /// <summary>Eventos com escolha no contrato: de 1 a 2 na Startup até 1 a cada 3 semanas na Multinacional.</summary>
        public int DecisionLimit
        {
            get
            {
                if (!Def.tradeOffEvents || Def.campaignTier < 0) return int.MaxValue;
                int tier = Math.Min(Def.campaignTier, WeeksPerDecision.Length - 1);
                if (tier == 0) return 2;
                return Math.Max(2, Def.totalDays / WeeksPerDecision[tier]);
            }
        }

        public int DecisionsRaised => choiceEventsRaised;

        void ResetCampaignEvents()
        {
            deadlineBonus = contractValueDelta = choiceEventsRaised = 0;
            BugRiskPercent = 100;
            eventRng = new Random(unchecked(Seed * 7919 + 17));
            queueWaitWeeks.Clear();
            idleWeeks.Clear();
            agingAsked.Clear();
            voicedWaits.Clear();
            lastBottleneckVoice = -99;
            praised = false;
        }

        /// <summary>Efeitos que mudam o contrato, não o quadro.</summary>
        void ApplyContractEffect(EventOptionDef opt)
        {
            switch (opt.effect)
            {
                case EventEffect.ExtendDeadline:
                    deadlineBonus += opt.effectAmount;
                    break;
                case EventEffect.ChangeContractValue:
                    contractValueDelta += opt.effectAmount;
                    break;
                case EventEffect.BugRisk:
                    BugRiskPercent = Math.Max(10, BugRiskPercent * (100 + opt.effectAmount) / 100);
                    break;
            }
        }

        /// <summary>Sorteia um evento do catálogo quando cabe uma decisão nesta semana.</summary>
        bool CheckCampaignEvents()
        {
            if (Def.campaignEvents == null || Def.campaignEvents.Length == 0 || !IsWeekly || Day < 2) return false;
            if (eventRng.NextDouble() >= CampaignEventChance) return false;

            var candidates = new List<(EventDef ev, Card target)>();
            foreach (var ev in Def.campaignEvents)
            {
                if (ev == null || firedEvents.Contains(ev.id)) continue;
                if (ev.injectCard != null && (!CanAddContractCard || Board.Find(ev.injectCard.id) != null)) continue;
                var target = Rules.PickTarget(Board, ev.target);
                if (ev.target != EventTarget.None && target == null) continue;
                if (Def.contextualCampaignEvents && !FitsCurrentContract(ev, target)) continue;
                candidates.Add((ev, target));
            }
            if (candidates.Count == 0) return false;

            // As melhorias reduzem a chance dos eventos ligados a elas: o peso cai e sobra mais semana sem evento.
            double roll = eventRng.NextDouble() * candidates.Count * 100;
            foreach (var (ev, target) in candidates)
            {
                roll -= ReducedWeight(ev);
                if (roll >= 0) continue;
                RaiseDecisionEvent(ev, target);
                return true;
            }
            return false;
        }

        bool FitsCurrentContract(EventDef ev, Card target)
        {
            var first = Board.FirstWorkColumn;
            var last = Board.LastWorkColumn;
            if (ev.target == EventTarget.CardInFirstWorkColumn && target?.ColumnIndex != first?.Index) return false;
            if (ev.target == EventTarget.CardInLastWorkColumn && target?.ColumnIndex != last?.Index) return false;

            switch (ev.id)
            {
                case CampaignEvents.TestingQueue:
                    return first != null && last != null && first != last && TeamState.RoleOf(last) == StaffRole.Qa
                        && first.HasLimit && first.WipLimit > 1 && last.HasLimit && last.Count >= last.WipLimit
                        && first.Cards.Exists(c => c.Remaining[first.WorkStage] <= 0);
                case CampaignEvents.Demo:
                case "pes-demo":
                    return !firedEvents.Contains(CampaignEvents.Demo) && !firedEvents.Contains("pes-demo")
                        && ContractProgress().ProjectAccepted > 0 && ContractDeadline - Day >= 1;
                case "pes-ferias":
                    if (!HasTeam || first == null || !first.HasLimit || first.WipLimit < 2) return false;
                    foreach (var dev in Team.Members)
                        if (dev.Def.skill == Skill.Development && dev.OnVacation) return true;
                    return false;
                default:
                    return true;
            }
        }

        int ReducedWeight(EventDef ev)
        {
            switch (ev.reducedBy)
            {
                case "bug": return ActiveTools.bugPercent;
                case "review": return ActiveTools.clientReviewPercent;
                case "delay": return ActiveTools.delayPercent;
                default: return 100;
            }
        }

        // ---- Falas que nascem do quadro --------------------------------------------------------------------------

        readonly Dictionary<string, int> queueWaitWeeks = new Dictionary<string, int>();
        readonly Dictionary<string, int> idleWeeks = new Dictionary<string, int>();
        readonly HashSet<string> agingAsked = new HashSet<string>();
        readonly HashSet<string> voicedWaits = new HashSet<string>();
        int lastBottleneckVoice;
        bool praised;

        /// <summary>Semanas no topo da fila esperando a dependência até a equipe reclamar.</summary>
        public const int WaitWeeksBeforeVoice = 2;
        /// <summary>Semanas sem cartão até a pessoa pedir trabalho.</summary>
        public const int IdleWeeksBeforeVoice = 2;
        /// <summary>Intervalo mínimo entre dois desabafos sobre gargalo.</summary>
        public const int BottleneckVoiceInterval = 3;

        /// <summary>
        /// Avisos sem escolha (ADR-0106): a equipe reclama da dependência parada, do gargalo e da falta de trabalho; o
        /// cliente pergunta pelo cartão que envelheceu e elogia quando o fluxo anda. Entram na faixa de feedback.
        /// </summary>
        void ListenToTheTeam(DayReport report)
        {
            if (!Def.tradeOffEvents || !IsWeekly || !HasTeam) return;

            // 1. Cartão no topo de uma fila esperando a dependência.
            foreach (var col in Board.Columns)
            {
                if (col.Kind != ColumnKind.Queue || col.Count == 0 || col.Index == 0) continue;
                var top = col.Cards[0];
                if (IsDependencyMet(top))
                {
                    queueWaitWeeks.Remove(top.Id);
                    continue;
                }
                queueWaitWeeks.TryGetValue(top.Id, out int weeks);
                queueWaitWeeks[top.Id] = ++weeks;
                if (weeks < WaitWeeksBeforeVoice || !voicedWaits.Add(top.Id)) continue;
                var dep = Board.Find(top.Def.dependsOn);
                Voice(report, SpeakerOf(Skill.Development), "quadro.voice.dependency_title",
                    GameText.Format("quadro.voice.dependency", top.Id, weeks, dep?.Id ?? top.Def.dependsOn, dep?.Title ?? ""), top);
            }

            // 2. Cartão que envelheceu: o cliente pergunta.
            int tooOld = Math.Max(2, Def.targetCycleTime * 2);
            foreach (var col in Board.Columns)
            {
                if (col.Kind != ColumnKind.Work) continue;
                foreach (var card in col.Cards)
                {
                    if (card.StartDay < 0 || Day - card.StartDay <= tooOld || !agingAsked.Add(card.Id)) continue;
                    Voice(report, Speakers.Client, "quadro.voice.aging_title", GameText.Format("quadro.voice.aging", card.Title, Day - card.StartDay), card);
                    break;
                }
            }

            // 3. Gargalo: Testes cheio e cartão pronto esperando em Desenvolvimento.
            var last = Board.LastWorkColumn;
            if (last != null && last.HasLimit && last.Count >= last.WipLimit && Day - lastBottleneckVoice >= BottleneckVoiceInterval
                && report.Waiting.Exists(c => c.ColumnIndex < last.Index))
            {
                lastBottleneckVoice = Day;
                Voice(report, SpeakerOf(Skill.Testing), "quadro.voice.bottleneck_title", GameText.Format("quadro.voice.bottleneck", last.Title), null);
            }

            // 4. Pessoa sem cartão enquanto há trabalho esperando.
            bool workWaiting = false;
            foreach (var col in Board.Columns)
                if (col.Kind == ColumnKind.Queue && col.Count > 0) workWaiting = true;
            foreach (var dev in Team.Members)
            {
                if (!dev.IsFree || !dev.WorksToday || !workWaiting)
                {
                    idleWeeks.Remove(dev.Id);
                    continue;
                }
                idleWeeks.TryGetValue(dev.Id, out int weeks);
                idleWeeks[dev.Id] = ++weeks;
                if (weeks == IdleWeeksBeforeVoice)
                    Voice(report, dev.Name, "quadro.voice.idle_title", GameText.Format("quadro.voice.idle", weeks), null);
            }

            // 5. Elogio: metade do contrato aceita antes da metade do prazo.
            if (!praised && Def.projectResults)
            {
                var progress = ContractProgress();
                int total = Math.Max(1, ContractCardCount);
                if (progress.ProjectAccepted * 2 >= total && DaysPlayed * 2 <= ContractDeadline)
                {
                    praised = true;
                    ClientEvents++;
                    ClientRelation++;
                    Voice(report, Speakers.Client, "quadro.voice.praise_title", GameText.Get("quadro.voice.praise"), null);
                }
            }
        }

        string SpeakerOf(Skill skill)
        {
            foreach (var d in Team.Members)
                if (d.Def.skill == skill) return d.Name;
            return Speakers.Team;
        }

        /// <summary>Falas que o quadro gerou no contrato.</summary>
        public int VoicesHeard { get; private set; }

        /// <summary>No máximo uma fala por semana (o elogio do cliente não conta), para a faixa não virar ruído.</summary>
        public const int VoicesPerWeek = 1;

        void Voice(DayReport report, string speaker, string titleKey, string text, Card card)
        {
            if (titleKey != "quadro.voice.praise_title" && report.Voices.FindAll(v => v.Title != GameText.Get("quadro.voice.praise_title")).Count >= VoicesPerWeek) return;
            VoicesHeard++;
            var voice = new TeamVoice { Speaker = speaker, Title = GameText.Get(titleKey), Text = text, Card = card };
            report.Voices.Add(voice);
            Log.Add(new LogEntry { Day = Day, Kind = LogKind.Info, CardId = card?.Id, Title = voice.Title, Message = speaker + ": " + text });
        }
    }

    /// <summary>Uma fala da equipe ou do cliente que nasce do quadro (ADR-0106).</summary>
    public class TeamVoice
    {
        public string Speaker, Title, Text;
        public Card Card;
    }
}
