using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>Marco de entrega do contrato (ADR-0076): uma camada do mapa, com prazo e parcela próprios.</summary>
    [Serializable]
    public class MilestoneDef
    {
        /// <summary>1 base, 2 funcionalidades, 3 integrações (o <see cref="CardDef.milestone"/> dos cartões).</summary>
        public int index;
        public string name;
        /// <summary>Dia até o qual o marco fecha sem desconto.</summary>
        public int dueDay;
        /// <summary>Parte do valor do contrato que o marco vale (o sinal já pagou 30% dela).</summary>
        public int value;
        public int contractedPayout = -1;
    }

    /// <summary>Marco durante a partida: aberto, ou fechado no dia tal, no prazo ou atrasado.</summary>
    public class MilestoneState
    {
        public MilestoneDef Def;
        public bool Closed;
        public int ClosedDay;
        public bool Late;
        /// <summary>O que o marco rendeu do contrato (com o desconto do atraso).</summary>
        public int Earned;
        /// <summary>O que entrou no caixa ao fechar: o rendido menos a parte do sinal.</summary>
        public int Paid;
    }

    /// <summary>
    /// Marcos de entrega e mapa do projeto (ADR-0076). Os cartões vêm em até três camadas, como um diagrama de classes
    /// simplificado: base, funcionalidades e integrações. Cada camada é um marco, com prazo pela parte do trabalho que ela
    /// tem e parcela pela parte dos cartões. As camadas dizem o que depende do quê; não obrigam a terminar uma antes da outra.
    /// </summary>
    public static class MilestoneRules
    {
        /// <summary>Marco fechado depois do prazo paga 80% da parcela.</summary>
        public const int LatePercent = 80;

        public static readonly string[] Names = { "", "Base", "Funcionalidades", GameText.Get("quadro.milestones.integracoes") };

        public static string NameOf(int index) => index > 0 && index < Names.Length ? Names[index] : "";

        /// <summary>
        /// Monta os marcos do quadro a partir dos cartões escolhidos para o contrato. Tira as dependências de cartões que
        /// ficaram de fora do escopo, para o mapa não apontar para o que não existe.
        /// </summary>
        public static int WeeklyEntitlement(int value) => value / 2;

        public static void Build(PhaseDefinition def, int value, bool weeklyMilestone = false)
        {
            var ids = new HashSet<string>();
            foreach (var c in def.cards) ids.Add(c.id);
            foreach (var c in def.cards)
                if (!string.IsNullOrEmpty(c.dependsOn) && !ids.Contains(c.dependsOn)) c.dependsOn = null;

            if (def.progressiveContracts)
            {
                if (!weeklyMilestone || (value <= 0 && !def.sequentialDelivery) || !Array.Exists(def.cards, card => card.milestone == 1))
                {
                    foreach (var card in def.cards) card.milestone = 0;
                    def.milestones = Array.Empty<MilestoneDef>();
                }
                else
                {
                    def.milestones = new[]
                    {
                        new MilestoneDef
                        {
                            index = 1,
                            // Beta.76: os projetos do catálogo (clínica, varejo, marketplace...) não falam de aluno na fase I.
                            name = GameText.Get(def.cards[0].id.StartsWith("AP-") ? "quadro.week.milestone_classes"
                                : def.cards[0].id.StartsWith("PA-") || def.cards[0].id.StartsWith("KF-") ? "quadro.week.milestone_portal" : "quadro.week.milestone_base"),
                            dueDay = (def.totalDays + 1) / 2,
                            value = WeeklyEntitlement(value),
                            contractedPayout = def.sequentialDelivery ? (int)Math.Round(value * 0.35) : -1
                        }
                    };
                }
                return;
            }

            if (!def.dependencyMap || value <= 0)
            {
                def.milestones = new MilestoneDef[0];
                return;
            }

            var list = new List<MilestoneDef>();
            int totalWork = 0, totalCards = 0;
            foreach (var c in def.cards)
                if (c.milestone > 0)
                {
                    totalWork += WorkOf(c);
                    totalCards++;
                }
            if (totalCards == 0)
            {
                def.milestones = new MilestoneDef[0];
                return;
            }

            int work = 0, paid = 0, counted = 0;
            for (int m = 1; m < Names.Length; m++)
            {
                int cards = 0;
                foreach (var c in def.cards)
                    if (c.milestone == m)
                    {
                        cards++;
                        work += WorkOf(c);
                    }
                if (cards == 0) continue;

                counted += cards;
                bool last = counted == totalCards;
                int share = last ? value - paid : (int)Math.Round((double)value * cards / totalCards);
                paid += share;
                int due = last ? def.totalDays : Math.Max(1, (int)Math.Ceiling((double)def.totalDays * work / totalWork));
                list.Add(new MilestoneDef { index = m, name = NameOf(m), dueDay = due, value = share });
            }
            def.milestones = list.ToArray();
        }

        static int WorkOf(CardDef c)
        {
            int sum = 0;
            if (c.work != null)
                foreach (var w in c.work) sum += w;
            return Math.Max(1, sum);
        }

        /// <summary>O que o marco rende ao fechar: a parcela, com desconto se fechou depois do prazo.</summary>
        public static int EarnedOf(MilestoneDef m, bool late) => late ? m.value * LatePercent / 100 : m.value;

        /// <summary>O que entra no caixa ao fechar: o rendido menos a parte do sinal que já tinha entrado.</summary>
        public static int PaidOf(MilestoneDef m, bool late) => m.contractedPayout >= 0 ? m.contractedPayout : EarnedOf(m, late) - Contract.DepositOf(m.value);
    }
}
