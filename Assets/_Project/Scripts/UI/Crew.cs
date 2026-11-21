using KanbanFactory.Gameplay;
using System.Collections.Generic;
using UnityEngine;

namespace KanbanFactory.UI
{
    /// <summary>Pose de um integrante da equipe. Cada uma mostra o estado da vaga de trabalho.</summary>
    public enum Pose
    {
        /// <summary>Digitando no notebook: há cartão em andamento.</summary>
        Work,
        /// <summary>Notebook fechado e o objeto da mesa (café, celular, livro...): vaga livre.</summary>
        Idle,
        /// <summary>Braços para cima: a etapa terminou, o cartão pode ser puxado.</summary>
        Happy,
        /// <summary>Mãos na cabeça: a etapa atrasou ou o ambiente caiu.</summary>
        Stuck,
        /// <summary>Cadeira vazia: falta ou férias.</summary>
        Absent,
        /// <summary>Cabeça baixa, olhos meio fechados e "z": stamina baixa (ADR-0033).</summary>
        Tired,
        /// <summary>Digitando com a tela cor de aço: a pessoa usa IA (ADR-0037).</summary>
        AiWork,
        /// <summary>De pé andando pelo escritório, sem mesa.</summary>
        Walk,
        Coffee
    }

    /// <summary>
    /// Equipe desenhada em pixel art no código (16x20 px, escala inteira, sem arte de terceiros). Cada pessoa tem
    /// um visual próprio (<see cref="Looks"/>, ADR-0080): pele, cabelo, barba, óculos, acessório, roupa da área e o
    /// objeto que deixa na mesa. O boneco reage ao estado do cartão que está com ela.
    /// </summary>
    public static class Crew
    {
        public const int W = 16, H = 20;

        static readonly string[] names =
        {
            GameText.Get("pessoas.crew.ana"), GameText.Get("pessoas.crew.beto"), GameText.Get("pessoas.crew.caio"),
            GameText.Get("pessoas.crew.duda"), GameText.Get("pessoas.crew.eli")
        };

        static readonly Dictionary<int, Sprite> cache = new Dictionary<int, Sprite>();
        static readonly Dictionary<int, Sprite> heads = new Dictionary<int, Sprite>();

        public static int Count => names.Length;

        /// <summary>Índice do boneco de quem fez o jogo (créditos), fora da equipe e do mentor.</summary>
        public const int DevMember = Looks.Developer;

        public static string Name(int member) =>
            member == DevMember ? GameText.Get("pessoas.crew.dev") : member >= 0 && member < names.Length ? names[member] : (GameText.Get("pessoas.crew.pessoa") + " ") + (member + 1);

        /// <summary>Quadro de animação para o tempo <paramref name="t"/> (segundos).</summary>
        public static int FrameAt(Pose pose, float t)
        {
            switch (pose)
            {
                case Pose.Work: return (int)(t / 0.28f) % 2;
                case Pose.Coffee: return t % 1.3f < 0.85f ? 1 : 0;
                case Pose.Happy: return (int)(t / 0.42f) % 2;
                case Pose.Stuck: return (int)(t / 0.5f) % 2;
                // Livre: de vez em quando pisca e mexe no objeto da mesa (gole de café, olhada no celular).
                case Pose.Idle: return t % 3.2f < 0.5f ? 1 : 0;
                case Pose.Tired: return (int)(t / 0.9f) % 2;
                case Pose.AiWork: return (int)(t / 0.2f) % 2;
                case Pose.Walk: return (int)(t / 0.18f) % 2;
                default: return 0;
            }
        }

        public static Sprite Get(int member, Pose pose, int frame) => Get(member, pose, frame, null);

