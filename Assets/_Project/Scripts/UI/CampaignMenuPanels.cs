using System;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Fundar uma empresa: o jogador dá o nome e começa como Startup.
    /// </summary>
    public class NewCampaignPanel : MonoBehaviour
    {
        const float Margin = 40;

        public RectTransform Rect { get; private set; }

        Action<string> onStart;
        InputField nameField;

        public static NewCampaignPanel Create(RectTransform root, Action onClose, Action<string> onStart)
        {
            var rect = MenuPanels.CreateLarge(root, GameText.Get("newcampaign.title"), onClose, out var summary);
            rect.sizeDelta = new Vector2(820, 384);
            summary.text = GameText.Get("newcampaign.summary");
            var p = rect.gameObject.AddComponent<NewCampaignPanel>();
            p.Rect = rect;
            p.onStart = onStart;
            p.Build();
            return p;
        }

        void Build()
        {
            Ui.Label("NameCaption", Rect, GameText.Get("newcampaign.name"), Theme.MonoBold, 14, Theme.Safety).rectTransform.HBand(true, 120, 20, Margin, Margin);
            nameField = Ui.Input("CompanyName", Rect, GameText.Get("newcampaign.name.hint"), Company.MaxNameLength);
            nameField.GetComponent<RectTransform>().HBand(true, 146, 64, Margin, Margin);

            var intro = Ui.Label("Intro", Rect, GameText.Get("newcampaign.intro"), Theme.Body, 18, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            intro.lineSpacing = 1.2f;
            intro.rectTransform.HBand(true, 225, 58, Margin, Margin);
            var start = Ui.Button("StartCampaign", Rect, GameText.Get("newcampaign.start"), Ui.ButtonStyle.Primary, Submit, 30);
            start.Rect.Place(new Vector2(1, 0), new Vector2(-Margin, 30), new Vector2(270, 58));
        }

        public void Show() => nameField.text = "";

        /// <summary>Usado pelos testes e pelo botão COMEÇAR.</summary>
        public void Submit() => onStart?.Invoke(nameField.text);

        public void SetName(string text) => nameField.text = text;
    }

    /// <summary>Lista dos saves (ADR-0045): abrir outra empresa ou apagar uma, com confirmação.</summary>
    public class LoadPanel : MonoBehaviour
    {
        const float Margin = 40, RowTop = 120, RowHeight = 86;
        const int MaxRows = 7;

        public RectTransform Rect { get; private set; }

        Action<string> onOpen;
        Action onChanged;
        RectTransform rows;
        Text summary;
        string confirmDelete;
        int page;

        public static LoadPanel Create(RectTransform root, Action onClose, Action<string> onOpen, Action onChanged)
        {
            var rect = MenuPanels.CreateLarge(root, GameText.Get("load.title"), onClose, out var summary);
            var p = rect.gameObject.AddComponent<LoadPanel>();
            p.Rect = rect;
            p.summary = summary;
            p.onOpen = onOpen;
            p.onChanged = onChanged;
            p.rows = Ui.Rect("Rows", rect);
            p.rows.Fill();
            return p;
        }

        public void Show()
        {
            confirmDelete = null;
            page = 0;
            Refresh();
        }

        void Refresh()
        {
            for (int i = rows.childCount - 1; i >= 0; i--) Destroy(rows.GetChild(i).gameObject);

            var saves = CompanyStore.List(Storage.Current);
            summary.text = GameText.Plural("load.summary", saves.Count);
            if (saves.Count == 0)
                Ui.Label("Empty", rows, GameText.Get("load.empty"), Theme.Body, 22, Theme.TextMuted).rectTransform.HBand(true, RowTop, 40, Margin, Margin);
            // Páginas de sete: qualquer empresa salva continua alcançável (REV-06).
            int pages = Mathf.Max(1, (saves.Count + MaxRows - 1) / MaxRows);
            page = Mathf.Clamp(page, 0, pages - 1);
            int first = page * MaxRows;
            for (int i = first; i < Mathf.Min(first + MaxRows, saves.Count); i++) Row(saves[i], i - first);
            if (pages > 1) Pager(pages);
        }

        void Pager(int pages)
        {
            float top = RowTop + MaxRows * RowHeight;
            var bar = Ui.Rect("Pager", rows);
            bar.HBand(true, top, 44, Margin, Margin);
            Ui.Label("Page", bar, GameText.Format("load.page", page + 1, pages), Theme.Mono, 14, Theme.TextMuted, TextAnchor.MiddleCenter)
                .rectTransform.Fill();
            var prev = Ui.Button("PrevPage", bar, GameText.Get("load.prev"), Ui.ButtonStyle.Ghost, () => { page--; confirmDelete = null; Refresh(); }, 16);
            prev.Rect.Place(new Vector2(0, 0.5f), new Vector2(0, 0), new Vector2(220, 44));
            prev.Button.interactable = page > 0;
            var next = Ui.Button("NextPage", bar, GameText.Get("load.next"), Ui.ButtonStyle.Ghost, () => { page++; confirmDelete = null; Refresh(); }, 16);
            next.Rect.Place(new Vector2(1, 0.5f), new Vector2(0, 0), new Vector2(220, 44));
            next.Button.interactable = page < pages - 1;
        }

        void Row(CompanyData d, int index)
        {
            var row = Ui.Box("Save" + index, rows, Theme.PanelRaised).rectTransform;
            row.HBand(true, RowTop + index * RowHeight, RowHeight - 10, Margin, Margin);
            Ui.Box("Mark", row, d.bankrupt ? Theme.Error : Theme.Safety).rectTransform.VBand(true, 0, 6);
            Ui.Label("Name", row, d.name, Theme.Display, 28, Theme.Text).rectTransform.Place(new Vector2(0, 1), new Vector2(24, -6), new Vector2(620, 36));
            Ui.Label("Detail", row, SaveCard.Detail(d), Theme.Mono, 13, d.bankrupt ? Theme.Error : Theme.TextMuted).Shrink()
                .rectTransform.Place(new Vector2(0, 0), new Vector2(24, 6), new Vector2(760, 26));

            string id = d.id;
            var open = Ui.Button("Open" + index, row, GameText.Get("load.open"), Ui.ButtonStyle.Primary, () => onOpen?.Invoke(id), 22);
            open.Rect.Place(new Vector2(1, 0.5f), new Vector2(-12, 0), new Vector2(150, 52));
            bool confirming = confirmDelete == id;
            var delete = Ui.Button("Delete" + index, row, GameText.Get(confirming ? "load.delete.confirm" : "load.delete"), Ui.ButtonStyle.Ghost, () => Delete(id), 18);
            delete.Rect.Place(new Vector2(1, 0.5f), new Vector2(-176, 0), new Vector2(confirming ? 230 : 120, 52));
            if (confirming) delete.Label.color = Theme.Error;
        }

        /// <summary>Dois cliques: o primeiro pede confirmação.</summary>
        void Delete(string id)
        {
            if (confirmDelete != id)
            {
                confirmDelete = id;
                Refresh();
                return;
            }

            CompanyStore.Delete(Storage.Current, id);
            confirmDelete = null;
            Refresh();
            onChanged?.Invoke();
        }
    }

    /// <summary>Resumo de um save, igual no cartão do menu e na lista de saves.</summary>
    public static class SaveCard
    {
        public static string Detail(CompanyData d)
        {
            string state = d.bankrupt ? GameText.Get("save.state.bankrupt")
                : d.hasActive ? GameText.Format("save.state.active", d.active.client)
                : GameText.Get("save.state.idle");
            return GameText.Plural("save.detail", d.Contracts, Tiers.Get(d.tier).Name.ToUpperInvariant(), Theme.Money(d.cash), state, d.savedAt);
        }
    }
}
