using System;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Base das janelas do escritório: fundo que bloqueia o cenário, painel, título e FECHAR.</summary>
    public abstract class OfficeModal
    {
        protected readonly Company Company;
        protected readonly Action OnChanged;
        protected RectTransform Panel, Body;

        public RectTransform Rect { get; private set; }
        public bool IsOpen => Rect.gameObject.activeSelf;

        protected OfficeModal(Company company, Action onChanged)
        {
            Company = company;
            OnChanged = onChanged;
        }

        public void Show()
        {
            Refresh();
            Rect.gameObject.SetActive(true);
            Rect.SetAsLastSibling();
            Tween.Pop(Panel, 1.02f, 0.2f);
            SynthAudioService.Instance.Play(Sfx.Whoosh);
        }

        public void Hide() => Rect.gameObject.SetActive(false);

        protected abstract void Refresh();

        protected void BuildFrame(RectTransform root, string name, string heading, Vector2 size, bool closable)
        {
            var dim = Ui.Box(name, root, Theme.Shadow, raycast: true);
            dim.rectTransform.Fill();
            Rect = dim.rectTransform;
            Panel = Ui.Box("Panel", Rect, Theme.Panel, raycast: true).rectTransform;
            Panel.Place(new Vector2(0.5f, 0.5f), Vector2.zero, size);
            Ui.Box("Rule", Panel, Theme.Safety).rectTransform.HBand(true, 0, 4);
            Ui.Label("Heading", Panel, heading, Theme.Display, 40, Theme.Text).rectTransform.HBand(true, 22, 46, 48, 220);
            if (closable)
            {
                var close = Ui.Button("Close", Panel, "FECHAR", Ui.ButtonStyle.Secondary, Hide, 24);
                close.Rect.Place(new Vector2(1, 1), new Vector2(-40, -26), new Vector2(160, 52));
            }
            Body = Ui.Rect("Body", Panel);
            Body.Anchor(0, 0, 1, 1, 48, 36, 48, 92);
            Hide();
        }

        // ---- Menu da empresa (ADR-0058): uma janela com abas -------------------------------------

        public const int HubOverview = 0, HubFinance = 1, HubStack = 2, HubTier = 3;

        static readonly string[] HubNames = { "VISÃO GERAL", "FINANÇAS", "STACK E PROCESSOS", "PORTE" };

        /// <summary>Troca de aba do menu da empresa; quem monta o escritório decide qual janela abre.</summary>
        public static Action<int> HubNavigate;

        /// <summary>Moldura das abas do menu da empresa: as quatro abas no lugar do título, a atual em destaque.</summary>
        protected void BuildHubFrame(RectTransform root, string name, int tab)
        {
            BuildFrame(root, name, "", new Vector2(1500, 840), true);
            for (int i = 0; i < HubNames.Length; i++)
            {
                int index = i;
                bool on = i == tab;
                var b = Ui.Button("HubTab" + i, Panel, HubNames[i], Ui.ButtonStyle.Ghost, () => HubNavigate?.Invoke(index), 20);
                b.Rect.Place(new Vector2(0, 1), new Vector2(40 + i * 262, -24), new Vector2(250, 52));
                b.Label.color = on ? Theme.Safety : Theme.TextMuted;
                b.Background.color = on ? Theme.PanelRaised : Theme.Panel;
                if (on) Ui.Box("Under", b.Rect, Theme.Safety).rectTransform.HBand(false, 0, 4);
            }
        }

        /// <summary>Abre sem a animação de entrada (troca de aba).</summary>
        public void ShowQuiet()
        {
            Refresh();
            Rect.gameObject.SetActive(true);
            Rect.SetAsLastSibling();
        }

        /// <summary>Executa a ação do jogador e, se mudou algo, salva e redesenha.</summary>
        protected void Act(Func<bool> action, Sfx sound = Sfx.Purchase)
        {
            if (!action()) return;

            SynthAudioService.Instance.Play(sound);
            OnChanged?.Invoke();
            Refresh();
        }

        protected static void Clear(RectTransform rt)
        {
            for (int i = rt.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(rt.GetChild(i).gameObject);
        }

        protected static Ui.UiButton SmallButton(string name, Transform parent, string text, bool enabled, Action onClick, Ui.ButtonStyle style = Ui.ButtonStyle.Secondary)
        {
            var b = Ui.Button(name, parent, text, style, onClick, 18);
            b.Button.interactable = enabled;
            return b;
        }
    }

    /// <summary>Falência (ADR-0026): definitiva. A empresa falida continua nos saves; a próxima nasce no menu (ADR-0045).</summary>
    public class CampaignPanel : OfficeModal
    {
        readonly Action onNew;
        readonly Action onMenu;
        Text intro;

        CampaignPanel(Company c, Action onNew, Action onMenu) : base(c, null)
        {
            this.onNew = onNew;
            this.onMenu = onMenu;
        }

        public static CampaignPanel Create(RectTransform root, Company c, Action onNew, Action onMenu)
        {
            var p = new CampaignPanel(c, onNew, onMenu);
            p.Build(root);
            return p;
        }

        void Build(RectTransform root)
        {
            BuildFrame(root, "Campaign", Texts.Get("bankrupt.title"), new Vector2(1100, 460), false);
            intro = Ui.Label("Intro", Body, "", Theme.Body, 21, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            intro.lineSpacing = 1.25f;
            intro.rectTransform.HBand(true, 0, 200);
            var fresh = Ui.Button("NewCompany", Body, Texts.Get("bankrupt.new"), Ui.ButtonStyle.Primary, () => onNew?.Invoke(), 26);
            fresh.Rect.Place(new Vector2(1, 0), Vector2.zero, new Vector2(300, 64));
            var menu = Ui.Button("CampaignMenu", Body, Texts.Get("common.menu"), Ui.ButtonStyle.Ghost, () => onMenu?.Invoke(), 22);
            menu.Rect.Place(Vector2.zero, Vector2.zero, new Vector2(160, 64));
        }

        protected override void Refresh()
        {
            var d = Company.Data;
            intro.text = Texts.Plural("bankrupt.body", d.completed, d.name, d.failed, Theme.Money(d.interestPaid), Company.Position);
        }
    }
}
