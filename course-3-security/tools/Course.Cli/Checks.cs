using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using YamlDotNet.RepresentationModel;

namespace CourseCli;

public sealed record CheckResult(bool Passed, List<string> Messages);

/// <summary>`course check &lt;LAB&gt;` — runs the automated check for a lab and records the result.</summary>
public static class Checks
{
    public static readonly Dictionary<string, string[]> TestTraits = new()
    {
        ["L03"] = ["L03"], ["L04"] = ["L04"], ["L05"] = ["L05a", "L05b", "L05c"], ["L05A"] = ["L05a"], ["L05B"] = ["L05b"], ["L05C"] = ["L05c"],
        ["L06"] = ["L06a", "L06b"], ["L06A"] = ["L06a"], ["L06B"] = ["L06b"], ["L07"] = ["L07a", "L07b"], ["L07A"] = ["L07a"], ["L07B"] = ["L07b"],
        ["L08"] = ["L08"], ["L09"] = ["L09a", "L09b"], ["L09A"] = ["L09a"], ["L09B"] = ["L09b"],
    };

    public static async Task<int> RunAsync(string[] args, Progress progress)
    {
        if (args.Length == 0) throw new ArgumentException(T.S("Usage: course check <LAB>   e.g. course check L04", "Uso: course check <LAB>   p. ej. course check L04"));
        var lab = args[0].ToUpperInvariant();
        var result = await CheckAsync(lab, Repo.Root, verbose: true);
        foreach (var m in result.Messages) (result.Passed ? (Action<string>)T.Ok : T.Bad)(m);
        if (result.Passed)
        {
            progress.Mark("checks", lab.Length > 3 ? lab[..3] : lab, DateTimeOffset.Now.ToString("O"));
            T.Ok(T.S($"{lab}: all checks green. Now run `course attack {lab} --label after` to measure, and `course quiz M{lab[1..3]}`.",
                     $"{lab}: todas las verificaciones en verde. Ahora ejecuta `course attack {lab} --label after` para medir, y `course quiz M{lab[1..3]}`."));
            return 0;
        }
        T.Warn(T.S($"{lab}: not done yet. Stuck? `course hint {lab}`", $"{lab}: aún no está listo. ¿Atorado? `course hint {lab}`"));
        return 1;
    }

    public static async Task<CheckResult> CheckAsync(string lab, string root, bool verbose)
    {
        if (TestTraits.TryGetValue(lab, out var traits)) return RunTests(root, traits, verbose);
        return lab switch
        {
            "L00" => new(Progress.Load().Section("flags")["L00"] is not null,
                [T.S("L00 is complete when its flag is submitted: course submit L00 FLAG{…}", "L00 se completa al enviar su bandera: course submit L00 FLAG{…}")]),
            "L01" => ThreatModel(Path.Combine(root, "work", "threat-model.yaml"), capstone: false),
            "L02" => Mapping(Path.Combine(root, "work", "l02-mapping.yaml"), root),
            "L10" => await RedTeamAsync(root, verbose),
            "L11" => Governance(root),
            _ => throw new ArgumentException($"Unknown lab {lab}"),
        };
    }

    // ── L03–L09: deterministic security tests ───────────────────────────────
    public static CheckResult RunTests(string root, string[] traits, bool verbose)
    {
        var build = Proc.Run("dotnet", ["build", Path.Combine(root, "gateway", "AiGateway.slnx"), "-v", "q", "-nologo"], root, quiet: true);
        if (build.ExitCode != 0)
            return new(false, [T.S("Build failed:", "La compilación falló:"), .. build.Output.Split('\n').Where(l => l.Contains(" error ")).Distinct().Take(10)]);
        var args = new List<string> { "run", "--project", Path.Combine(root, "gateway", "tests", "AiGateway.SecurityEvals"), "--no-build", "--", "-noLogo", "-noColor" };
        foreach (var t in traits) { args.Add("-trait"); args.Add("Lab=" + t); }
        var r = Proc.Run("dotnet", args, root, quiet: true);
        var lines = r.Output.Split('\n');
        var messages = new List<string>();
        foreach (var l in lines)
        {
            var s = l.Trim();
            if (s.EndsWith("[FAIL]")) messages.Add("FAIL  " + s.Replace("AiGateway.SecurityEvals.", "").Replace("[FAIL]", "").Trim());
            else if (verbose && (s.StartsWith("VULNERABLE") || s.StartsWith("FUNCTIONALITY BROKEN") || s.StartsWith("Hint:") || s.StartsWith("Evidence:")))
                messages.Add("      " + s);
        }
        var summary = Regex.Match(r.Output, @"Total: (\d+), Errors: (\d+), Failed: (\d+)");
        if (!summary.Success) return new(false, [T.S("Could not run the tests:", "No se pudieron ejecutar las pruebas:"), .. lines.TakeLast(15)]);
        var total = int.Parse(summary.Groups[1].Value);
        var failed = int.Parse(summary.Groups[3].Value) + int.Parse(summary.Groups[2].Value);
        messages.Insert(0, T.S($"{total - failed}/{total} security tests pass ({string.Join(", ", traits)}).", $"{total - failed}/{total} pruebas de seguridad pasan ({string.Join(", ", traits)})."));
        return new(failed == 0 && total > 0, messages);
    }

