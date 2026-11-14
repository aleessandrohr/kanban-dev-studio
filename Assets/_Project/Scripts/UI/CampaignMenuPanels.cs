using System;
using System.Collections.Generic;
using KanbanFactory.Core;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Fundar uma empresa (ADR-0045): o jogador dá o nome e escolhe a dificuldade, que fica fixa na campanha.
    /// </summary>
    public class NewCampaignPanel : MonoBehaviour
    {
        const float Margin = 40, RowTop = 250, RowHeight = 76;

        public RectTransform Rect { get; private set; }

        Action<string, Difficulty> onStart;
        InputField nameField;
        Difficulty selected = Difficulty.Normal;
        readonly Image[] marks = new Image[Difficulties.All.Length];
        readonly Text[] names = new Text[Difficulties.All.Length];

        public static NewCampaignPanel Create(RectTransform root, Action onClose, Action<string, Difficulty> onStart)
        {
            var rect = MenuPanels.CreateLarge(root, Texts.Get("newcampaign.title"), onClose, out var summary);
            summary.text = Texts.Get("newcampaign.summary");
            var p = rect.gameObject.AddComponent<NewCampaignPanel>();
            p.Rect = rect;
            p.onStart = onStart;
            p.Build();
            return p;
        }

        void Build()
        {
            Ui.Label("NameCaption", Rect, Texts.Get("newcampaign.name"), Theme.MonoBold, 14, Theme.Safety).rectTransform.HBand(true, 120, 20, Margin, Margin);
            nameField = Ui.Input("CompanyName", Rect, Texts.Get("newcampaign.name.hint"), Company.MaxNameLength);
            nameField.GetComponent<RectTransform>().HBand(true, 146, 64, Margin, 520);

            Ui.Label("DifficultyCaption", Rect, Texts.Get("newcampaign.difficulty"), Theme.MonoBold, 14, Theme.Safety).rectTransform.HBand(true, RowTop - 28, 20, Margin, Margin);
            for (int i = 0; i < Difficulties.All.Length; i++) DifficultyRow(Difficulties.All[i], i);

            var intro = Ui.Label("Intro", Rect, Texts.Get("newcampaign.intro"), Theme.Body, 18, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            intro.lineSpacing = 1.2f;
            intro.rectTransform.HBand(false, 40, 80, Margin, 420);
            var start = Ui.Button("StartCampaign", Rect, Texts.Get("newcampaign.start"), Ui.ButtonStyle.Primary, Submit, 30);
            start.Rect.Place(new Vector2(1, 0), new Vector2(-Margin, 40), new Vector2(340, 80));
            Select(selected);
        }

        void DifficultyRow(Difficulty d, int index)
        {
            var s = CampaignRules.For(d);
            var row = Ui.Button("Difficulty" + index, Rect, "", Ui.ButtonStyle.Secondary, () => Select(d));
            row.Rect.HBand(true, RowTop + index * RowHeight, RowHeight - 10, Margin, Margin);
            marks[index] = Ui.Box("Mark", row.Background.transform, d == Difficulty.Pesadelo ? Theme.Error : Theme.Safety);
            marks[index].rectTransform.VBand(true, 0, 8);
            names[index] = Ui.Label("Name", row.Rect, Difficulties.Name(d).ToUpperInvariant(), Theme.Display, 30, Theme.Text);
            names[index].rectTransform.Place(new Vector2(0, 0.5f), new Vector2(28, 0), new Vector2(220, 50));
            string forecast = Texts.Get(s.forecastVisible ? "newcampaign.forecast.on" : "newcampaign.forecast.off");
            string text = Texts.Format("newcampaign.row", Theme.Money(s.startCash), Theme.Number(s.dailyInterestPermille / 10.0, "0.0"), s.salaryPercent, forecast);
            Ui.Label("Text", row.Rect, text, Theme.Body, 18, Theme.TextMuted, TextAnchor.MiddleLeft, wrap: true).rectTransform.Anchor(0, 0, 1, 1, 260, 0, 24, 0);
        }

        public void Show()
        {
            nameField.text = "";
            Select(Difficulty.Normal);
        }

        void Select(Difficulty d)
        {
            selected = d;
            for (int i = 0; i < Difficulties.All.Length; i++)
            {
                bool on = Difficulties.All[i] == d;
                marks[i].gameObject.SetActive(on);
                names[i].color = !on ? Theme.TextMuted : d == Difficulty.Pesadelo ? Theme.Error : Theme.Safety;
            }
        }

        /// <summary>Usado pelos testes e pelo botão COMEÇAR.</summary>
        public void Submit() => onStart?.Invoke(nameField.text, selected);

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

        public static LoadPanel Create(RectTransform root, Action onClose, Action<string> onOpen, Action onChanged)
        {
            var rect = MenuPanels.CreateLarge(root, Texts.Get("load.title"), onClose, out var summary);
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
            Refresh();
        }

        void Refresh()
        {
            for (int i = rows.childCount - 1; i >= 0; i--) Destroy(rows.GetChild(i).gameObject);

            var saves = CompanyStore.List(Storage.Current);
            summary.text = Texts.Format("load.summary", saves.Count);
            if (saves.Count == 0)
                Ui.Label("Empty", rows, Texts.Get("load.empty"), Theme.Body, 22, Theme.TextMuted).rectTransform.HBand(true, RowTop, 40, Margin, Margin);
            for (int i = 0; i < Mathf.Min(MaxRows, saves.Count); i++) Row(saves[i], i);
            if (saves.Count > MaxRows)
                Ui.Label("More", rows, Texts.Format("load.more", saves.Count - MaxRows), Theme.Mono, 14, Theme.TextMuted)
                    .rectTransform.HBand(true, RowTop + MaxRows * RowHeight, 20, Margin, Margin);
        }

        void Row(CompanyData d, int index)
        {
            var row = Ui.Box("Save" + index, rows, Theme.PanelRaised).rectTransform;
            row.HBand(true, RowTop + index * RowHeight, RowHeight - 10, Margin, Margin);
            Ui.Box("Mark", row, d.bankrupt ? Theme.Error : Theme.Safety).rectTransform.VBand(true, 0, 6);
            Ui.Label("Name", row, d.name, Theme.Display, 28, Theme.Text).rectTransform.Place(new Vector2(0, 1), new Vector2(24, -6), new Vector2(620, 36));
            Ui.Label("Detail", row, SaveCard.Detail(d), Theme.Mono, 13, d.bankrupt ? Theme.Error : Theme.TextMuted)
                .rectTransform.Place(new Vector2(0, 0), new Vector2(24, 8), new Vector2(760, 22));

            string id = d.id;
            var open = Ui.Button("Open" + index, row, Texts.Get("load.open"), Ui.ButtonStyle.Primary, () => onOpen?.Invoke(id), 22);
            open.Rect.Place(new Vector2(1, 0.5f), new Vector2(-12, 0), new Vector2(150, 52));
            bool confirming = confirmDelete == id;
            var delete = Ui.Button("Delete" + index, row, Texts.Get(confirming ? "load.delete.confirm" : "load.delete"), Ui.ButtonStyle.Ghost, () => Delete(id), 18);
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
            string state = d.bankrupt ? Texts.Get("save.state.bankrupt")
                : d.hasActive ? Texts.Format("save.state.active", d.active.client)
                : Texts.Get("save.state.idle");
            return Texts.Format("save.detail", Difficulties.Name(d.difficulty).ToUpperInvariant(), d.Contracts, Theme.Money(d.cash), state, d.savedAt);
        }

        /// <summary>Linhas do cartão do último save no menu.</summary>
        public static string Lines(Company c)
        {
            var d = c.Data;
            var lines = new List<string>
            {
                Texts.Format("save.line.difficulty", Difficulties.Name(d.difficulty), c.Position),
                Texts.Format("save.line.cash", Theme.Money(d.cash), Theme.Money(d.debt)),
                Texts.Format("save.line.reputation", d.reputation, d.completed, d.failed),
                d.bankrupt ? Texts.Get("save.line.bankrupt")
                    : d.hasActive ? Texts.Format("save.line.active", d.active.client)
                    : Texts.Get("save.line.idle")
            };
            return string.Join("\n", lines);
        }
    }
}
