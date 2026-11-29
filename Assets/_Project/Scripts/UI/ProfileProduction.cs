using System;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>Capacidade e modificadores dos perfis da campanha.</summary>
    static class ProfileProduction
    {
        const float TileWidth = 112, BoardTileWidth = 100, TileGap = 16;

        public static void Build(RectTransform parent, WeeklyProduction points, DeveloperDef person, TeamDef team,
            Developer dev = null, GameState state = null)
        {
            var box = Ui.Rect("WeeklyProduction", parent);
            box.HBand(true, 0, 256);
            Ui.Box("Mark", box, Theme.Safety).rectTransform.Place(new Vector2(0, 1), new Vector2(0, -8), new Vector2(4, 64));
            int total = dev == null ? points.WithTools : points.Total;
            Ui.Label("Total", box, GameText.Format("pessoas.profile.weekly_points", total),
                Theme.Display, 48, total == 0 ? Theme.TextMuted : Theme.Ok).Shrink().rectTransform.HBand(true, 0, 48, 16, 0);
            Ui.Label("Capacity", box, GameText.Get(dev == null ? "pessoas.production.office" : "pessoas.production.board"),
                Theme.MonoBold, 16, Theme.TextMuted).rectTransform.HBand(true, 56, 24, 16, 0);
            var tip = Ui.Box("EffectTooltip", box, Theme.Floor).rectTransform;
            Ui.Box("Mark", tip, Theme.Safety).rectTransform.VBand(true, 0, 3);
            var tipTitle = Ui.Label("Title", tip, "", Theme.BodyBold, 17, Theme.Text);
            tipTitle.rectTransform.HBand(true, 8, 20, 16, 16);
            var tipDetail = Ui.Label("Detail", tip, "", Theme.Body, 16, Theme.Text, wrap: true).Shrink();
            tipDetail.rectTransform.HBand(true, 26, 38, 16, 16);
            tip.gameObject.SetActive(false);

            float tileWidth = dev == null ? TileWidth : BoardTileWidth;
            int tileCount = 0;
            Outline visibleBorder = null;
            Tile("profile-base", GameText.Get("pessoas.production.level"), points.Level,
                GameText.Format("pessoas.production.level_detail", PeopleUi.Level(person.seniority), points.Level), isBase: true);
            var trait = Traits.Get(person.trait);
            if (trait.Trait != Trait.None)
            {
                string detail = trait.Trait == Trait.Fast ? GameText.Get("pessoas.profile.fast_detail") : trait.Detail;
                Tile("profile-trait", trait.Name, points.WithTrait - points.Level, detail);
            }
            bool usingAi = dev?.UsingAi ?? (team.aiAvailable && person.skill == Skill.Development);
            bool hasProjectEffects = state != null && ToolEffectText.AppliesInBoard(team.tools, dev, state);
            int gain = points.WithTools - points.WithTrait;
            if (gain != 0 || hasProjectEffects)
                Tile("profile-tools", GameText.Get("pessoas.production.tools"), gain,
                    ToolEffectText.ProfileSummary(team, person.skill, usingAi, gain != 0, hasProjectEffects));

            if (dev != null)
            {
                if (points.WithEnergy != points.WithTools)
                    Tile("profile-energy", GameText.Get("pessoas.production.fatigue"), points.WithEnergy - points.WithTools,
                        GameText.Format("pessoas.production.fatigue_detail", dev.Stamina));
                if (points.WorkRate != points.WithEnergy)
                    Tile("profile-overtime", GameText.Get("pessoas.production.overtime"), points.WorkRate - points.WithEnergy,
                        GameText.Get("pessoas.production.overtime_detail"));
                if (dev.HasPartialAbsence || dev.Absent)
                    Tile("profile-away", GameText.Get("pessoas.production.absence_tile"), points.Total - points.WorkRate,
                        GameText.Get(dev.HasPartialAbsence ? "pessoas.production.absence_detail" : "pessoas.production.absence_full_detail"));
                else if (dev.Resting)
                    Tile("profile-away", GameText.Get("pessoas.production.rest"), points.Total - points.WorkRate,
                        GameText.Get("pessoas.production.rest_detail"));
            }

            void Tile(string id, string name, int value, string detail, bool isBase = false)
            {
                float x = tileCount++ * (tileWidth + TileGap);
                var plate = Ui.Box(id, box, Theme.PanelRaised, raycast: true);
                var tile = plate.rectTransform;
                tile.Place(new Vector2(0, 1), new Vector2(x, -96), new Vector2(tileWidth, 88));
                var border = plate.gameObject.AddComponent<Outline>();
                border.effectColor = Theme.Safety;
                border.effectDistance = new Vector2(1.5f, 1.5f);
                border.enabled = false;
                var icon = Ui.Rect("Icon", tile).gameObject.AddComponent<Image>();
                icon.sprite = ToolIcons.Get(id);
                icon.raycastTarget = false;
                bool showValue = isBase || value != 0;
                int iconSize = showValue ? 24 : 36;
                icon.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0, showValue ? -4 : -12), new Vector2(iconSize, iconSize));
                if (showValue)
                {
                    string amount = value.ToString(isBase ? "0" : "+0;-0");
                    Color color = isBase ? Theme.Text : value > 0 ? Theme.Ok : Theme.Partial;
                    Ui.Label("Value", tile, amount, Theme.MonoBold, 24, color, TextAnchor.MiddleCenter)
                        .rectTransform.HBand(true, 28, 24);
                }
                Ui.Label("Effect", tile, name, Theme.Body, 16, Theme.Text, TextAnchor.MiddleCenter, wrap: true).Shrink()
                    .rectTransform.HBand(true, 52, 36, 4, 4);

                var button = plate.gameObject.AddComponent<Button>();
                button.targetGraphic = plate;
                button.transition = Selectable.Transition.None;
                button.onClick.AddListener(() => Show(true));
                var trigger = plate.gameObject.AddComponent<EventTrigger>();
                On(EventTriggerType.PointerEnter, () => Show(true));
                On(EventTriggerType.PointerExit, () => Show(false));
                On(EventTriggerType.Select, () => Show(true));
                On(EventTriggerType.Deselect, () => Show(false));

                void On(EventTriggerType kind, Action action)
                {
                    var entry = new EventTrigger.Entry { eventID = kind };
                    entry.callback.AddListener(_ => action());
                    trigger.triggers.Add(entry);
                }

                void Show(bool visible)
                {
                    if (visible)
                    {
                        if (visibleBorder != null) visibleBorder.enabled = false;
                        visibleBorder = border;
                        border.enabled = true;
                        tipTitle.text = name;
                        tipDetail.text = detail;
                        float width = Mathf.Min(parent.rect.width, Mathf.Clamp(tipDetail.preferredWidth + 40, 360, 704));
                        float left = Mathf.Min(tile.anchoredPosition.x, parent.rect.width - width);
                        tip.Place(new Vector2(0, 1), new Vector2(left, -192), new Vector2(width, 64));
                        tip.SetAsLastSibling();
                        tip.gameObject.SetActive(true);
                    }
                    else if (visibleBorder == border)
                    {
                        border.enabled = false;
                        visibleBorder = null;
                        tip.gameObject.SetActive(false);
                    }
                }
            }
        }

    }
}
