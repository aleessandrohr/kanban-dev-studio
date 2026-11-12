using UnityEngine;

namespace KanbanFactory.UI
{
    /// <summary>Texturas e sprites gerados em código (sem arte de terceiros).</summary>
    public static class Sprites
    {
        static Sprite white, star, starOutline;
        static Texture2D hazard, grid;

        public static Sprite White
        {
            get
            {
                if (white) return white;
                var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false) { name = "white", filterMode = FilterMode.Point };
                var px = new Color32[16];
                for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 255);
                tex.SetPixels32(px);
                tex.Apply();
                white = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(1, 1, 1, 1));
                return white;
            }
        }

        /// <summary>Listras diagonais 45° amarelo de segurança / grafite, 32x32, repetível.</summary>
        public static Texture2D HazardTexture
        {
            get
            {
                if (hazard) return hazard;
                const int n = 32;
                hazard = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "hazard", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
                var a = (Color32)Theme.Safety;
                var b = (Color32)Theme.Floor;
                var px = new Color32[n * n];
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                        px[y * n + x] = ((x + y) % n) < n / 2 ? a : b;
                hazard.SetPixels32(px);
                hazard.Apply();
                return hazard;
            }
        }

        /// <summary>Grade de planta técnica: linha fina a cada 32 px, mais forte a cada 128 px.</summary>
        public static Texture2D GridTexture
        {
            get
            {
                if (grid) return grid;
                const int n = 128;
                grid = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "grid", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
                var px = new Color32[n * n];
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        byte alpha = 0;
                        if (x == 0 || y == 0) alpha = 26;
                        else if (x % 32 == 0 || y % 32 == 0) alpha = 10;
                        px[y * n + x] = new Color32(255, 255, 255, alpha);
                    }
                grid.SetPixels32(px);
                grid.Apply();
                return grid;
            }
        }

        public static Sprite Star => star ? star : star = MakeStar(false);
        public static Sprite StarOutline => starOutline ? starOutline : starOutline = MakeStar(true);

        /// <summary>Estrela de 5 pontas rasterizada com antisserrilhado simples (amostragem 4x4).</summary>
        static Sprite MakeStar(bool outline)
        {
            const int n = 128;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = outline ? "star-outline" : "star", filterMode = FilterMode.Bilinear };
            var pts = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float ang = Mathf.PI / 2 + i * Mathf.PI / 5;
                float r = (i % 2 == 0 ? 0.48f : 0.2f) * n;
                pts[i] = new Vector2(n / 2f + Mathf.Cos(ang) * r, n / 2f + Mathf.Sin(ang) * r - n * 0.02f);
            }
            var inner = new Vector2[10];
            for (int i = 0; i < 10; i++) inner[i] = Vector2.Lerp(new Vector2(n / 2f, n / 2f - n * 0.02f), pts[i], 0.78f);

            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int hits = 0;
                    for (int sy = 0; sy < 4; sy++)
                        for (int sx = 0; sx < 4; sx++)
                        {
                            var p = new Vector2(x + (sx + 0.5f) / 4f, y + (sy + 0.5f) / 4f);
                            bool inside = Inside(pts, p);
                            if (outline && inside && Inside(inner, p)) inside = false;
                            if (inside) hits++;
                        }
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(hits * 255 / 16));
                }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        }

        static bool Inside(Vector2[] poly, Vector2 p)
        {
            bool c = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            {
                if (((poly[i].y > p.y) != (poly[j].y > p.y)) &&
                    (p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x))
                    c = !c;
            }
            return c;
        }
    }
}
