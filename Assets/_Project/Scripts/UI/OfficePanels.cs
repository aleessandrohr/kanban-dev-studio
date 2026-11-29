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
            RefreshLockBanner();
            Rect.gameObject.SetActive(true);
            Rect.SetAsLastSibling();
            Tween.Pop(Panel, 1.02f, 0.2f);
            SynthAudioService.Instance.Play(Sfx.Whoosh);
        }

        public void Hide() => Rect.gameObject.SetActive(false);

        protected abstract void Refresh();
        protected virtual void OnEscape() => Hide();

        // ---- Contrato ativo (ADR-0070): o que o painel trava, dito no alto ------------------------

        /// <summary>Texto dos botões travados durante o contrato.</summary>
        public static string BetweenProjects => GameText.Get("escritorio.office_panels.so_entre_projetos");

        Image lockBanner;
        Text lockText;

        /// <summary>O que este painel trava com contrato ativo, numa frase; null quando nada trava.</summary>
        protected virtual string LockedDuringProject => null;

        /// <summary>Faixa amarela ao lado do título: "CONTRATO EM ANDAMENTO" e o que fica travado até o fim do projeto.</summary>
        void RefreshLockBanner()
        {
            string text = Company != null && Company.HasActive ? LockedDuringProject : null;
            if (text == null)
            {
                if (lockBanner != null) lockBanner.gameObject.SetActive(false);
                return;
            }
            if (lockBanner == null)
            {
                lockBanner = Ui.Box("LockBanner", Panel, Theme.Safety);
                lockBanner.rectTransform.HBand(true, 22, 52, 470, 230);
                lockText = Ui.Label("LockText", lockBanner.transform, "", Theme.MonoBold, 14, Theme.Ink, TextAnchor.MiddleLeft, wrap: true);
                lockText.rectTransform.Anchor(0, 0, 1, 1, 12, 4, 12, 4);
            }
            lockText.text = ((GameText.Get("escritorio.office_panels.contrato_em_andamento") + " ") + text).ToUpperInvariant();
            lockBanner.gameObject.SetActive(true);
        }

        /// <summary>Rótulo do botão: o normal, ou "SÓ ENTRE PROJETOS" quando o contrato ativo trava a ação.</summary>
        protected string LockedOr(string label) => Company != null && Company.HasActive ? BetweenProjects : label;

        /// <summary>Rótulo do botão de contratar: o preço, ou a área cheia (4 de 4) quando não cabe mais ninguém nela.</summary>
        protected string HireLabel(DeveloperDef d, int cost) => Company.AreaFull(d.skill)
            ? GameText.Format("pessoas.area_full", GameText.Get(d.skill == Skill.Development ? "office.area.dev" : "office.area.test"), CampaignRules.MaxPerArea)
            : LockedOr((GameText.Get("pessoas.people_panels.contratar") + " ") + Theme.Money(cost));

        protected void BuildFrame(RectTransform root, string name, string heading, Vector2 size, bool closable)
        {
            var dim = Ui.Box(name, root, Theme.Shadow, raycast: true);
            dim.rectTransform.Fill();
            Rect = dim.rectTransform;
            DialogEscape.Bind(Rect, closable ? (Action)OnEscape : null);
            Panel = Ui.Box("Panel", Rect, Theme.Panel, raycast: true).rectTransform;
            Panel.Place(new Vector2(0.5f, 0.5f), Vector2.zero, size);
            Ui.Box("Rule", Panel, Theme.Safety).rectTransform.HBand(true, 0, 4);
            Ui.Label("Heading", Panel, heading, Theme.Display, 40, Theme.Text).rectTransform.HBand(true, 22, 46, 48, 220);
            if (closable)
            {
                var close = Ui.Button("Close", Panel, GameText.Get("escritorio.office_panels.fechar"), Ui.ButtonStyle.Secondary, Hide, 24);
                close.Rect.Place(new Vector2(1, 1), new Vector2(-40, -26), new Vector2(160, 52));
            }
            Body = Ui.Rect("Body", Panel);
            Body.Anchor(0, 0, 1, 1, 48, 36, 48, 92);
            Hide();
        }

        // ---- Menus da empresa (ADR-0058, ADR-0060): cada um abre sozinho, pelo seu objeto no escritório ----

        /// <summary>Moldura de um menu da empresa: só o título dele, sem abas para os outros (ADR-0060).</summary>
        protected void BuildHubFrame(RectTransform root, string name, string title) =>
            BuildFrame(root, name, title, new Vector2(1500, 840), true);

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
            BuildFrame(root, "Campaign", GameText.Get("bankrupt.title"), new Vector2(1100, 460), false);
            intro = Ui.Label("Intro", Body, "", Theme.Body, 21, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            intro.lineSpacing = 1.25f;
            intro.rectTransform.HBand(true, 0, 200);
            var fresh = Ui.Button("NewCompany", Body, GameText.Get("bankrupt.new"), Ui.ButtonStyle.Primary, () => onNew?.Invoke(), 26);
            fresh.Rect.Place(new Vector2(1, 0), Vector2.zero, new Vector2(300, 64));
            var menu = Ui.Button("CampaignMenu", Body, GameText.Get("common.menu"), Ui.ButtonStyle.Ghost, () => onMenu?.Invoke(), 22);
            menu.Rect.Place(Vector2.zero, Vector2.zero, new Vector2(160, 64));
        }

        protected override void Refresh()
        {
            var d = Company.Data;
            intro.text = GameText.Plural("bankrupt.body", d.completed, d.name, d.failed, Theme.Money(d.cash), Company.Position);
        }
    }
}
