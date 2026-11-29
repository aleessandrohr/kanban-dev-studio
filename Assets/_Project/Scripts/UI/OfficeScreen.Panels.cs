using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using KanbanFactory.Gameplay;
using KanbanFactory.Core;

namespace KanbanFactory.UI
{
    public partial class OfficeScreen
    {
        void BuildPanels()
        {
            offers = OffersPanel.Create(root, company, Accept);
            overviewDetail = OverviewDetailPanel.Create(root, company, OnChanged);
            projects = ProjectsPanel.Create(root, company, OnChanged);
            tools = ToolsPanel.Create(root, company, OnChanged);
            tierPanel = TierPanel.Create(root, company, OnChanged);
            profile = ProfilePanel.Create(root, company, OnChanged);
            vacancy = VacancyPanel.Create(root, company, OnChanged, profile);
            campaign = CampaignPanel.Create(root, company, NewCompany, GoToMenu);
            tierUp = TierUpPanel.Create(root, company);
            dev = DevPanel.Create(root, company, OnDevChanged, this);
        }

        Text tierName;

        /// <summary>Atalhos de Melhorias e Porte.</summary>
        void BuildMenuTiles()
        {
            menuTiles = Ui.Rect("MenuTiles", root);
            var shortcuts = new (string name, string title, string icon, System.Action open)[]
            {
                ("TileUpgrades", GameText.Get("escritorio.office_screen.melhorias"), "+", () => tools.Show()),
                ("TileTier", GameText.Get("escritorio.office_screen.porte"), "P", () => tierPanel.Show())
            };
            for (int i = 0; i < shortcuts.Length; i++)
            {
                var shortcut = shortcuts[i];
                var tile = Ui.Button(shortcut.name, menuTiles, "", Ui.ButtonStyle.Secondary, shortcut.open, 13);
                Ui.Box("Mark", tile.Rect, Theme.Safety).rectTransform.VBand(true, 0, 5);
                var icon = Ui.Box("Icon", tile.Rect, Theme.Safety).rectTransform;
                icon.Place(new Vector2(0, 1), new Vector2(16, -12), new Vector2(32, 32));
                icon.GetComponent<Image>().raycastTarget = false;
                Ui.Label("Glyph", icon, shortcut.icon, Theme.Display, 18, Theme.Ink, TextAnchor.MiddleCenter).rectTransform.Fill();
                var title = Ui.Label("Title", tile.Rect, shortcut.title, Theme.Display, 19, Theme.Text);
                title.rectTransform.Place(new Vector2(0, 1), new Vector2(58, -12), new Vector2(MenuWidth - 66, 30));
                title.raycastTarget = false;
                var status = Ui.Label("Status", tile.Rect, "", Theme.Body, 16, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
                status.rectTransform.Anchor(0, 0, 1, 1, 16, 6, 10, 48);
                status.verticalOverflow = VerticalWrapMode.Truncate;
                status.resizeTextForBestFit = true;
                status.resizeTextMinSize = Ui.MinFont - 3;
                status.resizeTextMaxSize = Ui.MinFont;
                status.raycastTarget = false;
                tileStatus[i] = status;
                tileIcons[i] = icon;
                tileTitles[i] = title;
                tileRects[i] = tile.Rect;
                if (i == 1) tierName = Ui.Label("TierName", tile.Rect, "", Theme.Display, 25, Theme.Safety).Shrink();
                SceneObject.Attach(tile.Rect, shortcut.title);
            }
        }

        /// <summary>Parede (16:9) ou embaixo da porta (4:3).</summary>
        void LayoutMenuTiles(bool onWall)
        {
            if (onWall)
            {
                menuTiles.Place(new Vector2(1, 1), new Vector2(-Margin, -(TopHeight + 36)), new Vector2(MenuWidth, TileCount * MenuTileHeight + (TileCount - 1) * MenuTileGap));
                for (int i = 0; i < TileCount; i++)
                    tileRects[i].Place(new Vector2(0, 1), new Vector2(0, -i * (MenuTileHeight + MenuTileGap)), new Vector2(MenuWidth, MenuTileHeight));
            }
            else
            {
                // Em 4:3 os blocos são estreitos: ficam mais altos, para o texto de situação caber (ADR-0080).
                menuTiles.Place(new Vector2(0.5f, 1), new Vector2(0, -(DoorTop + DoorHeight + MenuTileGap * 2)), new Vector2(HubWidth, NarrowTileHeight));
                float w = (HubWidth - (TileCount - 1) * MenuTileGap) / TileCount;
                for (int i = 0; i < TileCount; i++)
                    tileRects[i].Place(new Vector2(0, 1), new Vector2(i * (w + MenuTileGap), 0), new Vector2(w, NarrowTileHeight));
            }
            tierName.rectTransform.HBand(true, 50, 36, 16, 8);
            tileStatus[1].rectTransform.HBand(true, 87, 26, 16, 8);
            for (int i = 0; i < TileCount; i++)
            {
                tileIcons[i].gameObject.SetActive(onWall);
                tileTitles[i].rectTransform.anchoredPosition = new Vector2(onWall ? 58 : 16, -12);
            }
        }

        /// <summary>
        /// Quadro de visão geral na parede (ADR-0060): cards só com o número (ADR-0106, etapa 5), cada um abre o detalhe,
        /// e embaixo os marcos da empresa em quadradinhos, como os modificadores do perfil.
        /// </summary>
        void BuildOverviewBoard()
        {
            var board = Ui.Box("OverviewBoard", root, Theme.PanelRaised).rectTransform;
            board.Place(new Vector2(0, 1), new Vector2(Margin + OverviewX, -(TopHeight + 36)), new Vector2(OverviewWidth, 300));
            overviewBoard = board;
            Ui.Box("Stripe", board, Theme.Safety).rectTransform.HBand(true, 0, 6);
            var heading = Ui.Label("Heading", board, GameText.Get("office.overview"), Theme.MonoBold, 13, Theme.Safety);
            heading.rectTransform.HBand(true, 18, 18, 16, 16);
            heading.raycastTarget = false;
            for (int i = 0; i < OverviewTiles; i++)
            {
                var kind = OverviewKinds[i];
                var tile = Ui.Button("Overview" + i, board, "", Ui.ButtonStyle.Secondary, () => overviewDetail.Show(kind), 13);
                overviewTiles[i] = tile.Rect;
                var cap = Ui.Label("Caption", tile.Rect, GameText.Get(OverviewCaptions[i]), Theme.MonoBold, 12, Theme.TextMuted);
                cap.rectTransform.HBand(true, 8, 16, 12, 10);
                cap.raycastTarget = false;
                overviewValues[i] = Ui.Label("Value", tile.Rect, "", Theme.Display, 32, Theme.Text).Shrink();
                overviewValues[i].rectTransform.HBand(true, 26, 40, 12, 10);
                overviewValues[i].raycastTarget = false;
            }

            // Marcos da empresa: estrela cheia para o conquistado; passar o mouse mostra o nome e o clique abre a lista.
            milestoneCaption = Ui.Label("MilestonesCaption", board, "", Theme.MonoBold, 12, Theme.TextMuted);
            milestoneCaption.raycastTarget = false;
            milestoneRow = Ui.Rect("MilestoneRow", board);
            milestoneHint = Ui.Label("MilestoneHint", board, "", Theme.Body, 13, Theme.TextMuted).Shrink(11);
            milestoneHint.raycastTarget = false;
            for (int i = 0; i < CompanyMilestones.All.Length; i++)
            {
                var m = CompanyMilestones.All[i];
                var square = Ui.Button("MilestoneSquare" + i, milestoneRow, "", Ui.ButtonStyle.Secondary,
                    () => overviewDetail.Show(OverviewDetailPanel.Kind.Milestones), 12);
                milestoneSquares[i] = square;
                var trigger = square.Rect.gameObject.AddComponent<EventTrigger>();
                var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
                enter.callback.AddListener(_ => milestoneHint.text = m.Name + ": " + m.Text);
                var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
                exit.callback.AddListener(_ => milestoneHint.text = "");
                trigger.triggers.Add(enter);
                trigger.triggers.Add(exit);
            }
            LayoutOverview(OverviewWidth);
        }

        const int OverviewTiles = 4;
        const float OverviewPad = 14, OverviewGap = 8, OverviewTop = 42, OverviewTileHeight = 74, MilestoneSize = 22, MilestoneGap = 5;
        static readonly string[] OverviewCaptions =
            { "office.cash", "office.tile.weekly_cost", "office.tile.runway", "office.tile.deliveries" };
        static readonly OverviewDetailPanel.Kind[] OverviewKinds =
            { OverviewDetailPanel.Kind.Cash, OverviewDetailPanel.Kind.Cost, OverviewDetailPanel.Kind.Cash, OverviewDetailPanel.Kind.Deliveries };
        readonly Text[] overviewValues = new Text[OverviewTiles];
        readonly RectTransform[] overviewTiles = new RectTransform[OverviewTiles];
        readonly Ui.UiButton[] milestoneSquares = new Ui.UiButton[CompanyMilestones.All.Length];
        RectTransform overviewBoard, milestoneRow;
        Text milestoneCaption, milestoneHint;

        /// <summary>
        /// A visão geral ocupa o que sobra da parede até os blocos de Melhorias e Porte (beta.76): os cards crescem com ela,
        /// em duas colunas e duas linhas, e a fileira de marcos fica embaixo.
        /// </summary>
        void LayoutOverview(float width)
        {
            overviewBoard.sizeDelta = new Vector2(width, 300);
            float tileW = (width - 2 * OverviewPad - OverviewGap) / 2;
            for (int i = 0; i < OverviewTiles; i++)
                overviewTiles[i].Place(new Vector2(0, 1), new Vector2(OverviewPad + (i % 2) * (tileW + OverviewGap), -(OverviewTop + (i / 2) * (OverviewTileHeight + OverviewGap))), new Vector2(tileW, OverviewTileHeight));
            float y = OverviewTop + 2 * OverviewTileHeight + OverviewGap + 10;
            milestoneCaption.rectTransform.HBand(true, y, 16, OverviewPad, OverviewPad);
            milestoneRow.HBand(true, y + 20, MilestoneSize, OverviewPad, OverviewPad);
            int n = milestoneSquares.Length;
            float size = Mathf.Min(MilestoneSize, (width - 2 * OverviewPad - (n - 1) * MilestoneGap) / n);
            for (int i = 0; i < n; i++)
                milestoneSquares[i].Rect.Place(new Vector2(0, 1), new Vector2(i * (size + MilestoneGap), 0), new Vector2(size, size));
            milestoneHint.rectTransform.HBand(true, y + 20 + MilestoneSize + 4, 18, OverviewPad, OverviewPad);
        }

        void RefreshOverview(int cash, int runway)
        {
            var d = company.Data;
            SetOverview(0, Theme.Money(cash), cash < 0 ? Theme.Error : Theme.Text);
            SetOverview(1, Theme.Money(company.WeeklyOperatingCost), Theme.Text);
            SetOverview(2, runway >= 999 ? "-" : GameText.Format("finance.weeks", runway), OverviewDetailPanel.RunwayColor(runway));
            SetOverview(3, d.completed.ToString(), Theme.Text);

            var earned = d.milestones ?? new System.Collections.Generic.List<string>();
            milestoneCaption.text = GameText.Format("office.milestones", earned.Count, CompanyMilestones.All.Length);
            for (int i = 0; i < milestoneSquares.Length; i++)
            {
                var square = milestoneSquares[i];
                for (int c = square.Rect.childCount - 1; c >= 0; c--)
                    if (square.Rect.GetChild(c).name == "Star") Destroy(square.Rect.GetChild(c).gameObject);
                bool on = earned.Contains(CompanyMilestones.All[i].Id);
                square.Background.color = on ? Theme.Panel : Theme.Floor;
                OverviewDetailPanel.Star(square.Rect, on, 3, 3, square.Rect.sizeDelta.x - 6);
            }
        }

        /// <summary>
        /// De volta da entrega (ADR-0106, etapa 6): o caixa conta do valor de antes do acerto até o de agora, e os marcos
        /// que o contrato conquistou acendem com brilho.
        /// </summary>
        System.Collections.IEnumerator CelebrateReturn(ContractSettlement s)
        {
            yield return new WaitForSeconds(0.8f);
            int cash = company.Cash;
            if (s.Payment != 0)
            {
                Tween.Count(overviewValues[0], cash - s.Payment, cash, 1.2f, Theme.Money);
                if (s.Payment > 0) Fx.Coins(overviewTiles[3], overviewTiles[0], 6);
            }
            if (s.milestones == null) yield break;
            float delay = 0.4f;
            foreach (var id in s.milestones)
            {
                int i = System.Array.FindIndex(CompanyMilestones.All, m => m.Id == id);
                if (i < 0) continue;
                var square = milestoneSquares[i].Rect;
                Fx.Glow(square, delay);
                Fx.Confetti(square, 10, 90f, delay);
                delay += 0.25f;
            }
            if (s.milestones.Count == 0) yield break;
            Fx.Float(milestoneRow, GameText.Get("quadro.fx.milestone"), Theme.Safety, 0.4f);
            yield return new WaitForSeconds(0.4f);
            SynthAudioService.Instance.Play(Sfx.Milestone);
        }

        void SetOverview(int i, string value, Color color)
        {
            overviewValues[i].text = value;
            overviewValues[i].color = color;
        }

        /// <summary>O resumo de cada bloco: o que pede atenção aparece em amarelo.</summary>
        void RefreshTiles()
        {
            int used = company.LevelsOwned, open = company.LevelsAvailable;
            // Contrato ativo (ADR-0070): o bloco já diz que as melhorias esperam o fim do projeto.
            SetTile(0, used + (" " + GameText.Get("escritorio.office_screen.em_uso_n")) + (company.HasActive ? GameText.Get("escritorio.office_screen.travado_no_projeto") : open > 0 ? open + (" " + GameText.Get("escritorio.office_screen.para_comprar")) : GameText.Get("escritorio.office_screen.nada_novo")), open > 0 && !company.HasActive);
            var next = company.NextTier;
            var goals = company.NextTierProgress;
            string progress = "";
            if (next != null)
            {
                progress = goals.Count == 1 ? Mathf.Min(goals[0].Current, goals[0].Target) + "/" + goals[0].Target
                    : goals.FindAll(g => g.Done).Count + "/" + goals.Count;
            }

            tierName.text = company.CurrentTier.Name;
            SetTile(1, next == null ? GameText.Get("escritorio.office_screen.no_topo")
                : GameText.Format("office.tier.progress", progress), next != null);
        }

        void SetTile(int i, string text, bool attention)
        {
            tileStatus[i].text = text;
            tileStatus[i].color = attention ? Theme.Safety : Theme.TextMuted;
        }

        /// <summary>Chão: as áreas da equipe com uma mesa por estação do porte e, no canto, o que o escritório já tem.</summary>
    }
}
