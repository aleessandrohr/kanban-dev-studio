using System.Collections.Generic;
using UnityEngine;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Objetos do escritório em pixel art desenhada no código (sem arte de terceiros), na mesma escala e com o
    /// mesmo contorno grafite dos bonecos (<see cref="Crew"/>).
    /// </summary>
    public static class OfficeProps
    {
        public enum Prop
        {
            Coffee,
            Plant,
            Shelf,
            Board,
            Bank,
            Hr,
            Server,
            Reception,
            Boxes,
            Sofa,
            PingPong,
            Arcade
        }

        static readonly Dictionary<Prop, Sprite> cache = new Dictionary<Prop, Sprite>();
        static Color32[] px;
        static int w, h;

        public static Vector2Int Size(Prop p)
        {
            switch (p)
            {
                case Prop.Coffee: return new Vector2Int(12, 18);
                case Prop.Plant: return new Vector2Int(12, 18);
                case Prop.Board: return new Vector2Int(26, 22);
                case Prop.Bank: return new Vector2Int(26, 20);
                case Prop.Hr: return new Vector2Int(26, 20);
                case Prop.Server: return new Vector2Int(14, 26);
                case Prop.Reception: return new Vector2Int(30, 18);
                case Prop.Boxes: return new Vector2Int(18, 16);
                case Prop.Sofa: return new Vector2Int(28, 14);
                case Prop.PingPong: return new Vector2Int(30, 16);
                case Prop.Arcade: return new Vector2Int(12, 22);
                default: return new Vector2Int(20, 22);
            }
        }

        public static Sprite Get(Prop p)
        {
            // Sprite destruído pela sessão anterior do Play mode (sem recarregar o domínio): desenha de novo.
            if (cache.TryGetValue(p, out var s) && s != null) return s;

            var size = Size(p);
            w = size.x;
            h = size.y;
            px = new Color32[w * h];
            switch (p)
            {
                case Prop.Coffee: DrawCoffee(); break;
                case Prop.Plant: DrawPlant(); break;
                case Prop.Board: DrawBoard(); break;
                case Prop.Bank: DrawBank(); break;
                case Prop.Hr: DrawHr(); break;
                case Prop.Server: DrawServer(); break;
                case Prop.Reception: DrawReception(); break;
                case Prop.Boxes: DrawBoxes(); break;
                case Prop.Sofa: DrawSofa(); break;
                case Prop.PingPong: DrawPingPong(); break;
                case Prop.Arcade: DrawArcade(); break;
                default: DrawShelf(); break;
            }
            Outline();
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "prop", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px);
            tex.Apply();
            s = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0), 100f);
            cache[p] = s;
            return s;
        }

        /// <summary>Máquina de café: corpo cinza, visor amarelo, xícara no bico.</summary>
        static void DrawCoffee()
        {
            Fill(1, 1, 10, 16, Theme.CrewLaptop);
            Fill(2, 2, 8, 3, Theme.CrewDesk);
            Fill(3, 3, 3, 1, Theme.Safety);
            Fill(8, 3, 1, 1, Theme.Ok);
            Fill(2, 7, 8, 6, Theme.CrewChairDark);
            Fill(5, 7, 2, 2, Theme.CrewDesk);
            Fill(4, 10, 4, 3, Theme.Paper);
            Fill(8, 11, 1, 1, Theme.Paper);
            Fill(1, 15, 10, 2, Theme.CrewDeskTop);
        }

        /// <summary>Planta no vaso: folhas verdes sobre um vaso cor de tijolo.</summary>
        static void DrawPlant()
        {
            var leaf = Theme.Ok;
            var dark = Color.Lerp(Theme.Ok, Theme.Ink, 0.35f);
            Fill(5, 1, 2, 4, leaf);
            Fill(2, 3, 3, 3, dark);
            Fill(7, 3, 3, 3, dark);
            Fill(1, 6, 4, 3, leaf);
            Fill(7, 6, 4, 3, leaf);
            Fill(4, 5, 4, 6, leaf);
            Fill(5, 9, 2, 2, dark);
            Fill(3, 11, 6, 6, Theme.CrewHair[4]);
            Fill(2, 11, 8, 2, Color.Lerp(Theme.CrewHair[4], Theme.Ink, 0.25f));
        }

        /// <summary>Quadro Kanban num cavalete: três colunas com post-its, o que o jogo ensina.</summary>
        static void DrawBoard()
        {
            Fill(1, 1, 24, 15, Theme.CrewDesk);
            Fill(2, 2, 22, 13, Theme.Paper);
            Fill(9, 2, 1, 13, Theme.PaperDone);
            Fill(16, 2, 1, 13, Theme.PaperDone);
            Fill(2, 2, 22, 1, Theme.Steel);
            Color[] notes = { Theme.Safety, Theme.Steel, Theme.Ok, Theme.Error, Theme.Partial };
            int[,] spots = { { 3, 4 }, { 6, 4 }, { 3, 8 }, { 6, 11 }, { 11, 4 }, { 13, 8 }, { 18, 4 }, { 21, 4 }, { 18, 8 } };
            for (int i = 0; i < spots.GetLength(0); i++) Fill(spots[i, 0], spots[i, 1], 2, 2, notes[i % notes.Length]);
            // Cavalete
            Fill(5, 16, 2, 6, Theme.CrewChairDark);
            Fill(19, 16, 2, 6, Theme.CrewChairDark);
            Fill(12, 16, 2, 5, Theme.CrewChairDark);
        }
        /// <summary>Mesa comum: tampo claro e corpo de madeira, com pés.</summary>
        static void DrawDesk(int top)
        {
            Fill(0, top, w, 2, Theme.CrewDeskTop);
            Fill(1, top + 2, w - 2, h - top - 4, Theme.CrewDesk);
            Fill(2, h - 2, 2, 2, Theme.CrewChairDark);
            Fill(w - 4, h - 2, 2, 2, Theme.CrewChairDark);
        }

        /// <summary>Mesa do banco: cofre com segredo, maço de notas e calculadora.</summary>
        static void DrawBank()
        {
            DrawDesk(9);
            Fill(2, 1, 8, 8, Theme.Steel);
            Fill(3, 2, 6, 6, Color.Lerp(Theme.Steel, Theme.Ink, 0.3f));
            Fill(5, 4, 2, 2, Theme.Safety);
            Fill(12, 6, 6, 3, Theme.Ok);
            Fill(12, 5, 6, 1, Color.Lerp(Theme.Ok, Theme.Paper, 0.5f));
            Fill(14, 6, 2, 3, Theme.Paper);
            Fill(19, 4, 5, 5, Theme.CrewLaptop);
            Fill(20, 5, 3, 1, Theme.Safety);
            Fill(20, 7, 1, 1, Theme.Paper);
            Fill(22, 7, 1, 1, Theme.Paper);
            Fill(10, 12, 6, 2, Theme.Safety);
        }

        /// <summary>Mesa do RH: arquivo de gavetas, pastas empilhadas e um crachá.</summary>
        static void DrawHr()
        {
            DrawDesk(9);
            Fill(1, 1, 7, 18, Theme.Steel);
            for (int i = 0; i < 3; i++)
            {
                Fill(2, 2 + i * 6, 5, 5, Color.Lerp(Theme.Steel, Theme.Paper, 0.25f));
                Fill(4, 4 + i * 6, 1, 1, Theme.Ink);
            }
            Fill(10, 6, 7, 1, Theme.Safety);
            Fill(10, 7, 7, 1, Theme.Steel);
            Fill(11, 8, 7, 1, Theme.Error);
            Fill(19, 3, 4, 6, Theme.Paper);
            Fill(19, 3, 4, 1, Theme.Steel);
            Fill(20, 5, 2, 2, Theme.CrewHair[1]);
        }

        /// <summary>Rack do servidor: gavetas com luzes verdes e amarelas, onde o Deploy chega.</summary>
        static void DrawServer()
        {
            Fill(1, 1, 12, 24, Theme.CrewChairDark);
            for (int i = 0; i < 6; i++)
            {
                int y = 2 + i * 4;
                Fill(2, y, 10, 3, Theme.CrewLaptop);
                Fill(3, y + 1, 1, 1, i % 3 == 2 ? Theme.Safety : Theme.Ok);
                Fill(5, y + 1, 1, 1, Theme.Ok);
                Fill(7, y + 1, 4, 1, Color.Lerp(Theme.CrewLaptop, Theme.Ink, 0.4f));
            }
        }

        /// <summary>Recepção: balcão com faixa da marca, monitor e campainha.</summary>
        static void DrawReception()
        {
            Fill(3, 1, 7, 4, Theme.CrewLaptop);
            Fill(4, 2, 5, 2, Theme.Steel);
            Fill(6, 5, 1, 1, Theme.CrewLaptop);
            Fill(22, 3, 3, 2, Theme.Safety);
            Fill(21, 5, 5, 1, Theme.CrewChairDark);
            Fill(0, 6, w, 2, Theme.CrewDeskTop);
            Fill(1, 8, w - 2, h - 9, Theme.CrewDesk);
            Fill(1, 11, w - 2, 2, Theme.Safety);
            Fill(12, 14, 6, 2, Theme.Paper);
        }

        /// <summary>Caixas de papelão empilhadas: a startup ainda está na garagem.</summary>
        static void DrawBoxes()
        {
            var card = Theme.Partial;
            var dark = Color.Lerp(Theme.Partial, Theme.Ink, 0.3f);
            Fill(1, 8, 9, 7, card);
            Fill(1, 8, 9, 1, dark);
            Fill(5, 8, 1, 3, Theme.Paper);
            Fill(9, 6, 8, 9, card);
            Fill(9, 6, 8, 1, dark);
            Fill(12, 6, 2, 3, Theme.Paper);
            Fill(3, 1, 8, 7, Color.Lerp(card, Theme.Paper, 0.2f));
            Fill(3, 1, 8, 1, dark);
            Fill(6, 3, 3, 2, Theme.Steel);
        }

        /// <summary>Sofá de dois lugares com almofadas.</summary>
        static void DrawSofa()
        {
            var cloth = Theme.Steel;
            var dark = Color.Lerp(Theme.Steel, Theme.Ink, 0.35f);
            Fill(2, 1, 24, 6, dark);
            Fill(0, 4, 4, 8, cloth);
            Fill(24, 4, 4, 8, cloth);
            Fill(4, 6, 20, 5, cloth);
            Fill(4, 6, 10, 1, Color.Lerp(cloth, Theme.Paper, 0.3f));
            Fill(14, 6, 10, 1, Color.Lerp(cloth, Theme.Paper, 0.3f));
            Fill(6, 3, 4, 3, Theme.Safety);
            Fill(1, 12, 2, 2, Theme.CrewChairDark);
            Fill(25, 12, 2, 2, Theme.CrewChairDark);
        }

        /// <summary>Mesa de pingue-pongue com rede, raquetes e bolinha.</summary>
        static void DrawPingPong()
        {
            var top = Theme.Ok;
            Fill(0, 3, 30, 6, Color.Lerp(top, Theme.Ink, 0.2f));
            Fill(0, 3, 30, 1, Color.Lerp(top, Theme.Paper, 0.3f));
            Fill(14, 0, 2, 9, Theme.Paper);
            Fill(4, 1, 3, 2, Theme.Error);
            Fill(23, 1, 3, 2, Theme.Error);
            Fill(9, 1, 1, 1, Theme.Paper);
            Fill(2, 9, 2, 7, Theme.CrewChairDark);
            Fill(26, 9, 2, 7, Theme.CrewChairDark);
            Fill(14, 9, 2, 6, Theme.CrewChairDark);
        }

        /// <summary>Fliperama: gabinete com tela, controle e luz no topo.</summary>
        static void DrawArcade()
        {
            Fill(1, 0, 10, 22, Theme.CrewChairDark);
            Fill(2, 1, 8, 3, Theme.Safety);
            Fill(2, 5, 8, 7, Theme.Ink);
            Fill(3, 6, 2, 2, Theme.Ok);
            Fill(6, 8, 3, 2, Theme.Error);
            Fill(1, 12, 10, 3, Theme.CrewDeskTop);
            Fill(3, 13, 1, 1, Theme.Error);
            Fill(6, 13, 1, 1, Theme.Steel);
            Fill(8, 13, 1, 1, Theme.Safety);
            Fill(2, 16, 8, 5, Color.Lerp(Theme.CrewChairDark, Theme.Steel, 0.3f));
        }

        /// <summary>Estante com livros e pastas coloridas: a "documentação" da empresa.</summary>
        static void DrawShelf()
        {
            Fill(1, 1, 18, 20, Theme.CrewDesk);
            Fill(2, 2, 16, 18, Theme.CrewChairDark);
            Color[] books = { Theme.Steel, Theme.Safety, Theme.Error, Theme.Ok, Theme.Paper, Theme.Partial };
            for (int row = 0; row < 3; row++)
            {
                int y = 2 + row * 6;
                Fill(2, y + 5, 16, 1, Theme.CrewDeskTop);
                for (int b = 0; b < 5; b++)
                {
                    int x = 3 + b * 3;
                    int tall = (b + row) % 2 == 0 ? 4 : 3;
                    Fill(x, y + 5 - tall, 2, tall, books[(b + row * 2) % books.Length]);
                }
            }
        }

        static void Fill(int x, int y, int fw, int fh, Color c)
        {
            var c32 = (Color32)c;
            for (int yy = y; yy < y + fh; yy++)
                for (int xx = x; xx < x + fw; xx++)
                    if (xx >= 0 && xx < w && yy >= 0 && yy < h)
                        px[(h - 1 - yy) * w + xx] = c32;
        }

        static void Outline()
        {
            var ink = (Color32)Theme.Ink;
            var copy = (Color32[])px.Clone();
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    if (copy[y * w + x].a != 0) continue;
                    bool edge = (x > 0 && copy[y * w + x - 1].a != 0) || (x < w - 1 && copy[y * w + x + 1].a != 0) ||
                                (y > 0 && copy[(y - 1) * w + x].a != 0) || (y < h - 1 && copy[(y + 1) * w + x].a != 0);
                    if (edge) px[y * w + x] = ink;
                }
        }
    }
}
