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
        /// <summary>Notebook fechado e café: vaga livre.</summary>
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
        Walk
    }

    /// <summary>
    /// Equipe desenhada em pixel art no código (16x20 px, escala inteira, sem arte de terceiros).
    /// Cada vaga de WIP é uma pessoa; o boneco reage ao estado do cartão que está com ela.
    /// </summary>
    public static class Crew
    {
        public const int W = 16, H = 20;
        enum Hair { Short, Long, Curly, Bun }

        struct Member
        {
            public string Name;
            public int Skin, HairColor, Shirt;
            public Hair Style;
            public bool Glasses;
        }

        static readonly Member[] members =
        {
            new Member { Name = GameText.Get("pessoas.crew.ana"), Skin = 0, HairColor = 1, Shirt = 0, Style = Hair.Long },
            new Member { Name = GameText.Get("pessoas.crew.beto"), Skin = 2, HairColor = 0, Shirt = 1, Style = Hair.Short },
            new Member { Name = GameText.Get("pessoas.crew.caio"), Skin = 1, HairColor = 3, Shirt = 2, Style = Hair.Curly },
            new Member { Name = GameText.Get("pessoas.crew.duda"), Skin = 1, HairColor = 4, Shirt = 3, Style = Hair.Bun },
            new Member { Name = GameText.Get("pessoas.crew.eli"), Skin = 0, HairColor = 2, Shirt = 4, Style = Hair.Short }
        };

        static readonly Dictionary<int, Sprite> cache = new Dictionary<int, Sprite>();
        static readonly Dictionary<int, Sprite> heads = new Dictionary<int, Sprite>();

        public static int Count => members.Length;

        /// <summary>Índice do boneco de quem fez o jogo (créditos), fora da equipe e do mentor.</summary>
        public const int DevMember = 1000;

        /// <summary>O dev do jogo: cabelo curto escuro, óculos e camisa roxa.</summary>
        static readonly Member Dev = new Member { Name = GameText.Get("pessoas.crew.dev"), Skin = 1, HairColor = 0, Shirt = 3, Style = Hair.Short, Glasses = true };

        public static string Name(int member) =>
            member == DevMember ? Dev.Name : member < members.Length ? members[member].Name : (GameText.Get("pessoas.crew.pessoa") + " ") + (member + 1);

        /// <summary>Quadro de animação para o tempo <paramref name="t"/> (segundos).</summary>
        public static int FrameAt(Pose pose, float t)
        {
            switch (pose)
            {
                case Pose.Work: return (int)(t / 0.28f) % 2;
                case Pose.Happy: return (int)(t / 0.42f) % 2;
                case Pose.Stuck: return (int)(t / 0.5f) % 2;
                case Pose.Idle: return t % 3.2f < 0.16f ? 1 : 0;
                case Pose.Tired: return (int)(t / 0.9f) % 2;
                case Pose.AiWork: return (int)(t / 0.2f) % 2;
                case Pose.Walk: return (int)(t / 0.18f) % 2;
                default: return 0;
            }
        }

        public static Sprite Get(int member, Pose pose, int frame)
        {
            int key = (member * 8 + (int)pose) * 2 + frame;
            // "!= null" do Unity: no Editor o Play mode entra sem recarregar o domínio, e o cache estático
            // guarda sprites que a sessão anterior destruiu. Destruído, desenha de novo.
            if (cache.TryGetValue(key, out var s) && s != null) return s;
            var tex = Render(Of(member), pose, frame);
            s = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0), 100f);
            cache[key] = s;
            return s;
        }

        /// <summary>Só o rosto, para o selo no cartão: mostra quem está com ele.</summary>
        public static Sprite Head(int member)
        {
            if (heads.TryGetValue(member, out var s) && s != null) return s;
            var tex = Render(Of(member), Pose.Idle, 0);
            s = Sprite.Create(tex, new Rect(2, H - 11, 12, 11), new Vector2(0.5f, 0.5f), 100f);
            heads[member] = s;
            return s;
        }

        /// <summary>Mentor do Tutorial (personagens.md): cabelo cacheado claro e camisa cor de aço, fora da equipe.</summary>
        static readonly Member Mentor = new Member { Name = GameText.Get("pessoas.crew.teo"), Skin = 2, HairColor = 2, Shirt = 0, Style = Hair.Curly };

        static Sprite mentorHead;

        /// <summary>Rosto do mentor para a caixa de diálogo.</summary>
        public static Sprite MentorHead()
        {
            if (mentorHead != null) return mentorHead;
            var tex = Render(Mentor, Pose.Idle, 0);
            mentorHead = Sprite.Create(tex, new Rect(2, H - 11, 12, 11), new Vector2(0.5f, 0.5f), 100f);
            return mentorHead;
        }

        /// <summary>Rosto de quem fala nos eventos (ADR-0038): um desenho fixo por papel, fora da equipe.</summary>
        public static Sprite SpeakerHead(string speaker)
        {
            int n = 0;
            foreach (char c in speaker ?? "") n = (n * 31 + c) & 0xFFFF;
            return Head(members.Length * 2 + n % 7);
        }

        static Member Of(int member)
        {
            if (member == DevMember) return Dev;
            if (member < members.Length) return members[member];
            var m = members[member % members.Length];
            m.Shirt = (m.Shirt + 1 + member / members.Length) % Theme.CrewShirt.Length;
            return m;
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

        static Texture2D Render(Member m, Pose pose, int frame)
        {
            px = new Color32[W * H];
            var skin = Theme.CrewSkin[m.Skin % Theme.CrewSkin.Length];
            var hair = Theme.CrewHair[m.HairColor % Theme.CrewHair.Length];
            var shirt = Theme.CrewShirt[m.Shirt % Theme.CrewShirt.Length];

            if (pose == Pose.Walk) DrawWalker(m, skin, hair, shirt, frame);
            else DrawAtDesk(m, pose, frame, skin, hair, shirt);

            Outline();
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { name = "crew", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }

        static void DrawAtDesk(Member m, Pose pose, int frame, Color skin, Color hair, Color shirt)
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
                }
                else
                {
                    Fill(3, 10, 10, 6, shirt);
                    Fill(7, 10, 2, 1, skin);
                }
            }

            DrawArms(pose, frame, skin, shirt);

            // Mesa
            Fill(0, 15, 16, 1, Theme.CrewDeskTop);
            Fill(1, 16, 14, 4, Theme.CrewDesk);

            DrawLaptop(pose, frame, skin);
        }

        static void DrawHead(Member m, Pose pose, int frame, Color skin, Color hair, int dy)
        {
            // Cabelo atrás do rosto
            if (m.Style == Hair.Long) Fill(3, 3 + dy, 10, 8, hair);
            if (m.Style == Hair.Bun) Fill(6, 0 + dy, 4, 2, hair);
            // Rosto
            Fill(4, 3 + dy, 8, 6, skin);
            Fill(4, 2 + dy, 8, 2, hair);
            Fill(3, 3 + dy, 1, 3, hair);
            Fill(12, 3 + dy, 1, 3, hair);
            if (m.Style == Hair.Curly)
            {
                Fill(3, 1 + dy, 10, 2, hair);
                Fill(4, 0 + dy, 2, 1, hair);
                Fill(9, 0 + dy, 2, 1, hair);
            }
            // Olhos: piscam no quadro 1 da pose livre; meio fechados no cansaço
            bool closed = (pose == Pose.Idle && frame == 1) || pose == Pose.Tired;
            if (closed)
            {
                Fill(5, 6 + dy, 2, 1, Theme.Ink);
                Fill(9, 6 + dy, 2, 1, Theme.Ink);
            }
            else
            {
                if (m.Glasses) Fill(5, 5 + dy, 6, 1, Theme.Steel);
                Fill(6, 5 + dy, 1, 2, Theme.Ink);
                Fill(9, 5 + dy, 1, 2, Theme.Ink);
            }
            // Boca
            if (pose == Pose.Stuck) Fill(7, 7 + dy, 2, 2, Theme.Ink);
            else if (pose == Pose.Happy) { Fill(6, 7 + dy, 4, 1, Theme.Ink); Fill(7, 8 + dy, 2, 1, Theme.Ink); }
            else if (pose == Pose.Tired) Fill(6, 8 + dy, 3, 1, Theme.Ink);
            else Fill(7, 8 + dy, 2, 1, Theme.Ink);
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

        static void DrawLaptop(Pose pose, int frame, Color skin)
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
                case Pose.Idle:
                    Fill(5, 14, 5, 1, Theme.CrewLaptop);
                    Fill(3, 14, 2, 1, skin);
                    Fill(11, 12, 3, 3, Theme.Paper);    // caneca de café
                    Fill(14, 13, 1, 1, Theme.Paper);
                    break;
                case Pose.Absent:
                    Fill(5, 14, 6, 1, Theme.CrewLaptop);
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
        static void DrawWalker(Member m, Color skin, Color hair, Color shirt, int frame)
        {
            DrawHead(m, Pose.Walk, frame, skin, hair, 0);
            Fill(7, 9, 2, 1, skin);
            Fill(4, 10, 8, 5, shirt);
            Fill(7, 10, 2, 1, skin);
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
