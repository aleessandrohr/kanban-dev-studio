using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Propostas do mural (ADR-0023): o mesmo sistema acadêmico em três escopos (cartões e prazo).
    /// A dificuldade da campanha muda os riscos, não o escopo (ADR-0022). Clientes fictícios (ADR-0027).
    /// </summary>
    public static class OfficeContent
    {
        public const string PhaseId = "escritorio";

        static readonly string[] SafeClients = { GameText.Get("escritorio.office_content.colegio_aurora"), GameText.Get("escritorio.office_content.escola_rio_claro"), GameText.Get("escritorio.office_content.curso_ponto_alto") };
        static readonly string[] FitClients = { GameText.Get("escritorio.office_content.faculdade_horizonte"), GameText.Get("escritorio.office_content.instituto_vale_novo"), GameText.Get("escritorio.office_content.centro_universitario_serra") };
        static readonly string[] BoldClients = { GameText.Get("escritorio.office_content.universidade_atlas"), GameText.Get("escritorio.office_content.rede_educar_brasil"), GameText.Get("escritorio.office_content.grupo_saber_integrado") };

        /// <summary>Cartões da segura e da no tamanho pelo tamanho da equipe: 3 pessoas fazem 4 e 6; 5 fazem 6 e 9.</summary>
        public static int SafeCards(int people) => Math.Max(3, people + 1);

        public static int FitCards(int people) => Math.Max(5, (people * 3 + 3) / 2);

        /// <summary>Partidas simuladas para estimar quantos dias a equipe leva num escopo.</summary>
        public const int EstimateRuns = 5;
        const int EstimateSeed = 9100;
        const int OpenDeadline = 150;

        static readonly Dictionary<string, int> estimates = new Dictionary<string, int>();

        /// <summary>As 3 propostas abertas depois de <paramref name="contracts"/> contratos (ADR-0047, ADR-0051).</summary>
        /// <remarks>
        /// A segura é sempre o sistema acadêmico pequeno. As outras duas usam o projeto mais avançado liberado
        /// (curva P1–P6). O escopo cresce com a equipe. O prazo sai da estimativa da própria equipe (ver
        /// <see cref="EstimateDays"/>) com a folga do tipo de proposta. O valor é a folha do dia × o prazo (ou a estimativa, se maior) ×
        /// a margem do tipo, e a reputação aumenta até 50%. A ambiciosa tem o escopo da no tamanho, mais risco e
        /// prazo abaixo da estimativa.
        /// </remarks>
        /// <param name="team">Equipe da empresa, com os salários da campanha; null usa a equipe de 5 da Partida rápida.</param>
        public static List<ProjectOffer> OffersFor(int contracts, int reputation = CampaignRules.StartReputation,
            Difficulty difficulty = Difficulty.Normal, TeamDef team = null, int maxTemplate = -1)
        {
            // Prazo e valor saem da equipe "de mercado", sem as ferramentas e licenças da empresa (ADR-0056):
            // assim o que a ferramenta economiza vira lucro de quem comprou, e não um prazo mais curto.
            team = (team ?? TeamContent.CreateTeam()).WithoutTools();
            int payroll = new TeamState(team).DailyCost();
            // Sem teto, vale a curva antiga por contratos; a empresa passa o teto do seu porte (ADR-0055).
            int t = maxTemplate < 0 ? ProjectTemplates.UnlockedFor(contracts) : maxTemplate;
            int people = team.members.Length;
            var safe = Offer(contracts, OfferFit.Segura, SafeClients, ProjectTemplates.Academic, SafeCards(people), difficulty, team, payroll, reputation, 0);
            var fit = Offer(contracts, OfferFit.NoTamanho, FitClients, t, FitCards(people), difficulty, team, payroll, reputation, 0);
            // A ambiciosa nunca dá mais prazo que a no tamanho, mesmo quando o risco maior alonga a estimativa.
            int boldCap = fit.days * BoldCapPercent / 100;
            var bold = Offer(contracts, OfferFit.Ambiciosa, BoldClients, t, FitCards(people), difficulty, team, payroll, reputation, boldCap);
            return new List<ProjectOffer> { safe, fit, bold };
        }

        /// <summary>Teto do prazo da ambiciosa, em % do prazo da no tamanho.</summary>
        public const int BoldCapPercent = 92;

        /// <summary>Prazo em % da estimativa: a segura tem folga; a ambiciosa pede jogar melhor que a estimativa.</summary>
        public static int SlackPercent(OfferFit fit) => fit == OfferFit.Segura ? 125 : fit == OfferFit.NoTamanho ? 110 : 95;

        /// <summary>
        /// Folga fixa em dias, além da porcentagem (parte 6): com uma pessoa por cartão a equipe é mais rápida e o prazo
        /// encurtou, então um dia de atraso ou de retrabalho pesava demais no projeto pequeno.
        /// </summary>
        public static int SlackDays(OfferFit fit) => fit == OfferFit.Segura ? 3 : fit == OfferFit.NoTamanho ? 2 : 1;

        /// <summary>Margem sobre o custo dos salários, em %: a segura quase só paga a folha.</summary>
        public static int MarginPercent(OfferFit fit) => fit == OfferFit.Segura ? 115 : fit == OfferFit.NoTamanho ? 160 : 220;

        /// <summary>Multiplicador de atraso, bug e contratempo da proposta, em % dos riscos da dificuldade.</summary>
        public static int RiskPercent(OfferFit fit) => fit == OfferFit.Segura ? 50 : fit == OfferFit.NoTamanho ? 100 : 160;

        /// <summary>Custo dos salários se o projeto usar o prazo inteiro.</summary>
        public static int PayrollCost(ProjectOffer offer, int payroll) => payroll * offer.days;

        /// <summary>
        /// Dias que a equipe leva no escopo (ADR-0051): a mediana de algumas partidas do jogador automático
        /// cuidadoso, com sementes fixas, sem prazo e sem falta de caixa. Assim a estimativa vê o que a conta
        /// simples não vê: filas, gargalo de QA, cartões acima do nível de quem faz e cansaço. Fica guardada por
        /// equipe e escopo, porque o mural é lido muitas vezes.
        /// </summary>
        public static int EstimateDays(ProjectOffer draft, Difficulty difficulty, TeamDef team)
        {
            string key = KeyOf(draft, difficulty, team);
            if (estimates.TryGetValue(key, out int cached)) return cached;

            var days = new List<int>();
            for (int i = 0; i < EstimateRuns; i++)
            {
                var def = ProjectFor(draft, 0, difficulty, team);
                def.totalDays = OpenDeadline;
                def.startBudget = 1000000;
                def.seed = EstimateSeed + i;
                var r = AutoPlayer.PlayToEnd(new GameState(def), true);
                days.Add(r != null ? r.DaysUsed : OpenDeadline);
            }
            days.Sort();
            int median = days[days.Count / 2];
            if (estimates.Count > 200) estimates.Clear();
            estimates[key] = median;
            return median;
        }

        /// <summary>
        /// O quadro do projeto aceito: fase com equipe, riscos da dificuldade da campanha e o escopo da proposta.
        /// Com <paramref name="budget"/>, a verba do quadro é o caixa da empresa (ADR-0035).
        /// </summary>
        public static PhaseDefinition ProjectFor(ProjectOffer offer, int budget = 0, Difficulty difficulty = Difficulty.Normal, TeamDef team = null)
        {
            var def = Difficulties.Apply(ProjectTemplates.Create(offer.template, offer.stage), difficulty);
            def.id = PhaseId;
            def.setbackChance = def.setbackChance * CampaignRules.For(difficulty).setbackPercent / 100;
            ApplyOfferRisk(def, offer.fit);
            if (team != null) def.team = team;
            if (offer.cards > 0 && offer.cards < def.cards.Length) def.cards = Pick(def.cards, offer.cards, offer.fit == OfferFit.Segura);
            if (offer.days > 0) def.totalDays = offer.days;
            MilestoneRules.Build(def, offer.value);
            if (budget > 0) def.startBudget = budget;
            // O nome do cliente vai no briefing: no topo do quadro só cabe o nome curto do projeto.
            def.briefing = (GameText.Get("escritorio.office_content.contrato_com") + " ") + Titled(offer.client) + ". " + def.briefing;
            return def;
        }

        public static string FitName(OfferFit fit)
        {
            switch (fit)
            {
                case OfferFit.Segura: return GameText.Get("escritorio.office_content.segura");
                case OfferFit.NoTamanho: return GameText.Get("escritorio.office_content.no_tamanho");
                default: return GameText.Get("escritorio.office_content.ambiciosa");
            }
        }

        static ProjectOffer Offer(int contracts, OfferFit fit, string[] clients, int template, int cards,
            Difficulty difficulty, TeamDef team, int payroll, int reputation, int maxDays)
        {
            var offer = new ProjectOffer
            {
                id = PhaseId + "-" + contracts + "-" + (int)fit,
                client = clients[contracts % clients.Length],
                projectName = ProjectTemplates.NameOf(template),
                template = template,
                fit = fit,
                cards = cards,
                stage = contracts
            };
            int estimate = EstimateDays(offer, difficulty, team);
            offer.days = Math.Max(5, (estimate * SlackPercent(fit) + 99) / 100 + SlackDays(fit));
            if (maxDays > 0 && offer.days > maxDays)
            {
                offer.days = maxDays;
                estimate = maxDays * 100 / SlackPercent(fit);
            }
            // Sobre o prazo ou a estimativa, o que for maior: entregar dentro do prazo nunca dá prejuízo de salários.
            int baseValue = payroll * Math.Max(estimate, offer.days) * MarginPercent(fit) / 100;
            int value = CampaignRules.ValueWithReputation(baseValue, reputation);
            offer.value = (value + 25) / 50 * 50;
            return offer;
        }

        static string KeyOf(ProjectOffer o, Difficulty difficulty, TeamDef team)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(o.template).Append('|').Append(o.stage).Append('|').Append(o.cards).Append('|').Append((int)o.fit).Append('|').Append((int)difficulty);
            foreach (var m in team.members) sb.Append('|').Append((int)m.seniority).Append((int)m.skill);
            sb.Append('|').Append(team.aiAvailable).Append('|').Append(team.testToolPercent);
            return sb.ToString();
        }

        /// <summary>
        /// Os cartões do escopo. A segura leva os mais simples (menor complexidade), para uma equipe de júniores
        /// conseguir entregar; as outras levam os primeiros do projeto. A ordem do backlog se mantém.
        /// </summary>
        static CardDef[] Pick(CardDef[] all, int count, bool simplest)
        {
            var chosen = new List<int>();
            for (int i = 0; i < all.Length; i++) chosen.Add(i);
            if (simplest) chosen.Sort((a, b) => all[a].Complexity != all[b].Complexity ? all[a].Complexity.CompareTo(all[b].Complexity) : a.CompareTo(b));
            chosen.RemoveRange(count, chosen.Count - count);
            chosen.Sort();
            var cards = new CardDef[count];
            for (int i = 0; i < count; i++) cards[i] = all[chosen[i]];
            return cards;
        }

        /// <summary>A segura corre metade dos riscos da dificuldade; a ambiciosa, 60% a mais (teto de 95%).</summary>
        static void ApplyOfferRisk(PhaseDefinition def, OfferFit fit)
        {
            double k = RiskPercent(fit) / 100.0;
            def.setbackChance = Math.Min(0.95, def.setbackChance * k);
            if (def.risk == null) return;
            // Cópia: o RiskDef pode ser o mesmo objeto da definição da dificuldade.
            def.risk = new RiskDef
            {
                delayChance = Math.Min(0.95, def.risk.delayChance * k),
                bugChance = Math.Min(0.95, def.risk.bugChance * k),
                maxBugs = def.risk.maxBugs
            };
        }

        /// <summary>"FACULDADE HORIZONTE" → "Faculdade Horizonte", para o briefing.</summary>
        static string Titled(string upper)
        {
            var words = upper.ToLowerInvariant().Split(' ');
            for (int i = 0; i < words.Length; i++)
                if (words[i].Length > 0) words[i] = char.ToUpperInvariant(words[i][0]) + words[i].Substring(1);
            return string.Join(" ", words);
        }
    }
}