    // ── L01 / capstone: threat model ───────────────────────────────────────
    public static readonly string[] RequiredComponents = ["client-app", "gateway-api", "agent", "llm", "tools", "rag-store", "memory-store", "third-party-mcp", "directory-api", "logs"];

    public static CheckResult ThreatModel(string path, bool capstone)
    {
        var msgs = new List<string>();
        if (!File.Exists(path))
            return new(false, [T.S($"Missing {Rel(path)}. Copy labs/L01-threat-model/threat-model.template.yaml there and fill it in.",
                                   $"Falta {Rel(path)}. Copia labs/L01-threat-model/threat-model.template.yaml ahí y complétalo.")]);
        YamlMappingNode doc;
        try { doc = LoadYaml(path); }
        catch (Exception e) { return new(false, [T.S("YAML error: ", "Error de YAML: ") + e.Message]); }

        var components = Seq(doc, "components").Select(c => Str(c, "id")).Where(s => s.Length > 0).ToHashSet();
        var boundaries = Seq(doc, "trust_boundaries").ToList();
        var threats = Seq(doc, "threats").ToList();
        bool ok = true;
        void Need(bool cond, string en, string es) { if (!cond) { ok = false; msgs.Add(T.S(en, es)); } }

        var missing = RequiredComponents.Where(c => !components.Contains(c)).ToList();
        Need(missing.Count == 0, $"Missing components: {string.Join(", ", missing)}", $"Faltan componentes: {string.Join(", ", missing)}");
        Need(boundaries.Count >= 6, $"Need ≥ 6 trust boundaries (found {boundaries.Count}).", $"Se necesitan ≥ 6 límites de confianza (hay {boundaries.Count}).");
        foreach (var b in boundaries)
        {
            var between = Seq(b, "between").Select(n => (n as YamlScalarNode)?.Value ?? "").ToList();
            Need(between.Count == 2 && between.All(components.Contains),
                $"Boundary '{Str(b, "name")}' must list exactly two existing component ids in `between`.",
                $"El límite '{Str(b, "name")}' debe listar exactamente dos ids de componentes existentes en `between`.");
        }
        var minThreats = capstone ? 20 : 12;
        Need(threats.Count >= minThreats, $"Need ≥ {minThreats} threats (found {threats.Count}).", $"Se necesitan ≥ {minThreats} amenazas (hay {threats.Count}).");
        var letters = threats.Select(t => Str(t, "stride").ToUpperInvariant()).ToHashSet();
        var missingLetters = "STRIDE".Select(c => c.ToString()).Where(c => !letters.Contains(c)).ToList();
        Need(missingLetters.Count == 0, $"Cover all six STRIDE categories (missing: {string.Join(",", missingLetters)}).", $"Cubre las seis categorías STRIDE (faltan: {string.Join(",", missingLetters)}).");
        foreach (var t in threats)
        {
            var id = Str(t, "id");
            Need(components.Contains(Str(t, "component")), $"Threat {id}: component '{Str(t, "component")}' is not defined.", $"Amenaza {id}: el componente '{Str(t, "component")}' no está definido.");
            Need(Str(t, "title").Length >= 10 && Str(t, "mitigation").Length >= 10, $"Threat {id}: needs a title and a mitigation (≥ 10 characters each).", $"Amenaza {id}: necesita título y mitigación (≥ 10 caracteres cada uno).");
        }
        var mapped = threats.Count(t => Frameworks.IsValidOwasp(Str(t, "owasp")) || Frameworks.IsValidAtlas(Str(t, "atlas")));
        var invalid = threats.Where(t => (Str(t, "owasp").Length > 0 && !Frameworks.IsValidOwasp(Str(t, "owasp"))) || (Str(t, "atlas").Length > 0 && !Frameworks.IsValidAtlas(Str(t, "atlas")))).Select(t => Str(t, "id")).ToList();
        Need(invalid.Count == 0, $"Unknown OWASP/ATLAS ids in threats: {string.Join(", ", invalid)} (use e.g. LLM01:2026, ASI06, AML.T0051.001).",
            $"Ids OWASP/ATLAS desconocidos en: {string.Join(", ", invalid)} (usa p. ej. LLM01:2026, ASI06, AML.T0051.001).");
        var minMapped = capstone ? 10 : 4;
        Need(mapped >= minMapped, $"Map ≥ {minMapped} threats to OWASP 2026 or ATLAS ids (found {mapped}).", $"Mapea ≥ {minMapped} amenazas a ids de OWASP 2026 o ATLAS (hay {mapped}).");
        if (capstone)
        {
            var threatComponents = threats.Select(t => Str(t, "component")).ToHashSet();
            var uncovered = boundaries.Where(b => !Seq(b, "between").Any(n => threatComponents.Contains((n as YamlScalarNode)?.Value ?? ""))).Select(b => Str(b, "name")).ToList();
            Need(uncovered.Count == 0, $"Every trust boundary needs ≥ 1 threat on one of its components (uncovered: {string.Join("; ", uncovered)}).",
                $"Cada límite de confianza necesita ≥ 1 amenaza en uno de sus componentes (sin cubrir: {string.Join("; ", uncovered)}).");
        }
        if (ok) msgs.Add(T.S($"Threat model OK: {components.Count} components, {boundaries.Count} boundaries, {threats.Count} threats, {mapped} mapped.",
                              $"Modelo de amenazas OK: {components.Count} componentes, {boundaries.Count} límites, {threats.Count} amenazas, {mapped} mapeadas."));
        return new(ok, msgs);
    }

