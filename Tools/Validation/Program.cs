using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace KanbanFactory.Validation
{
    /// <summary>
    /// Análise das rodadas de validação (Fase 12, docs/product/validacao/protocolo.md). Só lê arquivos que a
    /// equipe coletou; não inventa nem completa dado nenhum.
    ///   sessoes   &lt;pasta&gt;        resume os JSON das partidas e grava sessoes.csv
    ///   respostas &lt;arquivo.csv&gt;  GameES por rodada, teste de Kanban (pré × pós) e meega_itens.csv
    ///   exemplo                     roda as duas análises nos dados FICTÍCIOS de Tools/Validation/exemplo
    /// </summary>
    public static class Program
    {
        /// <summary>Gabarito da versão 1 do teste (docs/product/validacao/teste-de-kanban.md).</summary>
        public const string TestVersion = "v1";
        public static readonly string[] Gabarito = { "B", "C", "A", "D", "B", "A", "C", "B", "D", "A" };

        const int GameEsItems = 8, MeegaItems = 35;
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static int Main(string[] args)
        {
            string command = args.Length > 0 ? args[0] : "";
            if (command == "sessoes" && args.Length > 1) return Sessions(args[1], args.Length > 2 ? args[2] : args[1]);
            if (command == "respostas" && args.Length > 1) return Responses(args[1], args.Length > 2 ? args[2] : Path.GetDirectoryName(Path.GetFullPath(args[1])));
            if (command == "exemplo") return Example();

            Console.Error.WriteLine("Uso: dotnet run --project Tools/Validation -- sessoes <pasta> | respostas <arquivo.csv> | exemplo");
            return 2;
        }

        static int Example()
        {
            string dir = Path.Combine(FindRoot(), "Tools", "Validation", "exemplo");
            string output = Path.Combine(Path.GetTempPath(), "kanban-validacao-exemplo");
            Directory.CreateDirectory(output);
            Console.WriteLine("ATENÇÃO: dados FICTÍCIOS, só para testar a ferramenta. Não usar no paper.\n");
            int a = Sessions(Path.Combine(dir, "sessoes"), output);
            int b = Responses(Path.Combine(dir, "respostas-exemplo.csv"), output);
            return a != 0 ? a : b;
        }

        static string FindRoot()
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            while (d != null && !Directory.Exists(Path.Combine(d.FullName, "Tools", "Validation"))) d = d.Parent;
            return d?.FullName ?? Directory.GetCurrentDirectory();
        }

        // ---- Sessões (JSON das partidas) -------------------------------------------------------

        sealed class Session
        {
            public string File, Id, Version, Mode, Difficulty, EndReason;
            public int Seed, Score, Stars, Delivered, Total, DaysUsed, Errors, ValidMoves, Hints;
            public readonly Dictionary<string, int> Wrong = new Dictionary<string, int>();
        }

        static int Sessions(string dir, string outputDir)
        {
            if (!Directory.Exists(dir))
            {
                Console.Error.WriteLine("Pasta não encontrada: " + dir);
                return 1;
            }

            var sessions = new List<Session>();
            foreach (var file in Directory.GetFiles(dir, "*.json").OrderBy(f => f, StringComparer.Ordinal))
            {
                var s = ReadSession(file);
                if (s != null) sessions.Add(s);
            }
            Console.WriteLine("== Partidas (" + sessions.Count + " arquivo(s) em " + dir + ")");
            if (sessions.Count == 0) return 0;

            var concepts = sessions.SelectMany(s => s.Wrong.Keys).Distinct().OrderBy(c => c, StringComparer.Ordinal).ToList();
            foreach (var g in sessions.GroupBy(s => (s.Version, s.Mode, s.Difficulty)).OrderBy(g => g.Key.ToString(), StringComparer.Ordinal))
            {
                var list = g.ToList();
                Console.WriteLine();
                Console.WriteLine($"versão {g.Key.Version} · modo {g.Key.Mode} · {g.Key.Difficulty} · n = {list.Count}");
                Console.WriteLine($"  pontuação média {Mean(list.Select(s => (double)s.Score)):0.0} · estrelas {Mean(list.Select(s => (double)s.Stars)):0.00}");
                Console.WriteLine($"  entregou tudo {Pct(list.Count(s => s.EndReason == "AllDelivered"), list.Count)} · cartões entregues {Mean(list.Select(s => s.Total == 0 ? 0 : (double)s.Delivered / s.Total)) * 100:0}%");
                Console.WriteLine($"  erros por partida {Mean(list.Select(s => (double)s.Errors)):0.0} · dicas {Mean(list.Select(s => (double)s.Hints)):0.0}");
                foreach (var c in concepts)
                    Console.WriteLine($"  erros de {c}: {Mean(list.Select(s => s.Wrong.TryGetValue(c, out int n) ? n : 0)):0.00} por partida");
                foreach (var seeds in list.GroupBy(s => s.Seed).Where(x => x.Count() > 1))
                    Console.WriteLine($"  semente {seeds.Key}: {seeds.Count()} partidas (mesma partida para todos)");
            }

            string csv = Path.Combine(outputDir, "sessoes.csv");
            WriteSessionsCsv(csv, sessions, concepts);
            Console.WriteLine("\nGravado: " + csv);
            return 0;
        }

        static Session ReadSession(string file)
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(file));
                var r = doc.RootElement;
                if (!Str(r, "schema").StartsWith("kanban-factory/session", StringComparison.Ordinal)) return null;

                var s = new Session
                {
                    File = Path.GetFileName(file),
                    Id = Str(r, "session_id"),
                    Version = Str(r, "game_version", "sem versão (anterior a 2.0.0-beta.11)"),
                    Mode = Str(r, "mode", "não informado"),
                    Difficulty = Str(r, "difficulty", "?"),
                    EndReason = Str(r, "end_reason", "?"),
                    Seed = Int(r, "seed"),
                    Score = Int(r, "score"),
                    Stars = Int(r, "stars"),
                    Delivered = Int(r, "delivered"),
                    Total = Int(r, "total_cards"),
                    DaysUsed = Int(r, "days_used"),
                    Errors = Int(r, "errors"),
                    ValidMoves = Int(r, "valid_moves"),
                    Hints = Int(r, "hints_used")
                };
                if (r.TryGetProperty("concepts", out var cs))
                    foreach (var c in cs.EnumerateArray()) s.Wrong[Str(c, "concept")] = Int(c, "wrong");
                return s;
            }
            catch (Exception e) when (e is JsonException || e is IOException)
            {
                Console.Error.WriteLine("Ignorado (não é um registro válido): " + Path.GetFileName(file) + " — " + e.Message);
                return null;
            }
        }

        static void WriteSessionsCsv(string path, List<Session> sessions, List<string> concepts)
        {
            var sb = new StringBuilder();
            sb.Append("arquivo,session_id,game_version,mode,difficulty,seed,end_reason,score,stars,delivered,total_cards,days_used,errors,valid_moves,hints_used");
            foreach (var c in concepts) sb.Append(",erros_").Append(c);
            sb.Append('\n');
            foreach (var s in sessions)
            {
                sb.Append(string.Join(",", new[] { s.File, s.Id, s.Version, s.Mode, s.Difficulty }.Select(Csv)));
                sb.Append(Inv, $",{s.Seed},{s.EndReason},{s.Score},{s.Stars},{s.Delivered},{s.Total},{s.DaysUsed},{s.Errors},{s.ValidMoves},{s.Hints}");
                foreach (var c in concepts) sb.Append(',').Append(s.Wrong.TryGetValue(c, out int n) ? n : 0);
                sb.Append('\n');
            }
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
        }

        // ---- Respostas (formulário) --------------------------------------------------------------

        static int Responses(string file, string outputDir)
        {
            if (!File.Exists(file))
            {
                Console.Error.WriteLine("Arquivo não encontrado: " + file);
                return 1;
            }

            var rows = ReadCsv(file);
            Console.WriteLine("\n== Respostas (" + rows.Count + " linha(s) em " + Path.GetFileName(file) + ") · teste de Kanban " + TestVersion);
            foreach (var round in rows.GroupBy(r => Get(r, "rodada")).OrderBy(g => g.Key, StringComparer.Ordinal))
            {
                var list = round.ToList();
                Console.WriteLine($"\n-- Rodada {round.Key} · n = {list.Count}");
                PrintGameEs(list);
                PrintKnowledge(list);
            }

            string meega = Path.Combine(outputDir, "meega_itens.csv");
            WriteMeega(meega, rows);
            Console.WriteLine("\nGravado: " + meega + " (entrada para o script oficial do MEEGA+; conferir o formato com o kit)");
            return 0;
        }

        static void PrintGameEs(List<Dictionary<string, string>> rows)
        {
            Console.WriteLine("GameES (1–5)        n   média  mediana  % 4–5");
            for (int q = 1; q <= GameEsItems; q++)
            {
                var v = rows.Select(r => Likert(Get(r, "q" + q))).Where(x => x > 0).Select(x => (double)x).ToList();
                string note = q == 7 ? "  (uso de apoio: analisar à parte)" : "";
                if (v.Count == 0)
                {
                    Console.WriteLine($"  Q{q}               0      -        -      -{note}");
                    continue;
                }
                Console.WriteLine($"  Q{q}            {v.Count,5}  {Mean(v),5:0.00}  {Median(v),7:0.0}  {Pct(v.Count(x => x >= 4), v.Count),5}{note}");
            }
        }

        /// <summary>Notas do teste (0 a 10) e ganho de cada pessoa que respondeu pré e pós.</summary>
        static void PrintKnowledge(List<Dictionary<string, string>> rows)
        {
            var paired = new List<(double pre, double post)>();
            var preHits = new int[Gabarito.Length];
            var postHits = new int[Gabarito.Length];
            foreach (var r in rows)
            {
                var pre = Score(r, "pre_", preHits);
                var post = Score(r, "pos_", postHits);
                if (pre >= 0 && post >= 0) paired.Add((pre, post));
            }

            Console.WriteLine($"Teste de Kanban: {paired.Count} pessoa(s) com pré e pós completos");
            if (paired.Count == 0) return;

            var diffs = paired.Select(p => p.post - p.pre).ToList();
            var gains = paired.Where(p => p.pre < Gabarito.Length).Select(p => (p.post - p.pre) / (Gabarito.Length - p.pre)).ToList();
            Console.WriteLine($"  pré: média {Mean(paired.Select(p => p.pre)):0.00} · mediana {Median(paired.Select(p => p.pre).ToList()):0.0}");
            Console.WriteLine($"  pós: média {Mean(paired.Select(p => p.post)):0.00} · mediana {Median(paired.Select(p => p.post).ToList()):0.0}");
            Console.WriteLine($"  diferença (pós − pré): média {Mean(diffs):0.00} · mediana {Median(diffs):0.0} · subiu {diffs.Count(d => d > 0)}, igual {diffs.Count(d => d == 0)}, caiu {diffs.Count(d => d < 0)}");
            Console.WriteLine(gains.Count > 0
                ? $"  ganho normalizado médio (Hake): {Mean(gains):0.00} (n = {gains.Count}; sem quem tirou 10 no pré)"
                : "  ganho normalizado: sem definição (todos tiraram 10 no pré)");
            Console.Write("  acertos por questão (pré → pós):");
            for (int i = 0; i < Gabarito.Length; i++) Console.Write($" {i + 1}:{preHits[i]}→{postHits[i]}");
            Console.WriteLine();
            Console.WriteLine("  (Wilcoxon pareado e intervalos: rodar no R com estas notas, se o n permitir)");
        }

        /// <summary>Acertos (0 a 10) com o prefixo dado; -1 se a pessoa deixou alguma questão sem resposta.</summary>
        static double Score(Dictionary<string, string> r, string prefix, int[] hits)
        {
            int score = 0;
            var right = new bool[Gabarito.Length];
            for (int i = 0; i < Gabarito.Length; i++)
            {
                string answer = Get(r, prefix + (i + 1)).Trim().ToUpperInvariant();
                if (answer.Length == 0) return -1;
                right[i] = answer == Gabarito[i];
                if (right[i]) score++;
            }
            for (int i = 0; i < Gabarito.Length; i++)
                if (right[i]) hits[i]++;
            return score;
        }

        static void WriteMeega(string path, List<Dictionary<string, string>> rows)
        {
            var sb = new StringBuilder("participante,rodada");
            for (int i = 1; i <= MeegaItems; i++) sb.Append(",meega_").Append(i);
            sb.Append('\n');
            foreach (var r in rows)
            {
                sb.Append(Csv(Get(r, "participante"))).Append(',').Append(Csv(Get(r, "rodada")));
                for (int i = 1; i <= MeegaItems; i++)
                {
                    int v = Likert(Get(r, "meega_" + i));
                    sb.Append(',').Append(v > 0 ? v.ToString(Inv) : "");
                }
                sb.Append('\n');
            }
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
        }

        // ---- Utilidades ------------------------------------------------------------------------

        static string Str(JsonElement e, string name, string fallback = "") =>
            e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : fallback;

        static int Int(JsonElement e, string name) =>
            e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int n) ? n : 0;

        static string Get(Dictionary<string, string> row, string column) => row.TryGetValue(column, out var v) ? v : "";

        static int Likert(string text) => int.TryParse(text.Trim(), NumberStyles.Integer, Inv, out int n) && n >= 1 && n <= 5 ? n : 0;

        static double Mean(IEnumerable<double> values)
        {
            var list = values.ToList();
            return list.Count == 0 ? 0 : list.Average();
        }

        static double Mean(IEnumerable<int> values) => Mean(values.Select(v => (double)v));

        static double Median(List<double> values)
        {
            if (values.Count == 0) return 0;
            var s = values.OrderBy(v => v).ToList();
            int m = s.Count / 2;
            return s.Count % 2 == 1 ? s[m] : (s[m - 1] + s[m]) / 2;
        }

        static string Pct(int part, int total) => total == 0 ? "-" : (100.0 * part / total).ToString("0", Inv) + "%";

        static string Csv(string s) => s.IndexOfAny(new[] { ',', '"', '\n' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;

        /// <summary>CSV com cabeçalho, aspas e vírgulas dentro de aspas; linhas vazias são ignoradas.</summary>
        static List<Dictionary<string, string>> ReadCsv(string file)
        {
            var records = ParseCsv(File.ReadAllText(file, Encoding.UTF8));
            var rows = new List<Dictionary<string, string>>();
            if (records.Count == 0) return rows;

            var header = records[0].Select(h => h.Trim().TrimStart('﻿').ToLowerInvariant()).ToList();
            foreach (var rec in records.Skip(1))
            {
                if (rec.All(string.IsNullOrWhiteSpace)) continue;
                var row = new Dictionary<string, string>();
                for (int i = 0; i < header.Count; i++) row[header[i]] = i < rec.Count ? rec[i] : "";
                rows.Add(row);
            }
            return rows;
        }

        static List<List<string>> ParseCsv(string text)
        {
            var records = new List<List<string>>();
            var record = new List<string>();
            var field = new StringBuilder();
            bool quoted = false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (quoted)
                {
                    if (c == '"' && i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                    else if (c == '"') quoted = false;
                    else field.Append(c);
                    continue;
                }
                if (c == '"') quoted = true;
                else if (c == ',') { record.Add(field.ToString()); field.Clear(); }
                else if (c == '\n')
                {
                    record.Add(field.ToString());
                    field.Clear();
                    records.Add(record);
                    record = new List<string>();
                }
                else if (c != '\r') field.Append(c);
            }
            if (field.Length > 0 || record.Count > 0)
            {
                record.Add(field.ToString());
                records.Add(record);
            }
            return records;
        }
    }
}
