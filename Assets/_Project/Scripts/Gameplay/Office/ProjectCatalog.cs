using System;
using System.Collections.Generic;

namespace KanbanFactory.Gameplay
{
    /// <summary>
    /// Projetos de vários setores por porte (beta.72). Cada cartão tem complexidade de 1 a 5 pelo tipo de trabalho:
    /// 1 e 2 tela, cadastro e relatório simples; 3 regra de negócio e integração; 4 pagamento, segurança e desempenho;
    /// 5 arquitetura, migração e alta disponibilidade. O trabalho cresce com ela (Dev 1 + C, Testes metade de C). A
    /// camada (1 base, 2 funcionalidades, 3 integrações) e a dependência ficam no catálogo, como no portal e no app.
    /// Os textos moram em cartoes.txt, com a chave "cartoes.catalog.CÓDIGO.ID" e ".detail".
    /// </summary>
    public static class ProjectCatalog
    {
        public const int Site = 3, Shop = 4, Clinic = 5, Erp = 6, Market = 7, Payments = 8;

        /// <summary>Um cartão do catálogo: id, se é defeito, complexidade (1 a 5), camada e de quem depende.</summary>
        public sealed class CardSpec
        {
            public string Id;
            public bool Defect;
            public int Complexity;
            public int Layer;
            public string DependsOn;
        }

        /// <summary>Um projeto do catálogo: o código dos textos e os cartões.</summary>
        public sealed class Spec
        {
            public int Template;
            public string Code;
            public CardSpec[] Cards;
        }

        static CardSpec C(string id, bool defect, int complexity, int layer, string dependsOn = null) =>
            new CardSpec { Id = id, Defect = defect, Complexity = complexity, Layer = layer, DependsOn = dependsOn };

        static readonly Spec[] All =
        {
            new Spec
            {
                Template = Site, Code = "site", Cards = new[]
                {
                    C("SI-01", false, 1, 1), C("SI-02", false, 1, 1), C("SI-03", false, 2, 2, "SI-01"), C("SI-04", false, 1, 1), C("SI-05", false, 2, 2, "SI-02"),
                    C("SI-06", true, 1, 1), C("SI-07", false, 2, 2, "SI-01"), C("SI-08", false, 2, 3, "SI-03"), C("SI-09", false, 1, 2), C("SI-10", false, 2, 3, "SI-07")
                }
            },
            new Spec
            {
                Template = Shop, Code = "loja", Cards = new[]
                {
                    C("LV-01", false, 2, 1), C("LV-02", false, 2, 1), C("LV-03", false, 3, 2, "LV-01"), C("LV-04", false, 1, 1), C("LV-05", false, 3, 2, "LV-03"),
                    C("LV-06", true, 2, 1), C("LV-07", false, 3, 3, "LV-03"), C("LV-08", false, 2, 2, "LV-02"), C("LV-09", false, 2, 3, "LV-07"), C("LV-10", false, 1, 2)
                }
            },
            new Spec
            {
                Template = Clinic, Code = "clinica", Cards = new[]
                {
                    C("AC-01", false, 2, 1), C("AC-02", false, 2, 1), C("AC-03", false, 3, 2, "AC-02"), C("AC-04", false, 3, 2, "AC-03"), C("AC-05", false, 2, 1),
                    C("AC-06", true, 2, 1), C("AC-07", false, 3, 2, "AC-01"), C("AC-08", false, 3, 3, "AC-03"), C("AC-09", false, 2, 2, "AC-03"), C("AC-10", false, 2, 3, "AC-07")
                }
            },
            new Spec
            {
                Template = Erp, Code = "erp", Cards = new[]
                {
                    C("ER-01", false, 2, 1), C("ER-02", false, 3, 1), C("ER-03", false, 3, 2, "ER-01"), C("ER-04", false, 4, 2, "ER-03"), C("ER-05", false, 2, 1),
                    C("ER-06", true, 3, 1), C("ER-07", false, 3, 2, "ER-02"), C("ER-08", false, 4, 3, "ER-03"), C("ER-09", false, 3, 3, "ER-07"), C("ER-10", false, 4, 3, "ER-04")
                }
            },
            new Spec
            {
                Template = Market, Code = "market", Cards = new[]
                {
                    C("MK-01", false, 3, 1), C("MK-02", false, 3, 1), C("MK-03", false, 4, 2, "MK-02"), C("MK-04", false, 4, 2, "MK-03"), C("MK-05", false, 2, 1),
                    C("MK-06", true, 3, 1), C("MK-07", false, 4, 2, "MK-01"), C("MK-08", false, 3, 3, "MK-03"), C("MK-09", false, 5, 3, "MK-02"), C("MK-10", false, 4, 3, "MK-04")
                }
            },
            new Spec
            {
                Template = Payments, Code = "pagamentos", Cards = new[]
                {
                    C("PG-01", false, 3, 1), C("PG-02", false, 4, 1), C("PG-03", false, 4, 2, "PG-01"), C("PG-04", false, 5, 2, "PG-03"), C("PG-05", false, 3, 1),
                    C("PG-06", true, 4, 1), C("PG-07", false, 5, 2, "PG-02"), C("PG-08", false, 4, 3, "PG-03"), C("PG-09", false, 5, 3, "PG-04"), C("PG-10", false, 4, 3, "PG-08")
                }
            }
        };