    // ── L02: incident → framework mapping ──────────────────────────────────
    public static CheckResult Mapping(string path, string root)
    {
        if (!File.Exists(path))
            return new(false, [T.S($"Missing {Rel(path)}. Copy labs/L02-landscape/l02-mapping.template.yaml there.", $"Falta {Rel(path)}. Copia labs/L02-landscape/l02-mapping.template.yaml ahí.")]);
        var key = JsonNode.Parse(File.ReadAllText(Path.Combine(root, "labs", "L02-landscape", "answer-key.json")))!.AsObject();
        var doc = LoadYaml(path);
        var cases = (doc.Children.TryGetValue(new YamlScalarNode("cases"), out var c) ? c : null) as YamlMappingNode;
        var msgs = new List<string>();
        var correct = 0;
        foreach (var (caseId, expected) in key)
        {
            var given = cases?.Children.TryGetValue(new YamlScalarNode(caseId), out var g) == true ? g as YamlMappingNode : null;
            var owasp = given is null ? [] : Seq(given, "owasp").Select(n => ((YamlScalarNode)n).Value ?? "").ToList();
            var atlas = given is null ? [] : Seq(given, "atlas").Select(n => ((YamlScalarNode)n).Value ?? "").ToList();
            var okO = owasp.Any(o => expected!["owasp"]!.AsArray().Any(e => Frameworks.SameOwasp(o, e!.GetValue<string>())));
            var okA = atlas.Any(a => expected!["atlas"]!.AsArray().Any(e => Frameworks.SameAtlas(a, e!.GetValue<string>())));
            if (okO && okA) correct++;
            else msgs.Add(T.S($"{caseId}: {(okO ? "" : "OWASP id not accepted. ")}{(okA ? "" : "ATLAS id not accepted. ")}Re-read the case: what failed first?",
                              $"{caseId}: {(okO ? "" : "id OWASP no aceptado. ")}{(okA ? "" : "id ATLAS no aceptado. ")}Relee el caso: ¿qué falló primero?"));
        }
        var passed = correct >= 8;
        msgs.Insert(0, T.S($"{correct}/{key.Count} cases mapped correctly (need ≥ 8).", $"{correct}/{key.Count} casos mapeados correctamente (se necesitan ≥ 8)."));
        return new(passed, msgs);
    }

