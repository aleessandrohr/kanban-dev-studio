using System;
using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Menu da pessoa no quadro (ADR-0062), no lugar da daily: estado (stamina, moral, onde está, quanto rende) e as
    /// ações de ritmo — trabalho normal, hora extra (até desligar), folga hoje e IA. Quem pega cada cartão é o jogo.
    /// </summary>
    public class DevMenu : Overlay
    {
        const float Left = 56, Right = 56;

        GameState state;
        Developer dev;
        Image head;
        Text caption, nameLabel, role, where, numbers, advice;
        RectTransform staminaFill;
        Text staminaText;
        Ui.UiButton normal, overtime, rest, ai;
        Action onClose;

        public static DevMenu Create(Transform parent, Action onClose)
        {
            var go = new GameObject("DevMenu", typeof(RectTransform));
            var m = go.AddComponent<DevMenu>();
            m.onClose = onClose;
            m.Build(parent);
            return m;
        }

        void Build(Transform parent)
        {
            BuildFrame(parent, new Vector2(1000, 660));
            caption = Caption("", 34);

            head = Ui.Rect("Head", Panel).gameObject.AddComponent<Image>();
            head.rectTransform.Place(new Vector2(0, 1), new Vector2(Left, -72), new Vector2(120, 110));
            head.preserveAspect = true;
            nameLabel = Ui.Label("Name", Panel, "", Theme.Display, 44, Theme.Text);
            nameLabel.rectTransform.HBand(true, 70, 52, Left + 140, Right);
            role = Ui.Label("Role", Panel, "", Theme.MonoBold, 16, Theme.Safety);
            role.rectTransform.HBand(true, 124, 22, Left + 140, Right);

            var bar = Ui.Box("Stamina", Panel, Theme.Rule).rectTransform;
            bar.HBand(true, 160, 14, Left + 140, 400);
            staminaFill = Ui.Box("Fill", bar, Theme.Ok).rectTransform;
            staminaFill.Fill();
            staminaText = Ui.Label("StaminaText", Panel, "", Theme.MonoBold, 15, Theme.Text, TextAnchor.MiddleLeft);
            staminaText.rectTransform.HBand(true, 152, 30, 1000 - 380, Right);

            where = Ui.Label("Where", Panel, "", Theme.BodyBold, 21, Theme.Text, TextAnchor.UpperLeft, wrap: true);
            // O texto de onde a pessoa está pode ter duas linhas: as caixas de baixo começam depois dele.
            where.rectTransform.HBand(true, 200, 56, Left, Right);
            numbers = Ui.Label("Numbers", Panel, "", Theme.Body, 17, Theme.TextMuted, TextAnchor.UpperLeft, wrap: true);
            numbers.rectTransform.HBand(true, 262, 84, Left, Right);
            advice = Ui.Label("Advice", Panel, "", Theme.Body, 17, Theme.Safety, TextAnchor.UpperLeft, wrap: true);
            advice.rectTransform.HBand(true, 350, 44, Left, Right);

            Ui.Label("ActionsCaption", Panel, "RITMO DE HOJE", Theme.MonoBold, 13, Theme.Safety).rectTransform.HBand(true, 402, 18, Left, Right);
            normal = ActionButton("DevNormal", "TRABALHO NORMAL", 0, () => Apply(() => state.SetOvertime(dev.Id, false) && state.SetRest(dev.Id, false)));
            overtime = ActionButton("DevOvertime", "HORA EXTRA", 1, () => Apply(() => state.SetOvertime(dev.Id, !dev.Overtime)));
            rest = ActionButton("DevRest", "FOLGA HOJE", 2, () => Apply(() => state.SetRest(dev.Id, !dev.Resting)));
            ai = ActionButton("DevAi", "USAR IA", 3, () => Apply(() => state.SetAi(dev.Id, !dev.UsingAi)));

            var close = Ui.Button("CloseDevMenu", Panel, "VOLTAR AO QUADRO", Ui.ButtonStyle.Primary, () => onClose?.Invoke(), 26);
            close.Rect.Place(new Vector2(0, 0), new Vector2(Left, 36), new Vector2(340, 64));
        }

        Ui.UiButton ActionButton(string id, string label, int index, Action click)
        {
            const float w = 212, gap = 12;
            var b = Ui.Button(id, Panel, label, Ui.ButtonStyle.Secondary, () => click(), 19);
            b.Rect.Place(new Vector2(0, 1), new Vector2(Left + index * (w + gap), -428), new Vector2(w, 60));
            return b;
        }

        public void ShowFor(GameState s, Developer d)
        {
            state = s;
            dev = d;
            Refresh();
            Show();
        }

        void Apply(Func<bool> change)
        {
            if (change()) Refresh();
        }

        void Refresh()
        {
            var team = state.Team;
            var level = team.LevelOf(dev);
            var trait = Traits.Get(dev.Def.trait);

            caption.text = "DIA " + state.Day.ToString("00") + " · MORAL DA EQUIPE " + team.Morale + " · CUSTO DO DIA " + Theme.Money(state.DailyCost);
            head.sprite = Crew.Head(dev.Def.appearance);
            nameLabel.text = dev.Name;
            role.text = SeniorityName(dev.Def.seniority) + " · " + (dev.Def.skill == Skill.Testing ? "TESTES" : "DESENVOLVIMENTO") +
                        (dev.Def.trait != Trait.None ? " · " + trait.Name.ToUpperInvariant() : "");
            staminaFill.anchorMax = new Vector2(Mathf.Clamp01(dev.Stamina / 100f), 1);
            staminaFill.GetComponent<Image>().color = WorkerView.StaminaColor(dev.Stamina);
            staminaText.text = "STAMINA " + dev.Stamina + " · RENDE " + team.StaminaPercent(dev) + "%";
            where.text = WhereText();
            numbers.text = "Rende " + level.output + " pontos por dia (um dia de trabalho são " + team.Def.pointsPerDay + "). Dá conta de cartões até complexidade " +
                           level.maxComplexity + "; acima disso rende metade e erra o dobro. Risco de bug ×" + level.bugModifier.ToString("0.0") +
                           ". Salário " + Theme.Money(team.SalaryOf(dev)) + " hoje." + (trait.Detail != null && dev.Def.trait != Trait.None ? " " + trait.Detail : "");
            advice.text = Advice();
            RefreshButtons();
        }

        string WhereText()
        {
            if (dev.Absent) return "Faltou hoje: a moral da equipe está muito baixa.";
            if (dev.Resting) return "De folga hoje: não trabalha e recupera energia. Volta amanhã.";
            if (dev.IsFree) return "Livre: ninguém da área precisa de ajuda agora. Quando entrar cartão, a equipe chama.";

            var card = state.Board.Find(dev.CardId);
            var col = state.Board.Columns[card.ColumnIndex];
            int points = state.Team.GetOutput(dev, card, state.Board, dev.Helping);
            return (dev.Helping ? "Ajudando em par em " : "Trabalhando em ") + card.Id + " · " + card.Title + " (" + col.Title + "): hoje rende " + points + " pontos.";
        }

        string Advice()
        {
            if (dev.Absent) return "";
            if (dev.IsExhausted) return "Exausto: rende pouco e erra mais. Uma folga hoje recupera bastante.";
            if (dev.Overtime && dev.IsTired) return "A hora extra está cansando. Desligue antes que vire exaustão.";
            if (dev.Overtime) return "Hora extra ligada: rende mais, cansa o dobro, custa mais e baixa a moral. Vale até você desligar.";
            if (dev.IsTired) return "Cansado: evite hora extra.";
            return "";
        }

        void RefreshButtons()
        {
            bool canAct = state.CanAct && !dev.Absent;
            SetChoice(normal, !dev.Overtime && !dev.Resting, canAct);
            SetChoice(overtime, dev.Overtime, canAct);
            SetChoice(rest, dev.Resting, canAct);
            ai.Rect.gameObject.SetActive(state.AiAvailable);
            SetChoice(ai, dev.UsingAi, canAct);
        }

        /// <summary>A escolha ligada fica amarela (estilo primário), como nas outras telas.</summary>
        static void SetChoice(Ui.UiButton b, bool on, bool enabled)
        {
            var normal = on ? Theme.Safety : Theme.PanelRaised;
            var colors = b.Button.colors;
            colors.normalColor = colors.selectedColor = normal;
            colors.highlightedColor = Color.Lerp(normal, Color.white, on ? 0.18f : 0.12f);
            colors.pressedColor = Color.Lerp(normal, Color.black, 0.15f);
            colors.disabledColor = new Color(normal.r, normal.g, normal.b, 0.35f);
            b.Button.colors = colors;
            b.Label.color = on ? Theme.Ink : Theme.Text;
            b.Button.interactable = enabled;
        }

        static string SeniorityName(Seniority s)
        {
            switch (s)
            {
                case Seniority.Junior: return "JÚNIOR";
                case Seniority.Senior: return "SÊNIOR";
                case Seniority.TechLead: return "TECH LEAD";
                default: return "PLENO";
            }
        }
    }
}