        /// <summary>
        /// Projetos do mural em cada porte, do mais simples ao mais trabalhoso: a Segura usa o primeiro e a Ambiciosa, o
        /// último. Os três projetos acadêmicos continuam no começo de cada porte pequeno.
        /// </summary>
        static readonly int[][] ByTier =
        {
            new[] { ProjectTemplates.Academic, Site },
            new[] { ProjectTemplates.Portal, Shop },
            new[] { ProjectTemplates.App, Clinic },
            new[] { Clinic, Erp },
            new[] { Erp, Market },
            new[] { Market, Payments }
        };

        public static bool Has(int template) => Array.Exists(All, s => s.Template == template);

        public static Spec Get(int template) => Array.Find(All, s => s.Template == template);

        public static int[] ForTier(int tier) => ByTier[Math.Max(Tiers.Garage, Math.Min(Tiers.Max, tier))];

        static string Text(Spec spec, string suffix) => GameText.Get("cartoes.catalog." + spec.Code + "." + suffix);

        public static string NameOf(int template) => Text(Get(template), "name");


        public static string FinalOf(int template) => Text(Get(template), "final");

        /// <summary>Os três clientes fictícios do projeto.</summary>
        public static string[] ClientsOf(int template)
        {
            var spec = Get(template);
            return new[] { Text(spec, "client0"), Text(spec, "client1"), Text(spec, "client2") };
        }

        /// <summary>
        /// Eventos e bugs do conteúdo base falam de reitoria, alunos e notas (sistema acadêmico). Nos projetos do catálogo
        /// eles ganham texto neutro, do cliente, pelo id: "cartoes.catalog.event.ID.title|text|card|card_detail" e
        /// "cartoes.catalog.bug.ID" e ".detail". O que não tem texto próprio fica como está.
        /// </summary>
        public static void Neutralize(PhaseDefinition def)
        {
            foreach (var ev in def.events ?? Array.Empty<EventDef>())
            {
                string key = "cartoes.catalog.event." + ev.id.Replace('-', '_') + ".";
                if (GameText.Has(key + "title")) ev.title = GameText.Get(key + "title");
                if (GameText.Has(key + "text")) ev.description = GameText.Get(key + "text");
                if (ev.injectCard == null) continue;
                if (GameText.Has(key + "card")) ev.injectCard.title = GameText.Get(key + "card");
                if (GameText.Has(key + "card_detail")) ev.injectCard.detail = GameText.Get(key + "card_detail");
            }
            foreach (var card in def.bugCards ?? Array.Empty<CardDef>())
            {
                string key = "cartoes.catalog.bug." + card.id.ToLowerInvariant().Replace('-', '_');
                if (!GameText.Has(key)) continue;
                card.title = GameText.Get(key);
                if (GameText.Has(key + ".detail")) card.detail = GameText.Get(key + ".detail");
            }
        }

        /// <summary>
        /// Contratos grandes (beta.76) vêm em versões: depois dos cartões do catálogo, o mesmo trabalho volta como versão 2,
        /// 3..., com as mesmas dependências dentro da versão, até completar o escopo pedido. Assim um projeto da
        /// Multinacional dura meses sem o catálogo precisar de dezenas de textos.
        /// </summary>
        public static void AddReleases(List<CardDef> cards, int wanted)
        {
            var first = cards.ToArray();
            for (int release = 2; cards.Count < wanted && first.Length > 0; release++)
                foreach (var c in first)
                {
                    if (cards.Count >= wanted) break;
                    string suffix = "-V" + release;
                    cards.Add(new CardDef(c.id + suffix, GameText.Format("cartoes.catalog.release", c.title, release), c.detail, c.kind, (int[])c.work.Clone())
                    {
                        complexity = c.complexity,
                        milestone = 0,
                        dependsOn = string.IsNullOrEmpty(c.dependsOn) ? null : c.dependsOn + suffix
                    });
                }
        }

        /// <summary>Os cartões do projeto, com complexidade, camada e dependência do catálogo.</summary>
        public static CardDef[] Cards(int template)
        {
            var spec = Get(template);
            var cards = new List<CardDef>(spec.Cards.Length);
            foreach (var s in spec.Cards)
            {
                string key = s.Id.ToLowerInvariant().Replace('-', '_');
                int c = s.Complexity;
                var kind = s.Defect ? CardKind.Defeito : CardKind.Funcionalidade;
                cards.Add(new CardDef(s.Id, Text(spec, key), Text(spec, key + ".detail"), kind, 1 + c, Math.Max(1, (c + 1) / 2))
                {
                    complexity = c,
                    milestone = s.Layer,
                    dependsOn = s.DependsOn
                });
            }
            return cards.ToArray();
        }
    }
}
