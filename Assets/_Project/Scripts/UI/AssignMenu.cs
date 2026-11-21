using KanbanFactory.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Menu de responsável do cartão (ADR-0074), no estilo de Trello, Linear e Notion: clicar no avatar do cartão abre ao
    /// lado dele a lista das pessoas da área, com o resumo de cada uma (rendimento no cartão, energia, moral, traço e XP).
    /// Uma pessoa por cartão: clicar põe, troca ou tira. Fecha com clique fora ou Esc.
    /// </summary>
    public class AssignMenu : MonoBehaviour
    {
        const float Width = 460, RowH = 86, HeaderH = 52, FooterH = 46, Gap = 10, StatsW = 150;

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
            Ui.Label("Title", body, (GameText.Get("quadro.assign_menu.responsavel") + " ") + card.Id + " · " + col.Def.shortTitle.ToUpperInvariant(), Theme.MonoBold, 13, Theme.Safety)
                .rectTransform.HBand(true, 12, 18, 16, 16);
            Ui.Label("Hint", body, GameText.Get("quadro.assign_menu.uma_pessoa_por_cartao_clique"), Theme.Body, 14, Theme.TextMuted)
                .rectTransform.HBand(true, 30, 18, 16, 16);

            for (int i = 0; i < people.Count; i++) Row(body, people[i], HeaderH + i * RowH);
            if (people.Count == 0)
                Ui.Label("Empty", body, GameText.Get("quadro.assign_menu.ninguem_desta_area_na_equipe"), Theme.Body, 16, Theme.TextMuted).rectTransform.HBand(true, HeaderH + 16, 24, 16, 16);

            Ui.Box("Rule", body, Theme.Rule).rectTransform.HBand(false, FooterH, 1, 12, 12);
            Ui.Label("Footer", body, GameText.Get(team.Def.weekly ? "quadro.week.assign_switch" : "quadro.assign_menu.trocar_de_cartao_comecado_custa"), Theme.Mono, 12, Theme.TextMuted, wrap: true)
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

        /// <summary>
        /// Uma pessoa no menu: rosto, nome, nível e traço; onde está; quanto rende neste cartão; XP; e, à direita, o que o
        /// clique faz e as barras de energia (stamina) e moral. É o resumo para escolher sem abrir o perfil.
        /// </summary>
        void Row(Transform body, Developer d, float y)
        {
            var team = state.Team;
            var option = team.OptionFor(d, card, state.Board);
            bool enabled = option != AssignOption.Away && option != AssignOption.Full;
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
            head.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(10, 0), new Vector2(44, 41));
            if (!enabled) head.color = new Color(1, 1, 1, 0.4f);

            string trait = Traits.Get(d.Def.trait).Name.ToUpperInvariant();
            Ui.Label("Name", row.Rect, d.Name + ("  " + "<size=12>") + ColumnView.SeniorityTag(d.Def.seniority) + " · " + trait + "</size>", Theme.BodyBold, 17, ink)
                .rectTransform.HBand(true, 6, 22, 64, StatsW + 16);
            Ui.Label("State", row.Rect, StateOf(d), Theme.Mono, 12, muted).rectTransform.HBand(true, 28, 16, 64, StatsW + 16);
            Ui.Label("Output", row.Rect, OutputOf(d), Theme.Mono, 12, on ? Theme.Ink : Theme.Text).rectTransform.HBand(true, 45, 16, 64, StatsW + 16);
            Ui.Label("Xp", row.Rect, XpOf(d), Theme.Mono, 12, muted).rectTransform.HBand(true, 61, 16, 64, StatsW + 16);

            var (tag, color) = TagOf(option);
            Ui.Label("Tag", row.Rect, tag, Theme.MonoBold, 12, on ? Theme.Ink : color, TextAnchor.MiddleRight)
                .rectTransform.Place(new Vector2(1, 1), new Vector2(-12, -8), new Vector2(StatsW, 16));
            Bar(row.Rect, "Stamina", GameText.Get("quadro.assign_menu.energia"), d.Stamina, 30, on);
            Bar(row.Rect, "Morale", GameText.Get("quadro.assign_menu.moral"), d.Morale, 52, on);
            if (on) Ui.Box("Check", row.Rect, Theme.Ok).rectTransform.VBand(true, 0, 5);
        }

        /// <summary>Barrinha de 0 a 100, verde, amarela ou vermelha pelos limites de cansaço e moral do jogo.</summary>
        static void Bar(RectTransform row, string name, string caption, int value, float y, bool onPaper)
        {
            var label = Ui.Label(name + "Caption", row, caption, Theme.Mono, 10, onPaper ? Theme.InkMuted : Theme.TextMuted);
            label.rectTransform.Place(new Vector2(1, 1), new Vector2(-12 - StatsW + 58, -y), new Vector2(58, 14));
            var track = Ui.Box(name, row, new Color(0, 0, 0, onPaper ? 0.15f : 0.35f)).rectTransform;
            track.Place(new Vector2(1, 1), new Vector2(-12, -y - 3), new Vector2(StatsW - 64, 8));
            var color = value < TeamState.ExhaustedBelow ? Theme.Error : value < TeamState.TiredBelow ? Theme.Partial : Theme.Ok;
            Ui.Box("Fill", track, color).rectTransform.Anchor(0, 0, Mathf.Clamp01(value / 100f), 1);
        }

        /// <summary>Quanto a pessoa rende neste cartão hoje, em pontos e em parte de um dia de cartão.</summary>
        string OutputOf(Developer d)
        {
            if (!state.Team.CanWorkThisTurn(d)) return GameText.Get("quadro.assign_menu.nao_rende_hoje");
            if (state.IsWeekly)
            {
                int output = state.Team.GetOutput(d, card, state.Board, false) * 5;
                if (d.Resting) output = output * 80 / 100;
                var work = state.PreviewWeeklyWork();
                return d.HasCard(card.Id)
                    ? GameText.Format("quadro.week.planned_points", work.TryGetValue(card.Id, out int planned) ? planned : 0)
                    : GameText.Format("quadro.week.potential_points", output);
            }

            var team = state.Team;
            int points = team.GetOutput(d, card, state.Board, false);
            int perDay = Mathf.Max(1, team.Def.pointsPerDay);
            return (GameText.Get("quadro.assign_menu.rende") + " ") + points + "/" + perDay + (" " + GameText.Get("quadro.assign_menu.pts") + " ") + Mathf.RoundToInt(points * 100f / perDay) + GameText.Get("quadro.assign_menu.do_dia");
        }

        static string XpOf(Developer d)
        {
            if (d.Def.seniority == Seniority.TechLead) return GameText.Get("quadro.assign_menu.xp_nivel_maximo");

            int need = Hiring.XpToPromote(d.Def.seniority);
            return (GameText.Get("quadro.assign_menu.xp") + " ") + (d.Def.xp + d.XpEarned) + "/" + need + " P/ " + ColumnView.SeniorityTag(Hiring.Next(d.Def.seniority));
        }

        string StateOf(Developer d)
        {
            if (d.OnVacation) return GameText.Get("quadro.assign_menu.de_ferias");
            if (d.Absent) return GameText.Get("quadro.assign_menu.faltou_hoje");
            if (state.IsWeekly) return GameText.Format("quadro.week.slots", d.AssignedCount, state.Team.AssignmentLimit(d));
            if (d.Resting) return GameText.Get("quadro.assign_menu.de_folga_hoje");
            string where = d.IsFree ? GameText.Get("quadro.assign_menu.livre") : d.CardId == card.Id ? GameText.Get("quadro.assign_menu.neste_cartao") : (GameText.Get("quadro.assign_menu.em") + " ") + d.CardId;
            if (d.IsExhausted) return where + (" " + GameText.Get("quadro.assign_menu.exausto"));
            if (d.IsTired) return where + (" " + GameText.Get("quadro.assign_menu.cansado"));
            if (d.IsUnhappy) return where + (" " + GameText.Get("quadro.assign_menu.moral_baixa"));
            return where;
        }

        (string, Color) TagOf(AssignOption option)
        {
            switch (option)
            {
                case AssignOption.OnCard: return (GameText.Get("quadro.assign_menu.no_cartao_tirar"), Theme.Ok);
                case AssignOption.Free: return (GameText.Get("quadro.assign_menu.atribuir"), Theme.Safety);
                case AssignOption.Replace: return (GameText.Get("quadro.assign_menu.colocar_no_lugar"), Theme.Safety);
                case AssignOption.Full: return (GameText.Get("quadro.week.full"), Theme.TextMuted);
                case AssignOption.Switch: return (GameText.Get("quadro.assign_menu.trazer_p_ca"), Theme.Partial);
                default: return (GameText.Get("quadro.assign_menu.nao_trabalha_hoje"), Theme.TextMuted);
            }
        }

        void Pick(Developer d)
        {
            bool ok = state.ToggleAssignee(d.Id, card.Id);
            Core.SynthAudioService.Instance.Play(ok ? Core.Sfx.Click : Core.Sfx.Error);
        }
    }
}
