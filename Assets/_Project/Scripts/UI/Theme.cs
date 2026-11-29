using KanbanFactory.Gameplay;
using UnityEngine;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Identidade "quadro de produção": grafite de chão de fábrica, cartões em papel manilha,
    /// amarelo de segurança só para o que é interativo ou alerta. Cantos retos e sombra dura.
    /// </summary>
    public static class Theme
    {
        static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;

        // Superfícies
        public static readonly Color Floor = Hex("#1D2025");
        public static readonly Color Panel = Hex("#272B31");
        public static readonly Color PanelRaised = Hex("#30353C");
        public static readonly Color Rule = Hex("#3B414A");
        public static readonly Color Paper = Hex("#ECE4D2");
        public static readonly Color PaperDone = Hex("#C9C3B4");
        public static readonly Color Shadow = new Color(0f, 0f, 0f, 0.45f);

        // Texto
        public static readonly Color Ink = Hex("#1E2227");
        public static readonly Color InkMuted = Hex("#6B655A");
        public static readonly Color Text = Hex("#E9E6DF");
        public static readonly Color TextMuted = Hex("#959CA6");

        // Sinais
        public static readonly Color Safety = Hex("#F2B705");
        public static readonly Color SafetyDark = Hex("#8A6A06");
        public static readonly Color Ok = Hex("#5FA777");
        public static readonly Color Error = Hex("#E0533D");
        public static readonly Color Partial = Hex("#D98E2B");
        public static readonly Color Steel = Hex("#4A7FA8");

        // Equipe (Crew): só nos bonecos de pixel art
        public static readonly Color[] CrewSkin = { Hex("#F1C9A5"), Hex("#C98E62"), Hex("#8A5636"), Hex("#E0AC83"), Hex("#5E3A24"), Hex("#FADCC4") };
        public static readonly Color[] CrewHair = { Hex("#2B2118"), Hex("#6B3E1F"), Hex("#D9A441"), Hex("#151515"), Hex("#A0442A"), Hex("#9A9A9A"), Hex("#E8D7B0"), Hex("#4A7FA8") };
        public static readonly Color[] CrewShirt = { Steel, Ok, Partial, Hex("#7A5BA8"), Hex("#3E9C9A"), Hex("#B84A62"), Hex("#4F6B3A"), Hex("#C9B27A"), Hex("#22252A") };
        // Acessórios e objetos de mesa da equipe (ADR-0080)
        public static readonly Color CrewGear = Hex("#24282E");
        public static readonly Color CrewBook = Hex("#B84A62");
        public static readonly Color CrewTea = Hex("#8FB07A");
        public static readonly Color CrewDeskTop = Hex("#5A606A");
        public static readonly Color CrewDesk = Hex("#3B414A");
        public static readonly Color CrewLaptop = Hex("#A7AEB8");
        public static readonly Color CrewChair = Hex("#4A505A");
        public static readonly Color CrewChairDark = Hex("#363B43");
        public static readonly Color CrewSweat = Hex("#8CC4EA");

        public static Color KindColor(CardKind k)
        {
            switch (k)
            {
                case CardKind.Defeito: return Error;
                case CardKind.Critico: return Error;
                case CardKind.Urgente: return Partial;
                default: return Steel;
            }
        }

        public static string KindLabel(CardKind k)
        {
            switch (k)
            {
                case CardKind.Defeito: return GameText.Get("comum.theme.defeito");
                case CardKind.Urgente: return GameText.Get("comum.theme.urgente");
                case CardKind.Critico: return GameText.Get("comum.theme.critico");
                default: return GameText.Get("comum.theme.funcionalidade");
            }
        }

        public static Color OutcomeColor(OutcomeKind o) =>
            o == OutcomeKind.Correct ? Ok : o == OutcomeKind.Partial ? Partial : Error;

        public static string OutcomeLabel(OutcomeKind o) =>
            o == OutcomeKind.Correct ? GameText.Get("comum.theme.acerto") : o == OutcomeKind.Partial ? GameText.Get("comum.theme.parcial") : GameText.Get("comum.theme.erro");

        // Fontes (SIL OFL 1.1, ver docs/LICENSES.md)
        static Font display, displayRegular, body, bodyBold, mono, monoBold;
        public static Font Display => display ? display : display = Load("BigShoulders-Bold");
        public static Font DisplayRegular => displayRegular ? displayRegular : displayRegular = Load("BigShoulders-Regular");
        public static Font Body => body ? body : body = Load("WorkSans-Regular");
        public static Font BodyBold => bodyBold ? bodyBold : bodyBold = Load("WorkSans-Bold");
        public static Font Mono => mono ? mono : mono = Load("IBMPlexMono-Regular");
        public static Font MonoBold => monoBold ? monoBold : monoBold = Load("IBMPlexMono-Bold");

        static Font Load(string name)
        {
            var f = Resources.Load<Font>("Fonts/" + name);
            if (f == null) Debug.LogWarning("Fonte não encontrada: " + name);
            return f;
        }

        // Escala tipográfica (px na referência 1920x1080)
        public const int SizeHero = 132;
        public const int SizeH1 = 56;
        public const int SizeH2 = 30;
        public const int SizeBody = 20;
        public const int SizeSmall = 16;
        public const int SizeCaption = 13;

        // Grid: múltiplos de 8
        public const float Gutter = 24f;
        public const float Gap = 12f;

        /// <summary>Valor curto para listas: R$ 420 mil, R$ 1,2 mi; abaixo de mil, o valor inteiro.</summary>
        public static string MoneyShort(int value)
        {
            int abs = Mathf.Abs(value);
            string sign = value < 0 ? "-" : "";
            if (abs >= 1000000) return sign + "R$ " + Number(abs / 1000000.0, "0.0") + (" " + GameText.Get("comum.theme.mi"));
            if (abs >= 1000) return sign + "R$ " + (abs / 1000) + (" " + GameText.Get("comum.theme.mil"));
            return Money(value);
        }

        public static string Money(int value)
        {
            return (value < 0 ? "-R$ " : "R$ ") + Thousands(Mathf.Abs(value));
        }

        /// <summary>Milhar com ponto, sem depender das culturas instaladas no player.</summary>
        public static string Thousands(int value) =>
            value.ToString("N0", System.Globalization.CultureInfo.InvariantCulture).Replace(',', '.');

        public static string Number(double value, string format = "0.0") =>
            value.ToString(format, System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');

        static int Percent(double chance) => Mathf.RoundToInt((float)chance * 100);

        public static string RiskShort(RiskDef r) =>
            r == null ? "" : (GameText.Get("comum.theme.risco") + " ") + Percent(r.delayChance) + (GameText.Get("comum.theme.de_atraso") + " ") + Percent(r.bugChance) + GameText.Get("comum.theme.de_bug");

        public static string RiskText(RiskDef r, bool weekly) =>
            r == null ? "" : GameText.Get(weekly ? "quadro.week.briefing_delay" : "comum.theme.etapa_pode_nao_terminar_no") + Percent(r.delayChance) + GameText.Get("comum.theme.entrega_pode_gerar_bug_novo") + Percent(r.bugChance) + "%).";
    }
}