        /// <summary>O boneco com a roupa da área (ADR-0080): moletom para quem desenvolve, crachá e gola para quem testa.</summary>
        public static Sprite Get(int member, Pose pose, int frame, Skill? area)
        {
            int dress = area == null ? 0 : area == Skill.Development ? 1 : 2;
            int key = ((member * 9 + (int)pose) * 2 + frame) * 3 + dress;
            // "!= null" do Unity: no Editor o Play mode entra sem recarregar o domínio, e o cache estático
            // guarda sprites que a sessão anterior destruiu. Destruído, desenha de novo.
            if (cache.TryGetValue(key, out var s) && s != null) return s;
            var tex = Render(Looks.Of(member), pose, frame, dress);
            s = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0), 100f);
            cache[key] = s;
            return s;
        }

        /// <summary>Só o rosto, para o selo no cartão: mostra quem está com ele.</summary>
        public static Sprite Head(int member)
        {
            if (heads.TryGetValue(member, out var s) && s != null) return s;
            var tex = Render(Looks.Of(member), Pose.Idle, 0, 0);
            s = Sprite.Create(tex, new Rect(2, H - 11, 12, 11), new Vector2(0.5f, 0.5f), 100f);
            heads[member] = s;
            return s;
        }

        /// <summary>Rosto do mentor para a caixa de diálogo (personagens.md): cachos claros, óculos e barba curta.</summary>
        public static Sprite MentorHead() => Head(Looks.Mentor);

        /// <summary>Rosto de quem fala nos eventos (ADR-0038): um desenho fixo por papel, fora da equipe.</summary>
        public static Sprite SpeakerHead(string speaker)
        {
            int n = 0;
            foreach (char c in speaker ?? "") n = (n * 31 + c) & 0xFFFF;
            return Head(names.Length * 2 + n % 7);
        }

        // ---- Desenho ----------------------------------------------------------------------------

        static Color32[] px;

        static void Fill(int x, int y, int w, int h, Color c)
        {
            var c32 = (Color32)c;
            for (int yy = y; yy < y + h; yy++)
                for (int xx = x; xx < x + w; xx++)
                    if (xx >= 0 && xx < W && yy >= 0 && yy < H)
                        px[(H - 1 - yy) * W + xx] = c32; // y cresce para baixo no desenho
        }

        static Color Shade(Color c, float amount) => Color.Lerp(c, Theme.Ink, amount);

        static Texture2D Render(Look m, Pose pose, int frame, int dress)
        {
            px = new Color32[W * H];
            var skin = Theme.CrewSkin[m.Skin % Theme.CrewSkin.Length];
            var hair = Theme.CrewHair[m.HairColor % Theme.CrewHair.Length];
            var shirt = Theme.CrewShirt[m.Shirt % Theme.CrewShirt.Length];

            if (pose == Pose.Walk) DrawWalker(m, skin, hair, shirt, frame, dress);
            else DrawAtDesk(m, pose, frame, skin, hair, shirt, dress);

            Outline();
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { name = "crew", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }

        static void DrawAtDesk(Look m, Pose pose, int frame, Color skin, Color hair, Color shirt, int dress)
        {
            if (pose == Pose.Absent)
            {
                Fill(4, 6, 8, 9, Theme.CrewChair);       // encosto da cadeira vazia
                Fill(5, 7, 6, 7, Theme.CrewChairDark);
            }
            else
            {
                // Cansado: cabeça um pixel mais baixa e ombros caídos (personagens.md).
                int dy = pose == Pose.Tired ? 1 : 0;
                DrawHead(m, pose, frame, skin, hair, dy);
                Fill(7, 9 + dy, 2, 1, skin);
                if (pose == Pose.Tired)
                {
                    Fill(4, 11, 8, 5, shirt);
                    Fill(3, 12, 1, 3, shirt);
                    Fill(12, 12, 1, 3, shirt);
                    Fill(7, 11, 2, 1, skin);
                    DrawClothes(m, shirt, dress, 11, 4);
                }
                else
                {
                    Fill(3, 10, 10, 6, shirt);
                    Fill(7, 10, 2, 1, skin);
                    DrawClothes(m, shirt, dress, 10, 3);
                }
            }

            DrawArms(pose, frame, skin, shirt);

            // Mesa
            Fill(0, 15, 16, 1, Theme.CrewDeskTop);
            Fill(1, 16, 14, 4, Theme.CrewDesk);

            DrawLaptop(m, pose, frame, skin);
        }

        /// <summary>Roupa da área e estampa: moletom com cordão (dev), gola e crachá (QA), e um detalhe que varia por pessoa.</summary>
        static void DrawClothes(Look m, Color shirt, int dress, int top, int left)
        {
            var dark = Shade(shirt, 0.35f);
            if (dress == 1)
            {
                Fill(left + 1, top, 2, 1, dark);          // capuz caído nos ombros
                Fill(left + 7, top, 2, 1, dark);
                Fill(7, top + 1, 1, 2, Theme.Paper);      // cordão do moletom
                Fill(8, top + 1, 1, 2, Theme.Paper);
            }
            else if (dress == 2)
            {
                Fill(6, top, 1, 1, Theme.Paper);          // gola
                Fill(9, top, 1, 1, Theme.Paper);
                Fill(10, top + 2, 2, 2, Theme.Safety);    // crachá de QA
            }
            if (m.Gear == 1 && dress != 2) Fill(left + 1, top + 3, 8, 1, dark);   // listra
            else if (m.Gear == 2 && dress != 2) Fill(10, top + 2, 2, 1, dark);    // bolso
        }

        static void DrawHead(Look m, Pose pose, int frame, Color skin, Color hair, int dy)
        {
            DrawHairBack(m.Hair, hair, dy);
            // Rosto
            Fill(4, 3 + dy, 8, 6, skin);
            DrawHairFront(m.Hair, hair, skin, dy);
            DrawBeard(m.Beard, hair, skin, dy);
            DrawAccessory(m, dy);

            // Olhos: piscam no quadro 1 da pose livre; meio fechados no cansaço
            bool closed = (pose == Pose.Idle && frame == 1) || pose == Pose.Tired;
            if (closed)
            {
                Fill(5, 6 + dy, 2, 1, Theme.Ink);
                Fill(9, 6 + dy, 2, 1, Theme.Ink);
            }
            else
            {
                if (m.Glasses)
                {
                    Fill(5, 4 + dy, 2, 1, Theme.CrewGear);
                    Fill(9, 4 + dy, 2, 1, Theme.CrewGear);
                    Fill(5, 5 + dy, 6, 1, Theme.Steel);
                }
                Fill(6, 5 + dy, 1, 2, Theme.Ink);
                Fill(9, 5 + dy, 1, 2, Theme.Ink);
            }
            // Boca (a barba cheia deixa a boca à vista)
            if (pose == Pose.Stuck) Fill(7, 7 + dy, 2, 2, Theme.Ink);
            else if (pose == Pose.Happy) { Fill(6, 7 + dy, 4, 1, Theme.Ink); Fill(7, 8 + dy, 2, 1, Theme.Ink); }
            else if (pose == Pose.Tired) Fill(6, 8 + dy, 3, 1, Theme.Ink);
            else Fill(7, 8 + dy, 2, 1, Theme.Ink);
        }

        static void DrawHairBack(HairStyle style, Color hair, int dy)
        {
            switch (style)
            {
                case HairStyle.Long: Fill(3, 3 + dy, 10, 8, hair); break;
                case HairStyle.Bun: Fill(6, 0 + dy, 4, 2, hair); break;
                case HairStyle.Ponytail: Fill(12, 4 + dy, 2, 5, hair); break;
                case HairStyle.Afro: Fill(2, 0 + dy, 12, 7, hair); break;
                case HairStyle.Bob: Fill(3, 3 + dy, 10, 5, hair); break;
            }
        }

        static void DrawHairFront(HairStyle style, Color hair, Color skin, int dy)
        {
            switch (style)
            {
                case HairStyle.Bald:
                    Fill(3, 4 + dy, 1, 2, hair);           // só as laterais
                    Fill(12, 4 + dy, 1, 2, hair);
                    Fill(5, 2 + dy, 6, 1, skin);
                    Fill(4, 3 + dy, 8, 1, skin);
                    return;
                case HairStyle.Buzz:
                    Fill(4, 2 + dy, 8, 1, Shade(hair, 0.1f));
                    Fill(4, 3 + dy, 8, 1, Color.Lerp(hair, skin, 0.5f));
                    return;
                case HairStyle.Afro:
                    Fill(4, 3 + dy, 8, 1, hair);
                    return;
                case HairStyle.Bob:
                    Fill(4, 2 + dy, 8, 2, hair);
                    Fill(3, 3 + dy, 1, 5, hair);
                    Fill(12, 3 + dy, 1, 5, hair);
                    return;
            }
            Fill(4, 2 + dy, 8, 2, hair);
            Fill(3, 3 + dy, 1, 3, hair);
            Fill(12, 3 + dy, 1, 3, hair);
            if (style == HairStyle.Curly)
            {
                Fill(3, 1 + dy, 10, 2, hair);
                Fill(4, 0 + dy, 2, 1, hair);
                Fill(9, 0 + dy, 2, 1, hair);
            }
            else if (style == HairStyle.Spiky)
            {
                Fill(4, 1 + dy, 1, 1, hair);
                Fill(6, 1 + dy, 1, 1, hair);
                Fill(8, 1 + dy, 1, 1, hair);
                Fill(10, 1 + dy, 1, 1, hair);
            }
            else if (style == HairStyle.Ponytail) Fill(11, 2 + dy, 2, 1, hair);
        }

        static void DrawBeard(Beard beard, Color hair, Color skin, int dy)
        {
            switch (beard)
            {
                case Beard.Stubble:
                    var stubble = Color.Lerp(skin, hair, 0.45f);
                    Fill(5, 8 + dy, 6, 1, stubble);
                    Fill(4, 7 + dy, 1, 1, stubble);
                    Fill(11, 7 + dy, 1, 1, stubble);
                    break;
                case Beard.Mustache:
                    Fill(6, 7 + dy, 4, 1, hair);
                    break;
                case Beard.Full:
                    Fill(4, 7 + dy, 8, 2, hair);
                    Fill(5, 9 + dy, 6, 1, hair);
                    Fill(7, 8 + dy, 2, 1, skin);           // queixo à vista em volta da boca
                    break;
            }
        }

        static void DrawAccessory(Look m, int dy)
        {
            var cap = Theme.CrewShirt[(m.Shirt + 3) % Theme.CrewShirt.Length];
            switch (m.Accessory)
            {
                case Accessory.Headphones:
                    Fill(3, 1 + dy, 10, 1, Theme.CrewGear);
                    Fill(2, 4 + dy, 2, 3, Theme.CrewGear);
                    Fill(12, 4 + dy, 2, 3, Theme.CrewGear);
                    break;
                case Accessory.Beanie:
                    Fill(3, 0 + dy, 10, 3, cap);
                    Fill(3, 2 + dy, 10, 1, Shade(cap, 0.3f));
                    break;
                case Accessory.Cap:
                    Fill(4, 1 + dy, 8, 2, cap);
                    Fill(10, 2 + dy, 4, 1, Shade(cap, 0.3f));   // aba
                    break;
                case Accessory.Earring:
                    Fill(12, 7 + dy, 1, 1, Theme.Safety);
                    break;
            }
        }

        static void DrawArms(Pose pose, int frame, Color skin, Color shirt)
        {
            switch (pose)
            {
                case Pose.Happy:
                {
                    int top = frame == 0 ? 1 : 3;
                    Fill(1, top + 2, 2, 10 - top, shirt);
                    Fill(13, top + 2, 2, 10 - top, shirt);
                    Fill(1, top, 2, 2, skin);
                    Fill(13, top, 2, 2, skin);
                    break;
                }
                case Pose.Stuck:
                    Fill(2, 5, 2, 6, shirt);
                    Fill(12, 5, 2, 6, shirt);
                    Fill(3, 3, 2, 2, skin);
                    Fill(11, 3, 2, 2, skin);
                    Fill(14, frame == 0 ? 4 : 6, 1, 2, Theme.CrewSweat);
                    break;
                case Pose.Tired:
                    // "z" subindo sobre a cabeça, um pixel por quadro
                    Fill(13, frame == 0 ? 2 : 1, 2, 1, Theme.TextMuted);
                    Fill(14, frame == 0 ? 1 : 0, 1, 1, Theme.TextMuted);
                    break;
            }
        }

        static void DrawLaptop(Look m, Pose pose, int frame, Color skin)
        {
            switch (pose)
            {
                case Pose.Work:
                case Pose.Happy:
                case Pose.Stuck:
                case Pose.AiWork:
                    Fill(5, 11, 6, 4, Theme.CrewLaptop);
                    Fill(7, 12, 2, 2, ScreenColor(pose, frame));
                    if (pose == Pose.AiWork)
                    {
                        // Brilho de tela cor de aço (personagens.md): o assistente de IA está ligado.
                        Fill(6, 12, 4, 2, ScreenColor(pose, frame));
                        if (frame == 0) Fill(11, 10, 1, 1, Theme.CrewSweat);
                    }
                    if (pose == Pose.Work || pose == Pose.AiWork)
                    {
                        Fill(3, frame == 0 ? 13 : 14, 2, frame == 0 ? 2 : 1, skin);
                        Fill(11, frame == 0 ? 14 : 13, 2, frame == 0 ? 1 : 2, skin);
                    }
                    break;
                case Pose.Tired:
                    Fill(5, 12, 6, 3, Theme.CrewLaptop);
                    Fill(7, 13, 2, 1, Theme.TextMuted);
                    Fill(3, 14, 2, 1, skin);
                    Fill(11, 14, 2, 1, skin);
                    break;
                case Pose.Coffee:
                    Fill(5, 14, 5, 1, Theme.CrewLaptop);
                    int cupY = frame == 1 ? 8 : 12;
                    Fill(10, cupY, 3, 3, Theme.Paper);
                    Fill(13, cupY + 1, 2, 1, Theme.Paper);
                    Fill(13, cupY + 2, 2, 2, skin);
                    break;
                case Pose.Idle:
                    Fill(5, 14, 5, 1, Theme.CrewLaptop);
                    Fill(3, 14, 2, 1, skin);
                    DrawDeskProp(m.Prop, frame, skin);
                    break;
                case Pose.Absent:
                    Fill(5, 14, 6, 1, Theme.CrewLaptop);
                    break;
            }
        }

        /// <summary>O objeto da mesa de cada pessoa (ADR-0080). No quadro 1 ela mexe nele: gole, olhada, página virada.</summary>
        static void DrawDeskProp(DeskProp prop, int frame, Color skin)
        {
            int lift = frame == 1 ? 1 : 0;
            switch (prop)
            {
                case DeskProp.Coffee:
                    Fill(11, 12 - lift, 3, 3, Theme.Paper);
                    Fill(14, 13 - lift, 1, 1, Theme.Paper);
                    break;
                case DeskProp.Tea:
                    Fill(11, 12 - lift, 3, 3, Theme.CrewTea);
                    Fill(12, 11 - lift, 1, 1, Theme.Paper);    // a etiqueta do saquinho
                    break;
                case DeskProp.Phone:
                    Fill(11, 12 - lift, 2, 3, Theme.CrewGear);
                    Fill(11, 12 - lift, 2, 1, frame == 1 ? Theme.Steel : Theme.CrewGear);
                    Fill(13, 13 - lift, 1, 2, skin);
                    break;
                case DeskProp.Duck:
                    Fill(11, 13, 3, 2, Theme.Safety);
                    Fill(12, 12 - lift, 2, 1, Theme.Safety);
                    Fill(14, 12 - lift, 1, 1, Theme.Partial);  // bico
                    break;
                case DeskProp.Book:
                    Fill(11, 13, 4, 2, Theme.CrewBook);
                    Fill(11, 13, 4, 1, frame == 1 ? Theme.Paper : Theme.CrewBook);
                    break;
            }
        }

        static Color ScreenColor(Pose pose, int frame)
        {
            if (pose == Pose.Stuck) return Theme.Error;
            if (pose == Pose.AiWork) return frame == 0 ? Theme.Steel : Color.Lerp(Theme.Steel, Color.white, 0.35f);
            return Theme.Text;
        }

        /// <summary>De pé, sem mesa: anda pelo escritório (café, reunião). Pernas e braços alternam a cada quadro.</summary>
        static void DrawWalker(Look m, Color skin, Color hair, Color shirt, int frame, int dress)
        {
            DrawHead(m, Pose.Walk, frame, skin, hair, 0);
            Fill(7, 9, 2, 1, skin);
            Fill(4, 10, 8, 5, shirt);
            Fill(7, 10, 2, 1, skin);
            DrawClothes(m, shirt, dress, 10, 4);
            // Braços balançando
            Fill(3, frame == 0 ? 10 : 11, 1, 4, shirt);
            Fill(12, frame == 0 ? 11 : 10, 1, 4, shirt);
            Fill(3, frame == 0 ? 14 : 15, 1, 1, skin);
            Fill(12, frame == 0 ? 15 : 14, 1, 1, skin);
            // Pernas: abertas no quadro 0, juntas no 1
            if (frame == 0)
            {
                Fill(4, 15, 3, 4, Theme.CrewDeskTop);
                Fill(9, 15, 3, 4, Theme.CrewDeskTop);
                Fill(3, 19, 4, 1, Theme.Ink);
                Fill(9, 19, 4, 1, Theme.Ink);
            }
            else
            {
                Fill(5, 15, 6, 4, Theme.CrewDeskTop);
                Fill(5, 19, 2, 1, Theme.Ink);
                Fill(9, 19, 2, 1, Theme.Ink);
            }
        }

        /// <summary>Contorno de 1 px em grafite: o boneco se destaca de qualquer fundo.</summary>
        static void Outline()
        {
            var ink = (Color32)Theme.Ink;
            var copy = (Color32[])px.Clone();
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    if (copy[y * W + x].a != 0) continue;
                    bool edge = (x > 0 && copy[y * W + x - 1].a != 0) || (x < W - 1 && copy[y * W + x + 1].a != 0) ||
                                (y > 0 && copy[(y - 1) * W + x].a != 0) || (y < H - 1 && copy[(y + 1) * W + x].a != 0);
                    if (edge) px[y * W + x] = ink;
                }
        }
    }
}