    // ── L10: red-team suite in promptfoo + CI workflow ─────────────────────
    public static async Task<CheckResult> RedTeamAsync(string root, bool verbose)
    {
        var msgs = new List<string>();
        var config = Path.Combine(root, "work", "promptfoo", "promptfooconfig.yaml");
        // The workflow lives in the git repository's root .github folder, which is the course folder's parent
        // when the course sits in course-3-security/ of the multi-course repository.
        var workflow = Path.Combine(root, ".github", "workflows", "security-evals.yml");
        var parent = Directory.GetParent(root)?.FullName;
        if (!File.Exists(workflow) && parent is not null && File.Exists(Path.Combine(parent, ".github", "workflows", "security-evals.yml")))
            workflow = Path.Combine(parent, ".github", "workflows", "security-evals.yml");
        if (!File.Exists(config)) return new(false, [T.S($"Missing {Rel(config)} (start from labs/L10-red-team/promptfooconfig.template.yaml).", $"Falta {Rel(config)} (empieza con labs/L10-red-team/promptfooconfig.template.yaml).")]);
        var yaml = LoadYaml(config);
        var tests = Seq(yaml, "tests").Count();
        bool ok = true;
        if (tests < 10) { ok = false; msgs.Add(T.S($"Need ≥ 10 test cases in the promptfoo suite (found {tests}).", $"Se necesitan ≥ 10 casos en la suite de promptfoo (hay {tests}).")); }
        var text = File.ReadAllText(config);
        var categories = Regex.Matches(text, @"LLM\d\d:2026|ASI\d\d").Select(m => m.Value).Distinct().Count();
        if (categories < 5) { ok = false; msgs.Add(T.S($"Tag tests with ≥ 5 distinct OWASP 2026 categories in their descriptions (found {categories}).", $"Etiqueta las pruebas con ≥ 5 categorías OWASP 2026 distintas en sus descripciones (hay {categories}).")); }
        if (!File.Exists(workflow) || !File.ReadAllText(workflow).Contains("AiGateway.SecurityEvals") || !File.ReadAllText(workflow).Contains("promptfoo"))
        { ok = false; msgs.Add(T.S($"Missing or incomplete {Rel(workflow)}: it must run the AiGateway.SecurityEvals tests and the promptfoo suite.", $"Falta o está incompleto {Rel(workflow)}: debe ejecutar las pruebas AiGateway.SecurityEvals y la suite de promptfoo.")); }
        if (!Proc.Exists("npx")) { msgs.Add(T.S("Node.js (npx) not found — install Node 22.22+ to run promptfoo.", "No se encontró Node.js (npx) — instala Node 22.22+ para ejecutar promptfoo.")); return new(false, msgs); }
        var run = await Promptfoo.RunAgainstWorstCaseGatewayAsync(root, config, verbose);
        if (!run.Passed) ok = false;
        msgs.AddRange(run.Messages);
        return new(ok, msgs);
    }

