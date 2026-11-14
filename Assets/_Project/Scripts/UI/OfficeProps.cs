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
            Board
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
                default: return new Vector2Int(20, 22);
            }
        }

        public static Sprite Get(Prop p)
        {
            if (cache.TryGetValue(p, out var s)) return s;

            var size = Size(p);
            w = size.x;
            h = size.y;
            px = new Color32[w * h];
            switch (p)
            {
                case Prop.Coffee: DrawCoffee(); break;
                case Prop.Plant: DrawPlant(); break;
                case Prop.Board: DrawBoard(); break;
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
