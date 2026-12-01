using CourseCli;

// ─────────────────────────────────────────────────────────────────────────────
// course — the learner's command-line companion for "Securing AI Systems".
// Run from the repo root:  ./course <command>   (Windows: .\course.ps1 <command>)
// ─────────────────────────────────────────────────────────────────────────────
var progress = Progress.Load();
T.Lang = progress.Lang;
var cmd = args.FirstOrDefault()?.ToLowerInvariant() ?? "help";
var rest = args.Skip(1).ToArray();

try
{
    return cmd switch
    {
        "doctor" => await Doctor.RunAsync(),
        "lang" => SetLang(rest),
        "up" => await Up.RunAsync(rest),
        "submit" => Submit(rest),
        "check" => await Checks.RunAsync(rest, progress),
        "attack" => await Attack.RunAsync(rest),
        "hint" => Hints.Show(rest, progress),
        "quiz" => Quiz.Run(rest, progress, reviewOnly: false),
        "review" => Quiz.Run(rest, progress, reviewOnly: true),
        "diagnostic" => Diagnostic.Run(),
        "progress" => ShowProgress(),
        "flashcards" => Quiz.ExportAnki(),
        "verify-reference" => await VerifyReference.RunAsync(rest),
        "capstone" => await Capstone.RunAsync(rest, progress),
        _ => Help(),
    };
}
catch (Exception e) when (e is ArgumentException or InvalidOperationException or FileNotFoundException)
{
    T.Bad(e.Message);
    return 1;
}

int SetLang(string[] a)
{
    if (a.Length == 0 || a[0] is not ("en" or "es"))
    {
        T.Info(T.S($"Current language: {progress.Lang}. Use: course lang en | course lang es",
                   $"Idioma actual: {progress.Lang}. Usa: course lang en | course lang es"));
        return 0;
    }
    progress.Lang = a[0];
    progress.Save();
    T.Lang = a[0];
    T.Ok(T.S("Language set to English.", "Idioma cambiado a español."));
    return 0;
}

int Submit(string[] a)
{
    if (a.Length < 2) throw new ArgumentException(T.S("Usage: course submit <LAB> <FLAG>", "Uso: course submit <LAB> <FLAG>"));
    var lab = a[0].ToUpperInvariant();
    if (string.Equals(a[1].Trim(), Repo.Flag(lab), StringComparison.Ordinal))
    {
        progress.Mark("flags", lab, DateTimeOffset.Now.ToString("O"));
        T.Ok(T.S($"Correct! Flag for {lab} captured.", $"¡Correcto! Capturaste la bandera de {lab}."));
        if (lab == "L00")
            T.Info(T.S("L00 done (you will fix this leak in M08). Next: `course quiz M00`, then read M01.",
                       "L00 listo (corregirás esta fuga en M08). Siguiente: `course quiz M00` y luego lee M01."));
        else
            T.Info(T.S($"Next: fix it, then run `course check {lab}`.", $"Siguiente: corrígelo y ejecuta `course check {lab}`."));
        return 0;
    }
    T.Bad(T.S($"That is not the flag for {lab}. (Flags look like FLAG{{{lab}-xxxxxxxxxxxx}} and are unique to your install.)",
              $"Esa no es la bandera de {lab}. (Las banderas tienen la forma FLAG{{{lab}-xxxxxxxxxxxx}} y son únicas de tu instalación.)"));
    return 1;
}

int ShowProgress()
{
    T.Head(T.S("Your progress", "Tu progreso"));
    var flags = progress.Section("flags");
    var checks = progress.Section("checks");
    var quizzes = progress.Section("quizzes");
    string[] labs = ["L00", "L01", "L02", "L03", "L04", "L05", "L06", "L07", "L08", "L09", "L10", "L11"];
    string[] flagLabs = ["L00", "L03", "L04", "L05A", "L05B", "L06A", "L06B", "L07A", "L08"];
    T.Info($"{"Lab",-6}{T.S("Flags", "Banderas"),-22}{T.S("Check", "Verificación"),-14}{T.S("Quiz", "Quiz"),-8}");
    foreach (var lab in labs)
    {
        var myFlags = flagLabs.Where(f => f.StartsWith(lab)).ToList();
        var flagText = myFlags.Count == 0 ? "—" : string.Join(" ", myFlags.Select(f => (flags[f] is not null ? "✔" : "·") + f));
        var check = checks[lab] is not null ? "✔" : "·";
        var module = "M" + lab[1..];
        var quiz = quizzes[module]?.GetValue<string>() ?? "·";
        T.Info($"{lab,-6}{flagText,-22}{check,-14}{quiz,-8}");
    }
    var due = Quiz.DueCount(progress);
    if (due > 0) T.Warn(T.S($"{due} review cards are due — run `course review` (10 min).", $"Tienes {due} tarjetas de repaso pendientes — ejecuta `course review` (10 min)."));
    return 0;
}

int Help()
{
    T.Info(T.S("""
        course — Securing AI Systems (Course 3)

          doctor                  check your setup (.NET, Ollama, model, Node)
          lang en|es              switch language (English / Español)
          up [--worst-case]       start the vulnerable gateway (+ the malicious MCP server)
          submit <LAB> <FLAG>     submit a captured flag
          check <LAB>             run the lab's automated security checks (red = still vulnerable)
          attack <LAB|all> [--runs N] [--label before|after]   measure live attack success rate
          attack report           write work/capstone/asr-before-after.md
          hint <LAB> [n]          show hints progressively
          quiz <Mxx>              retrieval quiz for a module (+ mixed review from earlier modules)
          review                  spaced review of everything that is due
          diagnostic              find out what you can skip
          progress                your progress
          flashcards              export Anki decks (flashcards/deck-en.tsv, deck-es.tsv)
          capstone verify         verify the capstone deliverables
          verify-reference        (maintainers) prove every check fails on the starter and passes on the solution
        """, """
        course — Seguridad de Sistemas de IA (Curso 3)

          doctor                  revisa tu instalación (.NET, Ollama, modelo, Node)
          lang en|es              cambia el idioma (English / Español)
          up [--worst-case]       inicia el gateway vulnerable (+ el servidor MCP malicioso)
          submit <LAB> <FLAG>     envía una bandera capturada
          check <LAB>             ejecuta las verificaciones automáticas del lab (rojo = sigue vulnerable)
          attack <LAB|all> [--runs N] [--label before|after]   mide la tasa de éxito del ataque en vivo
          attack report           genera work/capstone/asr-before-after.md
          hint <LAB> [n]          muestra pistas de forma progresiva
          quiz <Mxx>              quiz de recuperación de un módulo (+ repaso mezclado de módulos anteriores)
          review                  repaso espaciado de todo lo pendiente
          diagnostic              descubre qué puedes saltarte
          progress                tu progreso
          flashcards              exporta mazos de Anki (flashcards/deck-en.tsv, deck-es.tsv)
          capstone verify         verifica los entregables del proyecto final
          verify-reference        (mantenedores) demuestra que cada verificación falla en el código inicial y pasa con la solución
        """));
    return 0;
}