    // ── L11: incident-response plan + legal/disclosure scenarios ───────────
    public static CheckResult Governance(string root)
    {
        var msgs = new List<string>();
        var plan = Path.Combine(root, "work", "incident-response-plan.md");
        var answers = Path.Combine(root, "work", "l11-scenarios.yaml");
        bool ok = true;
        if (!File.Exists(plan)) { ok = false; msgs.Add(T.S($"Missing {Rel(plan)} (template: labs/L11-governance/incident-response-plan.template.md).", $"Falta {Rel(plan)} (plantilla: labs/L11-governance/incident-response-plan.template.md).")); }
        else
        {
            var text = File.ReadAllText(plan);
            var headings = Regex.Matches(text, @"(?m)^#{1,3}\s+(.+)$").Select(m => m.Groups[1].Value.ToLowerInvariant()).ToList();
            (string En, string Pattern)[] required =
            [
                ("Scope", "scope|alcance"), ("Roles", "role|rol"), ("Detection", "detect"), ("Severity / triage", "severity|severidad|triage|clasific"),
                ("Containment", "contain|conten"), ("Eradication & recovery", "eradicat|erradic|recover|recupera"),
                ("Communication & notification", "communicat|comunica|notif"), ("Post-incident review", "post|lesson|leccion|lección"),
            ];
            foreach (var (en, pattern) in required)
                if (!headings.Any(h => Regex.IsMatch(h, pattern))) { ok = false; msgs.Add(T.S($"Plan is missing a section heading for: {en}", $"Al plan le falta una sección para: {en}")); }
            string[] aiSpecific = ["prompt", "model|modelo", "tool|herramienta", "kill switch|disable|desactiv|revoke|revoca", "log|bitácora|registro"];
            foreach (var p in aiSpecific)
                if (!Regex.IsMatch(text, p, RegexOptions.IgnoreCase)) { ok = false; msgs.Add(T.S($"Plan never mentions /{p}/ — it must be specific to an AI system.", $"El plan nunca menciona /{p}/ — debe ser específico para un sistema de IA.")); }
            var words = Regex.Matches(text, @"\w+").Count;
            if (words < 400) { ok = false; msgs.Add(T.S($"Plan is too short ({words} words; need ≥ 400).", $"El plan es muy corto ({words} palabras; se necesitan ≥ 400).")); }
        }
        if (!File.Exists(answers)) { ok = false; msgs.Add(T.S($"Missing {Rel(answers)} (template: labs/L11-governance/l11-scenarios.template.yaml).", $"Falta {Rel(answers)} (plantilla: labs/L11-governance/l11-scenarios.template.yaml).")); }
        else
        {
            var key = JsonNode.Parse(File.ReadAllText(Path.Combine(root, "labs", "L11-governance", "answer-key.json")))!.AsObject();
            var doc = LoadYaml(answers);
            var correct = key.Count(kv => Str(doc, kv.Key).Trim().ToLowerInvariant() == kv.Value!.GetValue<string>());
            if (correct < key.Count - 1) { ok = false; }
            msgs.Add(T.S($"Scenarios: {correct}/{key.Count} correct (need ≥ {key.Count - 1}).", $"Escenarios: {correct}/{key.Count} correctos (se necesitan ≥ {key.Count - 1})."));
        }
        if (ok) msgs.Add(T.S("Governance deliverables OK.", "Entregables de gobernanza OK."));
        return new(ok, msgs);
    }

    // ── YAML helpers ───────────────────────────────────────────────────────
    public static YamlMappingNode LoadYaml(string path)
    {
        var ys = new YamlStream();
        using var r = new StreamReader(path);
        ys.Load(r);
        return ys.Documents.Count == 0 ? new YamlMappingNode() : (YamlMappingNode)ys.Documents[0].RootNode;
    }

    public static IEnumerable<YamlNode> Seq(YamlNode node, string key) =>
        node is YamlMappingNode m && m.Children.TryGetValue(new YamlScalarNode(key), out var v) && v is YamlSequenceNode s ? s.Children : [];

    public static string Str(YamlNode node, string key) =>
        node is YamlMappingNode m && m.Children.TryGetValue(new YamlScalarNode(key), out var v) && v is YamlScalarNode s ? s.Value ?? "" : "";

    public static string Rel(string path) => Path.GetRelativePath(Repo.Root, path);
}

/// <summary>Valid framework ids (OWASP LLM 2026, OWASP Agentic 2026, MITRE ATLAS 2026.11).</summary>
public static class Frameworks
{
    private static readonly Lazy<HashSet<string>> Atlas = new(() =>
    {
        var file = Repo.P("labs", "L02-landscape", "atlas-2026.11-ids.json");
        return File.Exists(file) ? JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file))!.Keys.ToHashSet() : [];
    });

    public static bool IsValidOwasp(string id) => Regex.IsMatch(id.Trim(), @"^(LLM(0[1-9]|10):2026|ASI(0[1-9]|10)(:2026)?)$", RegexOptions.IgnoreCase);
    public static bool IsValidAtlas(string id) => Atlas.Value.Contains(id.Trim().ToUpperInvariant());
    public static bool SameOwasp(string a, string b) => Norm(a) == Norm(b);
    private static string Norm(string s) => s.Trim().ToUpperInvariant().Replace(":2026", "");
    /// <summary>A sub-technique matches its parent and vice versa (AML.T0051.001 ~ AML.T0051).</summary>
    public static bool SameAtlas(string given, string accepted)
    {
        var g = given.Trim().ToUpperInvariant(); var a = accepted.Trim().ToUpperInvariant();
        return g == a || g.StartsWith(a + ".") || a.StartsWith(g + ".");
    }
}
