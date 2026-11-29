using UnityEngine;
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
            vacancy = VacancyPanel.Create(root, company, OnChanged);
            campaign = CampaignPanel.Create(root, company, NewCompany, GoToMenu);
            tierUp = TierUpPanel.Create(root, company);
#if UNITY_EDITOR
            dev = DevPanel.Create(root, company, OnDevChanged, this);
#endif
        }

        Text tierName, milestoneStatus;

        /// <summary>Atalhos de Melhorias e Progresso da empresa.</summary>
        void BuildMenuTiles()
        {
            menuTiles = Ui.Rect("MenuTiles", root);
            var shortcuts = new (string name, string title, string icon, System.Action open)[]
            {
                ("TileUpgrades", GameText.Get("escritorio.office_screen.melhorias"), "+", () => tools.Show()),
                ("TileTier", GameText.Get("office.progress.short"), "P", () => tierPanel.ShowTier(-1))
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
                if (i == 1)
                {
                    tierName = Ui.Label("TierName", tile.Rect, "", Theme.Display, 25, Theme.Safety).Shrink();
                    milestoneStatus = Ui.Label("MilestoneStatus", tile.Rect, "", Theme.Body, 15, Theme.Text).Shrink();
                }
                SceneObject.Attach(tile.Rect, shortcut.title);
            }
        }

        /// <summary>Parede (16:9) ou embaixo da copa (4:3).</summary>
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
                menuTiles.Place(new Vector2(0.5f, 1), new Vector2(0, -(LoungeTop + LoungeHeight + MenuTileGap * 2)), new Vector2(HubWidth, NarrowTileHeight));
                float w = (HubWidth - (TileCount - 1) * MenuTileGap) / TileCount;
                for (int i = 0; i < TileCount; i++)
                    tileRects[i].Place(new Vector2(0, 1), new Vector2(i * (w + MenuTileGap), 0), new Vector2(w, NarrowTileHeight));
            }
            tierName.rectTransform.HBand(true, 50, 36, 16, 8);
            tileStatus[1].rectTransform.HBand(true, 87, 26, 16, 8);
            milestoneStatus.rectTransform.HBand(true, 113, 24, 16, 8);
            for (int i = 0; i < TileCount; i++)
            {
                tileIcons[i].gameObject.SetActive(onWall);
                tileTitles[i].rectTransform.anchoredPosition = new Vector2(onWall ? 58 : 16, -12);
            }
        }

        /// <summary>Resumo quantitativo da parede. O cartão inteiro abre a visão geral.</summary>
        void BuildOverviewBoard()
        {
            var button = Ui.Button("OverviewBoard", root, "", Ui.ButtonStyle.Secondary, () => overviewDetail.Show(), 13);
            var board = button.Rect;
            board.Place(new Vector2(0, 1), new Vector2(Margin + OverviewX, -(TopHeight + 36)), new Vector2(OverviewWidth, 300));
            overviewBoard = board;
            Ui.Box("Stripe", board, Theme.Safety).rectTransform.HBand(true, 0, 6);
            Ui.Label("Heading", board, GameText.Get("office.overview"), Theme.MonoBold, 15, Theme.Safety)
                .rectTransform.HBand(true, 16, 24, OverviewPad, OverviewPad);
            Ui.Label("OpenDetails", board, ">", Theme.MonoBold, 18, Theme.Safety, TextAnchor.MiddleRight)
                .rectTransform.HBand(true, 16, 24, OverviewPad, OverviewPad);

            for (int i = 0; i < overviewTiles.Length; i++)
            {
                bool featured = i == 0;
                var (caption, icon, accent) = OverviewMetrics[i];
                var tile = Ui.Box("Metric" + i, board, featured ? Color.Lerp(Theme.Panel, accent, 0.22f) : Theme.Panel).rectTransform;
                overviewTiles[i] = tile;
                Ui.Box("Accent", tile, accent).rectTransform.VBand(true, 0, featured ? 5 : 3);
                float iconSize = featured ? 56 : 36;
                var badge = Ui.Box("IconPlate", tile, Color.Lerp(Theme.Floor, accent, 0.18f)).rectTransform;
                badge.Place(new Vector2(0, 1), featured ? new Vector2(16, -24) : new Vector2(12, -16), new Vector2(iconSize, iconSize));
                var pictogram = Ui.Rect("Icon", badge).gameObject.AddComponent<Image>();
                pictogram.sprite = ToolIcons.Get(icon);
                pictogram.preserveAspect = true;
                pictogram.raycastTarget = false;
                pictogram.rectTransform.Fill(6);

                int inset = featured ? 16 : 58;
                Ui.Label("Caption", tile, GameText.Get(caption), Theme.MonoBold, 14, Theme.Text)
                    .Shrink().rectTransform.HBand(true, featured ? 100 : 7, 24, inset, 10);
                overviewValues[i] = Ui.Label("Value", tile, "", Theme.Display, featured ? 49 : 34, Theme.Text).Shrink(20);
                overviewValues[i].rectTransform.HBand(true, featured ? 132 : 30, featured ? 64 : 35, inset, 10);
            }
            LayoutOverview(OverviewWidth);
        }

        const float OverviewPad = 16, OverviewGap = 10, OverviewTop = 48, OverviewHeight = 300;
        static readonly (string Caption, string Icon, Color Accent)[] OverviewMetrics =
        {
            ("office.cash", "financas", Theme.Steel),
            ("office.tile.weekly_cost", "profile-tools", Theme.TextMuted),
            ("office.tile.runway", "escala", Theme.Ok),
            ("office.tile.deliveries", "testes", Theme.Safety)
        };
        readonly Text[] overviewValues = new Text[OverviewMetrics.Length];
        readonly RectTransform[] overviewTiles = new RectTransform[OverviewMetrics.Length];
        RectTransform overviewBoard;

        void LayoutOverview(float width)
        {
            overviewBoard.sizeDelta = new Vector2(width, OverviewHeight);
            float available = width - 2 * OverviewPad - OverviewGap;
            float mainWidth = Mathf.Round(available * 0.44f);
            float totalHeight = OverviewHeight - OverviewTop - OverviewPad;
            float rowHeight = (totalHeight - 2 * OverviewGap) / 3;
            overviewTiles[0].Place(new Vector2(0, 1), new Vector2(OverviewPad, -OverviewTop), new Vector2(mainWidth, totalHeight));
            for (int i = 1; i < overviewTiles.Length; i++)
                overviewTiles[i].Place(new Vector2(0, 1),
                    new Vector2(OverviewPad + mainWidth + OverviewGap, -(OverviewTop + (i - 1) * (rowHeight + OverviewGap))),
                    new Vector2(available - mainWidth, rowHeight));
        }

        void RefreshOverview(int cash, int runway)
        {
            var d = company.Data;
            SetOverview(0, Theme.Money(cash), cash < 0 ? Theme.Error : Theme.Text);
            SetOverview(1, Theme.Money(company.WeeklyOperatingCost), Theme.Text);
            SetOverview(2, runway >= 999 ? "-" : GameText.Format("finance.weeks", runway), OverviewDetailPanel.RunwayColor(runway));
            SetOverview(3, d.completed.ToString(), Theme.Text);
        }

        /// <summary>Ao voltar da entrega, anima o caixa e o total de marcos conquistados.</summary>
        System.Collections.IEnumerator CelebrateReturn(ContractSettlement s)
        {
            yield return new WaitForSeconds(0.8f);
            int cash = company.Cash;
            if (s.Payment != 0)
            {
                Tween.Count(overviewValues[0], cash - s.Payment, cash, 1.2f, Theme.Money);
                if (s.Payment > 0) Fx.Coins(overviewTiles[3], overviewTiles[0], 6);
            }
            if (s.milestones == null || s.milestones.Count == 0) yield break;
            var milestones = tileRects[1];
            Fx.Glow(milestones, 0.4f);
            Fx.Confetti(milestones, 10, 90f, 0.4f);
            Fx.Float(milestones, GameText.Get("quadro.fx.milestone"), Theme.Safety, 0.4f);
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
            SetTile(0, used + (" " + GameText.Get("escritorio.office_screen.em_uso_n")) + (open > 0 ? open + (" " + GameText.Get("escritorio.office_screen.para_comprar")) : GameText.Get("escritorio.office_screen.nada_novo")), open > 0);
            var next = company.NextTier;
            var goals = company.NextTierProgress;
            string progress = "";
            if (next != null)
            {
                progress = goals.Count == 1 ? Mathf.Min(goals[0].Current, goals[0].Target) + "/" + goals[0].Target
                    : goals.FindAll(g => g.Done).Count + "/" + goals.Count;
            }

            tierName.text = company.CurrentTier.Name;
            milestoneStatus.text = GameText.Format("office.progress.milestones_summary",
                company.Data.milestones?.Count ?? 0, CompanyMilestones.All.Length);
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
