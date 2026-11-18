using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Menu de responsável do cartão (ADR-0074), no estilo de Trello, Linear e Notion: clicar no avatar do cartão abre ao
    /// lado dele a lista das pessoas da área. Quem está no cartão vem primeiro, marcado. Clicar põe, troca ou tira, e o menu
    /// continua aberto para formar par. Fecha com clique fora ou Esc.
    /// </summary>
    public class AssignMenu : MonoBehaviour
    {
        const float Width = 380, RowH = 58, HeaderH = 52, FooterH = 46, Gap = 10;

        static AssignMenu open;

        GameState state;
        Card card;
        RectTransform root, panel, anchor;

        /// <summary>O menu aberto agora, se houver (para testes e para o mentor).</summary>
        public static AssignMenu Current => open;

        public Card Card => card;

        public static void Open(GameState state, Card card, RectTransform anchor)
        {
            Close();
            var canvas = anchor.GetComponentInParent<Canvas>().rootCanvas;
            var rt = Ui.Rect("AssignMenu", canvas.transform);
            rt.Fill();
            var menu = rt.gameObject.AddComponent<AssignMenu>();
            menu.Build(state, card, (RectTransform)canvas.transform, anchor);
            open = menu;
        }

        public static void Close()
        {
            if (open != null) Destroy(open.gameObject);
            open = null;
        }

        void Build(GameState s, Card c, RectTransform canvasRoot, RectTransform at)
        {
            state = s;
            card = c;
            root = canvasRoot;
            anchor = at;

            // Clique fora fecha: um fundo transparente que pega o clique.
            var blocker = Ui.Box("Outside", transform, new Color(0, 0, 0, 0.001f), raycast: true);
            blocker.rectTransform.Fill();
            blocker.gameObject.AddComponent<Button>().onClick.AddListener(Close);

            state.Changed += Rebuild;
            Rebuild();
            if (panel != null) Tween.Pop(panel, 1.04f, 0.14f);
        }

        void OnDestroy()
        {
            if (state != null) state.Changed -= Rebuild;
            if (open == this) open = null;
        }

        void Update()
        {
            var k = UnityEngine.InputSystem.Keyboard.current;
            if (anchor == null || (k != null && k.escapeKey.wasPressedThisFrame)) Close();
        }

        void Rebuild()
        {
            if (!state.CanStaffCard(card) || anchor == null)
            {
                Close();
                return;
            }

            if (panel != null) Destroy(panel.gameObject);
            var team = state.Team;
            var people = team.AssigneesFor(card, state.Board);
            float h = HeaderH + Mathf.Max(1, people.Count) * RowH + FooterH;

            // Popover: sombra dura deslocada e o painel por cima, com o canto de cima à esquerda na posição.
            panel = Ui.Rect("Popover", transform);
            panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0.5f);
            panel.pivot = new Vector2(0, 1);
            panel.anchoredPosition = Position(h);
            panel.sizeDelta = new Vector2(Width, h);
            var shadow = Ui.Box("Shadow", panel, Theme.Shadow).rectTransform;
            shadow.Fill();
            shadow.offsetMin += new Vector2(5, -5);
            shadow.offsetMax += new Vector2(5, -5);
            var body = Ui.Box("Panel", panel, Theme.Panel, raycast: true).rectTransform;
            body.Fill();
            Ui.Box("Stripe", body, Theme.Safety).rectTransform.HBand(true, 0, 4);

            var col = state.Board.Columns[card.ColumnIndex];
            Ui.Label("Title", body, "RESPONSÁVEL · " + card.Id + " · " + col.Def.shortTitle.ToUpperInvariant(), Theme.MonoBold, 13, Theme.Safety)
                .rectTransform.HBand(true, 12, 18, 16, 16);
            Ui.Label("Hint", body, "Clique para pôr ou tirar. Até " + TeamState.MaxPerCard + " por cartão.", Theme.Body, 14, Theme.TextMuted)
                .rectTransform.HBand(true, 30, 18, 16, 16);

            for (int i = 0; i < people.Count; i++) Row(body, people[i], HeaderH + i * RowH);
            if (people.Count == 0)
                Ui.Label("Empty", body, "Ninguém desta área na equipe.", Theme.Body, 16, Theme.TextMuted).rectTransform.HBand(true, HeaderH + 16, 24, 16, 16);

            Ui.Box("Rule", body, Theme.Rule).rectTransform.HBand(false, FooterH, 1, 12, 12);
            Ui.Label("Footer", body, "Trocar de cartão começado custa rendimento amanhã.", Theme.Mono, 12, Theme.TextMuted, wrap: true)
                .rectTransform.HBand(false, 8, FooterH - 14, 16, 16);
        }

        /// <summary>Ao lado do cartão (à direita; à esquerda se não couber), sem sair da tela.</summary>
        Vector2 Position(float h)
        {
            var corners = new Vector3[4];
            anchor.GetWorldCorners(corners);
            Vector2 min = root.InverseTransformPoint(corners[0]), max = root.InverseTransformPoint(corners[2]);
            var r = root.rect;
            float x = max.x + Gap + Width <= r.xMax - 8 ? max.x + Gap : min.x - Gap - Width;
            x = Mathf.Clamp(x, r.xMin + 8, r.xMax - 8 - Width);
            float y = Mathf.Clamp(max.y, r.yMin + 8 + h, r.yMax - 8);
            return new Vector2(x, y);
        }

        void Row(Transform body, Developer d, float y)
        {
            var team = state.Team;
            var option = team.OptionFor(d, card, state.Board);
            bool enabled = option == AssignOption.OnCard || option == AssignOption.Free || option == AssignOption.Switch;
            bool on = option == AssignOption.OnCard;

            var row = Ui.Button("Person " + d.Id, body, "", on ? Ui.ButtonStyle.Option : Ui.ButtonStyle.Secondary, () => Pick(d), 14);
            row.Rect.HBand(true, y, RowH - 6, 10, 10);
            row.Button.interactable = enabled;
            var ink = on ? Theme.Ink : Theme.Text;
            var muted = on ? Theme.InkMuted : Theme.TextMuted;

            var head = Ui.Rect("Head", row.Rect).gameObject.AddComponent<Image>();
            head.sprite = Crew.Head(d.Def.appearance);
            head.raycastTarget = false;
            head.preserveAspect = true;
            head.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(10, 0), new Vector2(40, 37));
            if (!enabled) head.color = new Color(1, 1, 1, 0.4f);

            Ui.Label("Name", row.Rect, d.Name + "  <size=12>" + ColumnView.SeniorityTag(d.Def.seniority) + "</size>", Theme.BodyBold, 17, ink)
                .rectTransform.HBand(true, 6, 22, 60, 120);
            Ui.Label("State", row.Rect, StateOf(d), Theme.Mono, 12, muted).rectTransform.HBand(true, 28, 18, 60, 120);

            var (tag, color) = TagOf(option);
            Ui.Label("Tag", row.Rect, tag, Theme.MonoBold, 12, on ? Theme.Ink : color, TextAnchor.MiddleRight).rectTransform.Anchor(1, 0, 1, 1, -118, 0, 12, 0);
            if (on) Ui.Box("Check", row.Rect, Theme.Ok).rectTransform.VBand(true, 0, 5);
        }

        string StateOf(Developer d)
        {
            if (d.OnVacation) return "DE FÉRIAS";
            if (d.Absent) return "FALTOU HOJE";
            if (d.Resting) return "DE FOLGA HOJE";
            string where = d.IsFree ? "LIVRE" : d.CardId == card.Id ? "NESTE CARTÃO" : "EM " + d.CardId;
            if (d.IsExhausted) return where + " · EXAUSTO";
            if (d.IsTired) return where + " · CANSADO";
            if (d.IsUnhappy) return where + " · MORAL BAIXA";
            return where;
        }

        (string, Color) TagOf(AssignOption option)
        {
            bool pair = state.Team.On(card).Count > 0;
            switch (option)
            {
                case AssignOption.OnCard: return ("NO CARTÃO · TIRAR", Theme.Ok);
                case AssignOption.Free: return (pair ? "ENTRAR EM PAR" : "ATRIBUIR", Theme.Safety);
                case AssignOption.Switch: return (pair ? "TROCAR P/ PAR" : "TROCAR P/ CÁ", Theme.Partial);
                case AssignOption.Full: return ("CARTÃO CHEIO", Theme.TextMuted);
                default: return ("NÃO TRABALHA HOJE", Theme.TextMuted);
            }
        }

        void Pick(Developer d)
        {
            bool ok = state.ToggleAssignee(d.Id, card.Id);
            Core.SynthAudioService.Instance.Play(ok ? Core.Sfx.Click : Core.Sfx.Error);
        }
    }
}
