using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace CourseCli;

/// <summary>`course hint &lt;LAB&gt; [n]` — progressive hints from labs/&lt;lab&gt;/hints.&lt;lang&gt;.md (sections "## Hint 1", …).</summary>
public static class Hints
{
    public static int Show(string[] args, Progress progress)
    {
        if (args.Length == 0) throw new ArgumentException(T.S("Usage: course hint <LAB> [n]", "Uso: course hint <LAB> [n]"));
        var lab = args[0].ToUpperInvariant();
        var dir = Repo.LabDir(lab);
        var file = Path.Combine(dir, $"hints.{T.Lang}.md");
        if (!File.Exists(file)) file = Path.Combine(dir, "hints.en.md");
        if (!File.Exists(file)) throw new FileNotFoundException(T.S("No hints for this lab.", "No hay pistas para este lab."));
        var sections = Regex.Split(File.ReadAllText(file), @"(?m)^## ").Where(s => s.Trim().Length > 0).ToList();
        var key = "hints:" + lab;
        var seen = progress.Section("hints")[key]?.GetValue<int>() ?? 0;
        var want = args.Length > 1 && int.TryParse(args[1], out var n) ? n : seen + 1;
        want = Math.Clamp(want, 1, sections.Count);
        for (var i = 0; i < want; i++) { T.Head("## " + sections[i].Split('\n')[0]); T.Info(string.Join('\n', sections[i].Split('\n').Skip(1)).Trim()); }
        progress.Mark("hints", key, Math.Max(seen, want));
        if (want < sections.Count) T.Info(T.S($"\n(More: course hint {lab} {want + 1})", $"\n(Más: course hint {lab} {want + 1})"));
        return 0;
    }
}

/// <summary>
/// Retrieval practice with spacing (Leitner boxes) and interleaving.
/// `course quiz M04` asks M04's questions plus up to 3 due questions from earlier modules.
/// `course review` asks everything that is due, mixed across modules.
/// Questions live in content/quizzes/Mxx.json (bilingual).
/// </summary>
public static class Quiz
{
    private static readonly int[] BoxDays = [0, 1, 3, 7, 14, 30];

    private sealed record Question(string Id, string Module, string Type, string Q, string[] Options, int Answer, string Model, string Explain);

    private static List<Question> All()
    {
        var list = new List<Question>();
        foreach (var file in Directory.GetFiles(Repo.P("content", "quizzes"), "M*.json").Order())
        {
            var doc = JsonNode.Parse(File.ReadAllText(file))!;
            var module = doc["module"]!.GetValue<string>();
            foreach (var q in doc["questions"]!.AsArray())
            {
                string L(JsonNode? n) => n?[T.Lang]?.GetValue<string>() ?? n?["en"]?.GetValue<string>() ?? "";
                var opts = q!["options"]?[T.Lang]?.AsArray().Select(o => o!.GetValue<string>()).ToArray()
                           ?? q["options"]?["en"]?.AsArray().Select(o => o!.GetValue<string>()).ToArray() ?? [];
                list.Add(new Question(q["id"]!.GetValue<string>(), module, q["type"]!.GetValue<string>(), L(q["q"]), opts,
                    q["answer"] is JsonValue v && v.TryGetValue<int>(out var idx) ? idx : -1, L(q["model"]), L(q["explain"])));
            }
        }
        return list;
    }

    public static int DueCount(Progress p)
    {
        try { var cards = p.Section("cards"); return All().Count(q => IsDue(cards, q.Id) && cards[q.Id] is not null); }
        catch (DirectoryNotFoundException) { return 0; }
    }

    private static bool IsDue(JsonObject cards, string id) =>
        cards[id] is not JsonObject c || DateTimeOffset.Parse(c["due"]!.GetValue<string>()) <= DateTimeOffset.Now;

