using KanbanFactory.Gameplay;
using System.Collections.Generic;
using UnityEngine;

namespace KanbanFactory.UI
{
    /// <summary>
    /// Ícones das linhas de melhoria (ADR-0067), em pixel art 12×12 desenhada no código, sem arte de terceiros.
    /// Cada caractere do desenho é uma cor da paleta: <c>.</c> transparente, <c>k</c> grafite, <c>w</c> papel,
    /// <c>y</c> amarelo, <c>g</c> verde, <c>r</c> vermelho, <c>b</c> aço, <c>c</c> azul-claro, <c>o</c> madeira.
    /// </summary>
    public static class ToolIcons
    {
        public const int Size = 12;

        public static readonly Dictionary<string, string[]> Patterns = new Dictionary<string, string[]>
        {
            {
                "codigo", new[]
                {
                    "............",
                    "..kk....kk..",
                    ".kggk..kggk.",
                    "..kk....kk..",
                    "...k....k...",
                    "...k...k....",
                    "...k..k.....",
                    "...kkk......",
                    "...k........",
                    "..kk........",
                    ".kggk.......",
                    "..kk........"
                }
            },
            {
                "hospedagem", new[]
                {
                    "............",
                    "....kkkk....",
                    "...kwwwwk...",
                    ".kkwwwwwwkk.",
                    "kwwwwwwwwwwk",
                    "kwwwwwwwwwwk",
                    ".kkkkkkkkkk.",
                    "............",
                    "...b..b..b..",
                    "...b..b..b..",
                    "..bbb.bbb.b.",
                    "............"
                }
            },
            {
                "entrega", new[]
                {
                    "............",
                    ".kk...kk....",
                    ".kyk..kyk...",
                    ".kyyk.kyyk..",
                    ".kyyykkyyyk.",
                    ".kyyyykyyyyk",
                    ".kyyyykyyyyk",
                    ".kyyykkyyyk.",
                    ".kyyk.kyyk..",
                    ".kyk..kyk...",
                    ".kk...kk....",
                    "............"
                }
            },
            {
                "financas", new[]
                {
                    "............",
                    ".........gg.",
                    ".........gg.",
                    "......gg.gg.",
                    "......gg.gg.",
                    "...gg.gg.gg.",
                    "...gg.gg.gg.",
                    "gg.gg.gg.gg.",
                    "gg.gg.gg.gg.",
                    "gg.gg.gg.gg.",
                    "kkkkkkkkkkkk",
                    "............"
                }
            },
            {
                "bemestar", new[]
                {
                    "....w..w....",
                    ".....w..w...",
                    "....w..w....",
                    "............",
                    ".kkkkkkkk...",
                    ".kooooookkk.",
                    ".kwwwwwwk.k.",
                    ".kwwwwwwk.k.",
                    ".kwwwwwwkkk.",
                    "..kwwwwk....",
                    "...kkkk.....",
                    "kkkkkkkkkkk."
                }
            },
            {
                "comunicacao", new[]
                {
                    "............",
                    ".kkkkkkkkkk.",
                    ".kwwwwwwwwk.",
                    ".kwkkwkkwwk.",
                    ".kwwwwwwwwk.",
                    ".kwkkkkwwwk.",
                    ".kwwwwwwwwk.",
                    ".kkkwkkkkkk.",
                    "...kwk......",
                    "...kk.......",
                    "...k........",
                    "............"
                }
            },
            {
                "crescimento", new[]
                {
                    "............",
                    "...kk...kk..",
                    "..kyyk.kbbk.",
                    "..kyyk.kbbk.",
                    "...kk...kk..",
                    "............",
                    ".kyyyyk.....",
                    "kyyyyyyk.kk.",
                    "kyyyyyyykbbk",
                    "kyyyyyyykbbk",
                    "kkkkkkkkkkkk",
                    "............"
                }
            },
            {
                "revisao", new[]
                {
                    "............",
                    "...kkkk.....",
                    "..kcccck....",
                    ".kccwccck...",
                    ".kcwcccck...",
                    ".kcccccck...",
                    ".kcccccck...",
                    "..kcccck....",
                    "...kkkkkk...",
                    ".......kkk..",
                    "........kkk.",
                    ".........kk."
                }
            },
            {
                "testes", new[]
                {
                    "............",
                    ".kkkkkkkkkk.",
                    ".kggggggggk.",
                    ".kggggggwgk.",
                    ".kgggggwwgk.",
                    ".kgwggwwggk.",
                    ".kgwwwwgggk.",
                    ".kggwwggggk.",
                    "..kggggggk..",
                    "...kggggk...",
                    "....kggk....",
                    ".....kk....."
                }
            },
            {
                "cliente", new[]
                {
                    ".....y......",
                    "....yyy.....",
                    ".yyyyyyyyy..",
                    "..yyyyyyy...",
                    "...yyyyy....",
                    "..yyy.yyy...",
                    "..yy...yy...",
                    "............",
                    "....kkk.....",
                    "...kwwwk....",
                    "..kwwwwwk...",
                    ".kkkkkkkkk.."
                }
            },
            {
                "visao", new[]
                {
                    "............",
                    ".k..........",
                    ".k......rr..",
                    ".k....rrr...",
                    ".k..rr......",
                    ".k.rbbbbbb..",
                    ".kbbbbbbbbb.",
                    ".kbbgggggbb.",
                    ".kgggggggggg",
                    ".kgggggggggg",
                    ".kkkkkkkkkkk",
                    "............"
                }
            },
            {
                "ia", new[]
                {
                    ".....kk.....",
                    ".....yy.....",
                    "..kkkkkkkk..",
                    ".kbbbbbbbbk.",
                    ".kbccbbccbk.",
                    ".kbccbbccbk.",
                    ".kbbbbbbbbk.",
                    ".kbbkkkkbbk.",
                    ".kbbbbbbbbk.",
                    "..kkkkkkkk..",
                    "...kbbbbk...",
                    "..kkkkkkkk.."
                }
            },
            {
                "estacoes", new[]
                {
                    "............",
                    ".kkkkkkkkkk.",
                    ".kcccccccck.",
                    ".kcwcccccck.",
                    ".kcccccccck.",
                    ".kcccccccck.",
                    ".kkkkkkkkkk.",
                    ".....kk.....",
                    "....kkkk....",
                    "............",
                    "oooooooooooo",
                    "o..........o"
                }
            },
            {
                "escala", new[]
                {
                    "............",
                    "....kkkk....",
                    "..kkyyyykk..",
                    "..kyykkyyk..",
                    ".kyyk..kyyk.",
                    ".kyk....kyk.",
                    ".kyk....kyk.",
                    ".kyyk..kyyk.",
                    "..kyykkyyk..",
                    "..kkyyyykk..",
                    "....kkkk....",
                    "............"
                }
            },
            {
                "profile-base", new[]
                {
                    "............",
                    "........kkk.",
                    "........kwk.",
                    ".....kkkkwk.",
                    ".....kckkwk.",
                    "..kkkkckkwk.",
                    "..kbkkckkwk.",
                    "..kbkkckkwk.",
                    "..kbkkckkwk.",
                    ".kkkkkkkkkk.",
                    "............",
                    "............"
                }
            },
            {
                "profile-trait", new[]
                {
                    "............",
                    "..kkkk......",
                    ".kcccck.....",
                    "kccwccck....",
                    "kccbccck....",
                    "kcccccck....",
                    ".kcccckkk...",
                    "..kkkkkokk..",
                    "......kkok..",
                    ".......kkok.",
                    "........kkk.",
                    ".........k..",
                }
            },
            {
                "profile-tools", new[]
                {
                    "............",
                    ".......kk.k.",
                    "......kwkkk.",
                    "......kwwkk.",
                    "......kwwk..",
                    ".....kwwk...",
                    "....kwwk....",
                    "...kwwk.....",
                    "..kwwk......",
                    ".kwwk.......",
                    ".kkk........",
                    "............",
                }
            },
            {
                "profile-energy", new[]
                {
                    "............",
                    "............",
                    "............",
                    ".kkkkkkkkk..",
                    ".kwwwwwwwk..",
                    ".kr.....wk..",
                    ".kr.....wkk.",
                    ".kwwwwwwwk..",
                    ".kkkkkkkkk..",
                    "............",
                    "............",
                    "............",
                }
            },
            {
                "profile-away", new[]
                {
                    "............",
                    "...k....k...",
                    "..kwkkkkwk..",
                    ".krrrrrrrrk.",
                    ".kwwwwwwwwk.",
                    ".kwbwbbwbwk.",
                    ".kwwwwwwwwk.",
                    ".kwbwbwrwrk.",
                    ".kwwwwwwrwk.",
                    ".kwwwwrwrwk.",
                    ".kkkkkkkkkk.",
                    "............",
                }
            },
            {
                "profile-overtime", new[]
                {
                    "............",
                    "......kk....",
                    ".....kyk....",
                    "....kyk.....",
                    "...kyk......",
                    "..kyykkkk...",
                    "..kkkyyk....",
                    "....kyk.....",
                    "...kyk......",
                    "..kyk.......",
                    "..kk........",
                    "............",
                }
            },
        };

        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        /// <summary>Ícone pelo id da linha; id sem desenho usa o da IA. Sprite destruído (Play mode sem recarregar) é refeito.</summary>
        public static Sprite Get(string id)
        {
            if (!Patterns.ContainsKey(id)) id = "ia";
            if (cache.TryGetValue(id, out var s) && s != null) return s;

            var rows = Patterns[id];
            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                    px[(Size - 1 - y) * Size + x] = ColorOf(rows[y][x]);
            tex.SetPixels32(px);
            tex.Apply();
            s = Sprite.Create(tex, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), Size);
            s.name = ("ToolIcon" + " ") + id;
            cache[id] = s;
            return s;
        }

        static Color32 ColorOf(char c)
        {
            switch (c)
            {
                case 'k': return new Color32(0x22, 0x26, 0x2B, 0xFF);
                case 'w': return new Color32(0xF4, 0xF1, 0xE8, 0xFF);
                case 'y': return new Color32(0xF2, 0xB7, 0x05, 0xFF);
                case 'g': return new Color32(0x4C, 0xAF, 0x50, 0xFF);
                case 'r': return new Color32(0xE0, 0x53, 0x3D, 0xFF);
                case 'b': return new Color32(0x5B, 0x7C, 0x99, 0xFF);
                case 'c': return new Color32(0x8F, 0xD3, 0xFF, 0xFF);
                case 'o': return new Color32(0xC9, 0x8B, 0x4B, 0xFF);
                default: return new Color32(0, 0, 0, 0);
            }
        }
    }
}
