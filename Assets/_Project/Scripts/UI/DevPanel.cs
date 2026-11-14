using System;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Modo desenvolvedor (ADR-0055), aberto com F2 ou Ctrl+Shift+D no escritório: pula para qualquer porte, dá
    /// dinheiro, reputação e XP, quita dívidas e joga contratos com o robô. Cada ação salva a empresa.
    /// </summary>
    public class DevPanel : OfficeModal
    {
        const float ButtonWidth = 300, ButtonHeight = 52, Gap = 12;

        Text status, log;
        int seed = 9000;

        DevPanel(Company c, Action onChanged) : base(c, onChanged) { }

        public static DevPanel Create(RectTransform root, Company c, Action onChanged)
        {
            var p = new DevPanel(c, onChanged);
            p.Build(root);
            return p;
        }

        void Build(RectTransform root)
        {
            BuildFrame(root, "DevPanel", "MODO DESENVOLVEDOR", new Vector2(1500, 820), true);

            Caption("TierCaption", "IR PARA O PORTE", 0);
            for (int t = 0; t <= Tiers.Max; t++)
            {
                int tier = t;
                Button("Tier" + t, (t + 1) + " · " + Tiers.Get(t).Short.ToUpperInvariant(), t % 3, t / 3, 26, () => Do(() => DevTools.JumpToTier(Company, tier),
                    "Porte: " + Tiers.Get(tier).Name));
            }

            Caption("CompanyCaption", "EMPRESA", 150);
            Button("Cash", "+ R$ 10 MIL", 0, 0, 176, () => Do(() => DevTools.AddCash(Company, 10000), "+ R$ 10 mil no caixa"));
            Button("Rep", "+ 10 REPUTAÇÃO", 1, 0, 176, () => Do(() => DevTools.AddReputation(Company, 10), "+ 10 de reputação"));
            Button("Xp", "+ 100 XP NA EQUIPE", 2, 0, 176, () => Do(() => DevTools.GiveXp(Company, 100), "+ 100 XP para cada pessoa"));
            Button("Debt", "QUITAR DÍVIDAS", 0, 1, 176, () => Do(() => DevTools.ClearDebt(Company), "Dívidas e empréstimos zerados"));
            Button("Check", "CONFERIR METAS", 1, 1, 176, () => Do(() => Company.CheckTier(), "Metas conferidas"));

            Caption("BotCaption", "ROBÔ JOGA O CONTRATO (CUIDADOSO)", 380);
            Button("Safe", "1 CONTRATO · SEGURA", 0, 0, 406, () => Play(1, 0));
            Button("Fit", "1 CONTRATO · NO TAMANHO", 1, 0, 406, () => Play(1, 1));
            Button("Bold", "1 CONTRATO · AMBICIOSA", 2, 0, 406, () => Play(1, 2));
            Button("Five", "5 CONTRATOS · NO TAMANHO", 0, 1, 406, () => Play(5, 1));

            status = Ui.Label("Status", Body, "", Theme.Mono, 15, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            status.lineSpacing = 1.3f;
            status.rectTransform.Place(new Vector2(1, 1), new Vector2(0, 0), new Vector2(420, 360));
            log = Ui.Label("Log", Body, "", Theme.Mono, 14, Theme.Safety, TextAnchor.UpperLeft, wrap: true);
            log.lineSpacing = 1.25f;
            log.rectTransform.Place(new Vector2(1, 1), new Vector2(0, -380), new Vector2(420, 260));
            Ui.Label("Note", Body, "Só para testes. F2 ou Ctrl+Shift+D abre e fecha. Tudo o que muda aqui é salvo na empresa.", Theme.Body, 15, Theme.TextMuted)
                .rectTransform.HBand(false, 0, 24);
        }

        void Caption(string name, string text, float y) =>
            Ui.Label(name, Body, text, Theme.MonoBold, 13, Theme.Safety).rectTransform.Place(new Vector2(0, 1), new Vector2(0, -y), new Vector2(940, 18));

        void Button(string name, string text, int col, int row, float top, Action onClick)
        {
            var b = Ui.Button(name, Body, text, Ui.ButtonStyle.Secondary, onClick, 17);
            b.Rect.Place(new Vector2(0, 1), new Vector2(col * (ButtonWidth + Gap), -(top + row * (ButtonHeight + Gap))), new Vector2(ButtonWidth, ButtonHeight));
        }

        void Do(Action action, string what)
        {
            action();
            log.text = what;
            OnChanged?.Invoke();
            Refresh();
        }

        void Play(int count, int offerIndex)
        {
            var list = DevTools.PlayContracts(Company, count, offerIndex, seed);
            seed += count;
            var lines = new System.Collections.Generic.List<string>();
            foreach (var s in list)
                lines.Add((s.completed ? "ENTREGOU " : "NÃO FECHOU ") + s.delivered + "/" + s.total + " · lucro " + Theme.Money(s.Profit));
            if (list.Count == 0) lines.Add(Company.IsBankrupt ? "Empresa falida: use um porte para reabrir." : "Não deu para jogar.");
            log.text = string.Join("\n", lines);
            OnChanged?.Invoke();
            Refresh();
        }

        protected override void Refresh()
        {
            var d = Company.Data;
            status.text =
                "PORTE " + (d.tier + 1) + " · " + Company.CurrentTier.Name.ToUpperInvariant() + "\n" +
                "Caixa " + Theme.Money(d.cash) + " · dívida " + Theme.Money(Company.TotalDebt) + "\n" +
                "Reputação " + d.reputation + " · " + Company.Position + "º no ranking\n" +
                "Entregues " + d.completed + " · falhas " + d.failed + "\n" +
                "Seguidos no prazo " + d.onTimeStreak + " · promoções " + d.promotions + "\n" +
                "Equipe " + d.team.Count + " · estações " + d.seats + "/" + Company.SeatCap + "\n" +
                (Company.HasActive ? "Contrato ativo: " + d.active.client : "Sem contrato ativo") +
                (Company.IsBankrupt ? "\nFALIDA" : "");
        }
    }
}