    public static int Run(string[] args, Progress progress, bool reviewOnly)
    {
        var all = All();
        var cards = progress.Section("cards");
        var rnd = new Random();
        List<Question> session;
        string? module = null;
        if (reviewOnly)
        {
            session = all.Where(q => cards[q.Id] is not null && IsDue(cards, q.Id)).OrderBy(_ => rnd.Next()).Take(15).ToList();
            if (session.Count == 0) { T.Ok(T.S("Nothing due. Come back tomorrow!", "No hay nada pendiente. ¡Vuelve mañana!")); return 0; }
        }
        else
        {
            if (args.Length == 0) throw new ArgumentException(T.S("Usage: course quiz M04", "Uso: course quiz M04"));
            module = args[0].ToUpperInvariant();
            var own = all.Where(q => q.Module == module).ToList();
            if (own.Count == 0) throw new ArgumentException($"No quiz for {module}");
            var earlier = all.Where(q => string.CompareOrdinal(q.Module, module) < 0 && cards[q.Id] is not null && IsDue(cards, q.Id))
                .OrderBy(_ => rnd.Next()).Take(3);
            session = own.Concat(earlier).OrderBy(_ => rnd.Next()).ToList(); // interleaved
        }

        T.Head(T.S($"{session.Count} questions. Answer from memory first — retrieval is what makes it stick.",
                   $"{session.Count} preguntas. Responde primero de memoria — recordar es lo que fija el aprendizaje."));
        var correct = 0;
        foreach (var q in session)
        {
            T.Info($"\n[{q.Module}] {q.Q}");
            bool right;
            if (q.Type == "mc")
            {
                // Fresh random order each time: in the data the right answer is usually the second option,
                // and a fixed order lets you learn the letter instead of the idea.
                var order = Enumerable.Range(0, q.Options.Length).OrderBy(_ => rnd.Next()).ToArray();
                var shown = Array.IndexOf(order, q.Answer);
                for (var i = 0; i < order.Length; i++) T.Info($"  {(char)('a' + i)}) {q.Options[order[i]]}");
                Console.Write("> ");
                var a = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                right = a.Length == 1 && a[0] - 'a' == shown;
                if (right) T.Ok(T.S("Correct.", "Correcto.")); else T.Bad(T.S($"Answer: {(char)('a' + shown)}) {q.Options[q.Answer]}", $"Respuesta: {(char)('a' + shown)}) {q.Options[q.Answer]}"));
            }
            else
            {
                Console.Write(T.S("Your answer (type it, then Enter): ", "Tu respuesta (escríbela y presiona Enter): "));
                Console.ReadLine();
                T.Info(T.S("Model answer: ", "Respuesta modelo: ") + q.Model);
                Console.Write(T.S("Did you get the key idea? [y/n] ", "¿Captaste la idea clave? [s/n] "));
                var a = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                right = a is "y" or "s" or "yes" or "si" or "sí";
            }
            if (q.Explain.Length > 0) T.Info("  ↳ " + q.Explain);
            if (right) correct++;
            var box = Math.Clamp(right ? ((cards[q.Id] as JsonObject)?["box"]?.GetValue<int>() ?? 0) + 1 : 1, 1, 5);
            cards[q.Id] = new JsonObject { ["box"] = box, ["due"] = DateTimeOffset.Now.AddDays(BoxDays[box]).ToString("O") };
        }
        if (module is not null) progress.Section("quizzes")[module] = $"{correct}/{session.Count}";
        progress.Save();
        T.Head(T.S($"Score: {correct}/{session.Count}. Missed questions come back tomorrow; correct ones later and later.",
                   $"Puntaje: {correct}/{session.Count}. Las falladas regresan mañana; las correctas, cada vez más tarde."));
        return 0;
    }

    /// <summary>`course flashcards` — writes Anki-importable TSV decks (front, back, tags) in both languages.</summary>
    public static int ExportAnki()
    {
        var original = T.Lang;
        Directory.CreateDirectory(Repo.P("flashcards"));
        foreach (var lang in new[] { "en", "es" })
        {
            T.Lang = lang;
            var sb = new StringBuilder("#separator:tab\n#html:false\n#tags column:3\n");
            foreach (var q in All())
            {
                var back = q.Type == "mc" ? q.Options[q.Answer] : q.Model;
                if (q.Explain.Length > 0) back += " — " + q.Explain;
                sb.Append(Clean(q.Q)).Append('\t').Append(Clean(back)).Append('\t').Append($"ai-security {q.Module}").Append('\n');
            }
            File.WriteAllText(Repo.P("flashcards", $"deck-{lang}.tsv"), sb.ToString());
        }
        T.Lang = original;
        T.Ok(T.S("Wrote flashcards/deck-en.tsv and flashcards/deck-es.tsv (Anki: File → Import).", "Se escribieron flashcards/deck-en.tsv y flashcards/deck-es.tsv (Anki: Archivo → Importar)."));
        return 0;
        static string Clean(string s) => s.Replace('\t', ' ').Replace('\n', ' ');
    }
}

/// <summary>`course diagnostic` — 16 scenario questions; recommends what to skip.</summary>
public static class Diagnostic
{
    public static int Run()
    {
        var doc = JsonNode.Parse(File.ReadAllText(Repo.P("content", "diagnostic.json")))!;
        var scores = new Dictionary<string, (int Right, int Total)>();
        T.Head(T.S("Diagnostic: 16 questions, ~10 minutes. Guessing hurts you — answer 'x' if you don't know.",
                   "Diagnóstico: 16 preguntas, ~10 minutos. Adivinar te perjudica — responde 'x' si no sabes."));
        foreach (var q in doc["questions"]!.AsArray())
        {
            var area = q!["area"]!.GetValue<string>();
            T.Info($"\n{q["q"]![T.Lang]!.GetValue<string>()}");
            var opts = q["options"]![T.Lang]!.AsArray();
            for (var i = 0; i < opts.Count; i++) T.Info($"  {(char)('a' + i)}) {opts[i]}");
            Console.Write("> ");
            var a = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            var right = a.Length == 1 && a[0] - 'a' == q["answer"]!.GetValue<int>();
            var s = scores.GetValueOrDefault(area);
            scores[area] = (s.Right + (right ? 1 : 0), s.Total + 1);
        }
        T.Head(T.S("Your recommended path", "Tu ruta recomendada"));
        foreach (var area in doc["areas"]!.AsObject())
        {
            var (r, t) = scores.GetValueOrDefault(area.Key);
            var known = t > 0 && r == t;
            var text = area.Value![known ? "known" : "unknown"]![T.Lang]!.GetValue<string>();
            (known ? (Action<string>)T.Ok : T.Info)($"{area.Value["name"]![T.Lang]}: {r}/{t} → {text}");
        }
        return 0;
    }
}
