// Course lab runner. A .NET 10 file-based app: no project file needed.
//
//   dotnet run tools/lab.cs -- doctor            check your setup (SDK, Ollama, models)
//   dotnet run tools/lab.cs -- check 01          run the tests for lab 01 (or a step: 01.2)
//   dotnet run tools/lab.cs -- progress          table of every step: done / not yet
//   dotnet run tools/lab.cs -- live              live checks + evals against your local Ollama (slow, free)
//   dotnet run tools/lab.cs -- solution 06.2     show where the reference solution for a step is
//   dotnet run tools/lab.cs -- reference <dir>   write a complete reference gateway (for Courses 2 and 3)
//   dotnet run tools/lab.cs -- outdated          list NuGet packages with newer versions
//   dotnet run tools/lab.cs -- verify            maintainers/CI: tests fail on starters, pass on solutions
//
// Run it from the course folder (course-1-ai-engineering/).

using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

var root = FindRoot();
var capstone = Path.Combine(root, "capstone");
var sln = Path.Combine(capstone, "AiGateway.slnx");
var cmd = args.Length > 0 ? args[0] : "help";

return cmd switch
{
    "doctor" => await Doctor(),
    "check" when args.Length > 1 => Check(args[1]),
    "progress" => Progress(),
    "live" => Live(),
    "solution" when args.Length > 1 => Solution(args[1]),
    "reference" when args.Length > 1 => Reference(Path.GetFullPath(args[1])),
    "outdated" => Run("dotnet", $"list \"{sln}\" package --outdated", capstone).Code,
    "verify" => Verify(),
    _ => Help(),
};

// ---------------------------------------------------------------- commands

int Help()
{
    Console.WriteLine(File.ReadLines(Path.Combine(root, "tools", "lab.cs")).Skip(2).TakeWhile(l => l.StartsWith("//")).Select(l => l.TrimStart('/', ' ')).Aggregate((a, b) => a + "\n" + b));
    return 0;
}

async Task<int> Doctor()
{
    var ok = true;
    void Report(bool good, string what, string fix = "")
    {
        Console.WriteLine($"{(good ? "  OK  " : " FAIL ")} {what}{(good || fix == "" ? "" : $"\n        → {fix}")}");
        ok &= good;
    }

    var sdk = Run("dotnet", "--version", root, quiet: true).Output.Trim();
    Report(Version.TryParse(sdk.Split('-')[0], out var v) && v.Major >= 10, $".NET SDK {sdk}", "Install the .NET 10 SDK: https://dotnet.microsoft.com/download/dotnet/10.0");

    var endpoint = Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT") ?? "http://localhost:11434";
    string[] models = [];
    try
    {
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        var json = await http.GetStringAsync($"{endpoint}/api/tags");
        models = JsonDocument.Parse(json).RootElement.GetProperty("models").EnumerateArray().Select(m => m.GetProperty("name").GetString()!).ToArray();
        Report(true, $"Ollama reachable at {endpoint}");
    }
    catch
    {
        Report(false, $"Ollama reachable at {endpoint}", "Install from https://ollama.com and run `ollama serve` (graded tests still work without it).");
    }
    foreach (var m in new[] { "qwen3:1.7b", "all-minilm" })
        Report(models.Any(x => x == m || x == m + ":latest"), $"model {m} pulled", $"ollama pull {m}");

    var python = Run(OperatingSystem.IsWindows() ? "python" : "python3", "--version", root, quiet: true);
    Console.WriteLine($"  {(python.Code == 0 ? "OK  " : "info")}  Python (only for optional extension E2): {(python.Code == 0 ? python.Output.Trim() : "not found")}");
    var node = Run("node", "--version", root, quiet: true);
    Console.WriteLine($"  {(node.Code == 0 ? "OK  " : "info")}  Node.js (only to build the course website): {(node.Code == 0 ? node.Output.Trim() : "not found")}");

    Console.WriteLine(ok ? "\nAll set. Next: dotnet run tools/lab.cs -- check 01" : "\nFix the FAIL lines above (graded labs only need the .NET SDK).");
    return ok ? 0 : 1;
}

int Check(string target)
{
    var isStep = target.Contains('.') || target.StartsWith("E", StringComparison.OrdinalIgnoreCase);
    var filter = (isStep ? $"Step={target}" : $"Lab={target}") + "&Category!=Live";
    Console.WriteLine($"Running tests for {(isStep ? "step" : "lab")} {target}…\n");
    var (code, failures, passed) = TestWithResults(capstone, filter);

    if (passed + failures.Count == 0)
    {
        Console.WriteLine($"No tests found for '{target}'. Labs are 01–11 and E1; steps look like 06.2.");
        return 1;
    }
    foreach (var f in failures)
        Console.WriteLine($"  ✗ {f.Name}\n      {f.Message.Split('\n')[0].Trim()}");
    Console.WriteLine($"\n{passed} passed, {failures.Count} failed.");

    var lab11Review = target is "11" or "11.2";
    if (code == 0 && lab11Review) return MutationCheck(capstone) ? 0 : 1;
    if (code == 0) Console.WriteLine("✓ Done. Add this module's flashcards to your deck and do the retrieval questions.");
    else Console.WriteLine("Tip: read the failing test — its name says what is expected. Hints are in the module's README.");
    return code == 0 ? 0 : 1;
}

int Progress()
{
    var steps = StepsFromTests(capstone);
    Console.WriteLine("Running all offline tests…\n");
    var (_, failures, _) = TestWithOutcomes(capstone, "Category!=Live", out var outcomes);
    Console.WriteLine($"{"Step",-6} {"Status",-10} Tests");
    var done = 0;
    foreach (var step in steps.Values.Distinct().OrderBy(s => s, StringComparer.Ordinal))
    {
        var classes = steps.Where(kv => kv.Value == step).Select(kv => kv.Key).ToHashSet();
        var mine = outcomes.Where(o => classes.Contains(o.Class)).ToList();
        var pass = mine.Count(o => o.Passed);
        var complete = mine.Count > 0 && pass == mine.Count;
        if (complete) done++;
        Console.WriteLine($"{step,-6} {(complete ? "✓ done" : "· todo"),-10} {pass}/{mine.Count}");
    }
    Console.WriteLine($"\n{done}/{steps.Values.Distinct().Count()} steps complete. (Step 11.2 also needs `check 11.2` for the review part.)");
    return 0;
}

int Live()
{
    Console.WriteLine("Live checks against your local models. Results vary between runs: that is the point.\n");
    var a = Run("dotnet", $"test \"{sln}\" --filter Category=Live --logger \"console;verbosity=normal\"", capstone).Code;
    Console.WriteLine("\nRunning the eval suites (several minutes on a laptop)…\n");
    var b = Run("dotnet", "run --project evals/AiGateway.Evals -- all --threshold 0.6", capstone).Code;
    return a == 0 && b == 0 ? 0 : 1;
}

int Solution(string step)
{
    var dir = Path.Combine(root, "solutions", step);
    if (!Directory.Exists(dir)) { Console.WriteLine($"No solution folder for '{step}'."); return 1; }
    Console.WriteLine("Try first: struggling for 15–20 minutes before looking is part of learning it.\nReference solution files:");
    foreach (var f in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
        Console.WriteLine("  " + Path.GetRelativePath(root, f));
    return 0;
}

int Reference(string dest)
{
    if (Directory.Exists(dest) && Directory.EnumerateFileSystemEntries(dest).Any()) { Console.WriteLine($"{dest} is not empty."); return 1; }
    CopyDir(capstone, Path.Combine(dest, "capstone"));
    File.Copy(Path.Combine(root, "AGENTS.md"), Path.Combine(dest, "AGENTS.md"));
    if (File.Exists(Path.Combine(root, "CAPSTONE.md"))) File.Copy(Path.Combine(root, "CAPSTONE.md"), Path.Combine(dest, "CAPSTONE.md"));
    ApplySolutions(dest, _ => true);
    Console.WriteLine($"Reference gateway written to {dest}. Run: dotnet test \"{Path.Combine(dest, "capstone", "AiGateway.slnx")}\"");
    return 0;
}

int Verify()
{
    var steps = StepsFromTests(capstone).Values.Distinct().OrderBy(s => s, StringComparer.Ordinal).ToList();
    var problems = new List<string>();
    var tmp = Path.Combine(Path.GetTempPath(), "course-verify-" + Guid.NewGuid().ToString("N")[..8]);

    // 1. Starters are generated from solutions (no drift).
    var sync = Run(OperatingSystem.IsWindows() ? "python" : "python3", "tools/maintainer/starters.py check", root);
    if (sync.Code != 0) problems.Add("starters out of sync with solutions (run tools/maintainer/starters.py sync)");

    // 2. On the untouched starter, every step must have at least one failing test.
    CopyDir(capstone, Path.Combine(tmp, "capstone")); File.Copy(Path.Combine(root, "AGENTS.md"), Path.Combine(tmp, "AGENTS.md"));
    Console.WriteLine("== starter: every step must fail ==");
    TestWithOutcomes(Path.Combine(tmp, "capstone"), "Category!=Live", out var starterOutcomes);
    var stepOf = StepsFromTests(capstone);
    foreach (var s in steps)
    {
        var mine = starterOutcomes.Where(o => stepOf.TryGetValue(o.Class, out var st) && st == s).ToList();
        var failed = mine.Count(o => !o.Passed);
        Console.WriteLine($"  {s,-6} starter: {failed}/{mine.Count} failing {(failed > 0 ? "✓" : "✗ BLOCKER: passes without the learner's work")}");
        if (failed == 0) problems.Add($"step {s}: tests pass on the starter");
    }

    // 3. Labs in order: with solutions up to and including lab N applied, lab N's tests must pass
    //    (catches a lab whose tests secretly depend on a later lab).
    Console.WriteLine("\n== cumulative solutions: each lab passes using only earlier labs ==");
    var labs = steps.Select(s => s.Split('.')[0]).Distinct().ToList();
    foreach (var lab in labs)
    {
        ApplySolutions(tmp, s => string.CompareOrdinal(s.Split('.')[0], lab) <= 0 || (lab.StartsWith('E') && !s.StartsWith('E')));
        var (code, failures, passed) = TestWithResults(Path.Combine(tmp, "capstone"), $"Lab={lab}&Category!=Live");
        Console.WriteLine($"  lab {lab,-3} {passed} passed, {failures.Count} failed {(code == 0 ? "✓" : "✗")}");
        foreach (var f in failures) problems.Add($"lab {lab} with solutions: {f.Name}: {f.Message.Split('\n')[0]}");
    }

    // 4. Full suite on the complete reference.
    ApplySolutions(tmp, _ => true);
    Console.WriteLine("\n== complete reference: full suite ==");
    var all = TestWithResults(Path.Combine(tmp, "capstone"), "Category!=Live");
    Console.WriteLine($"  {all.Passed} passed, {all.Failures.Count} failed");
    foreach (var f in all.Failures) problems.Add($"reference: {f.Name}");

    // 5. The review kata: the reference tests must catch every planted defect.
    Console.WriteLine("\n== review kata (11.2): reference tests catch every planted defect ==");
    if (!MutationCheck(Path.Combine(tmp, "capstone"))) problems.Add("11.2 reference tests miss a planted defect");

    try { Directory.Delete(tmp, true); } catch { }
    Console.WriteLine(problems.Count == 0 ? "\nVERIFY OK" : "\nVERIFY FAILED:\n  " + string.Join("\n  ", problems));
    return problems.Count == 0 ? 0 : 1;
}

// For step 11.2: your tests (Owner=learner) must fail on each planted defect.
bool MutationCheck(string capstoneDir)
{
    var variants = Directory.GetFiles(Path.Combine(root, "tools", "grading", "11.2", "variants"), "*.cs").OrderBy(f => f).ToList();
    var target = Path.Combine(capstoneDir, "src", "AiGateway", "Observability", "MonthlyBudgetGuard.cs");
    var original = File.ReadAllText(target);
    var caught = 0;
    Console.WriteLine("\nReview check: do YOUR tests catch the agent's defects?");
    try
    {
        for (var i = 0; i < variants.Count; i++)
        {
            File.WriteAllText(target, File.ReadAllText(variants[i]));
            File.SetLastWriteTimeUtc(target, DateTime.UtcNow);
            var (code, _, _) = TestWithResults(capstoneDir, "Step=11.2&Owner=learner");
            var hit = code != 0;
            if (hit) caught++;
            var label = Path.GetFileNameWithoutExtension(variants[i]);
            Console.WriteLine($"  defect {i + 1}: {(hit ? "✓ caught" : "✗ missed")}{(hit ? $" ({label})" : "")}");
        }
    }
    finally
    {
        File.WriteAllText(target, original);
        File.SetLastWriteTimeUtc(target, DateTime.UtcNow);
    }
    Console.WriteLine(caught == variants.Count
        ? "✓ Your tests catch every planted defect."
        : $"Your tests catch {caught}/{variants.Count} defects. Re-read the spec in MonthlyBudgetGuard.cs: one test per rule.");
    return caught == variants.Count;
}

// ---------------------------------------------------------------- helpers

void ApplySolutions(string destRoot, Func<string, bool> include)
{
    foreach (var stepDir in Directory.GetDirectories(Path.Combine(root, "solutions")).OrderBy(d => d, StringComparer.Ordinal))
    {
        if (!include(Path.GetFileName(stepDir))) continue;
        foreach (var f in Directory.GetFiles(stepDir, "*", SearchOption.AllDirectories))
        {
            var rel = Path.GetRelativePath(stepDir, f);
            var dest = Path.Combine(destRoot, rel);
            Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
            File.Copy(f, dest, overwrite: true);
            File.SetLastWriteTimeUtc(dest, DateTime.UtcNow); // so MSBuild's incremental build notices the change
        }
    }
}

(int Code, List<(string Name, string Message)> Failures, int Passed) TestWithResults(string capstoneDir, string filter) =>
    TestWithOutcomes(capstoneDir, filter, out _);

(int Code, List<(string Name, string Message)> Failures, int Passed) TestWithOutcomes(string capstoneDir, string filter, out List<(string Class, string Name, bool Passed)> outcomes)
{
    var trxDir = Path.Combine(Path.GetTempPath(), "lab-trx-" + Guid.NewGuid().ToString("N")[..8]);
    var r = Run("dotnet", $"test \"{Path.Combine(capstoneDir, "AiGateway.slnx")}\" --filter \"{filter}\" --logger \"trx;LogFileName=r.trx\" --results-directory \"{trxDir}\"", capstoneDir, quiet: true);
    outcomes = [];
    var failures = new List<(string, string)>();
    var trx = Directory.Exists(trxDir) ? Directory.GetFiles(trxDir, "*.trx", SearchOption.AllDirectories).FirstOrDefault() : null;
    if (trx is null)
    {
        Console.WriteLine(r.Output.Split('\n').Where(l => l.Contains("error", StringComparison.OrdinalIgnoreCase)).Take(15).Aggregate("", (a, b) => a + b + "\n"));
        return (r.Code == 0 ? 1 : r.Code, [("build", "The code does not compile — see the errors above.")], 0);
    }
    XNamespace ns = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010";
    var doc = XDocument.Load(trx);
    var classes = doc.Descendants(ns + "UnitTest").ToDictionary(
        u => u.Attribute("id")!.Value,
        u => u.Element(ns + "TestMethod")!.Attribute("className")!.Value);
    foreach (var res in doc.Descendants(ns + "UnitTestResult"))
    {
        var passed = res.Attribute("outcome")?.Value == "Passed";
        var name = res.Attribute("testName")!.Value;
        var cls = classes.GetValueOrDefault(res.Attribute("testId")!.Value, "");
        outcomes.Add((cls.Split('.').Last(), name, passed));
        if (!passed)
            failures.Add((name.Replace("AiGateway.Tests.", ""), res.Descendants(ns + "Message").FirstOrDefault()?.Value ?? "(no message)"));
    }
    try { Directory.Delete(trxDir, true); } catch { }
    return (r.Code, failures, outcomes.Count(o => o.Passed));
}

Dictionary<string, string> StepsFromTests(string capstoneDir)
{
    var map = new Dictionary<string, string>();
    var rx = new Regex(@"Trait\(""Step"",\s*""(?<step>[^""]+)""\)[^\n]*\n(?:\s*\[[^\n]*\n)*\s*public (?:sealed )?class (?<cls>\w+)");
    foreach (var f in Directory.GetFiles(Path.Combine(capstoneDir, "tests"), "*.cs", SearchOption.AllDirectories))
        foreach (Match m in rx.Matches(File.ReadAllText(f).Replace("\r\n", "\n")))
            map[m.Groups["cls"].Value] = m.Groups["step"].Value;
    return map;
}

(int Code, string Output) Run(string file, string arguments, string cwd, bool quiet = false)
{
    var psi = new ProcessStartInfo(file, arguments) { WorkingDirectory = cwd, RedirectStandardOutput = quiet, RedirectStandardError = quiet };
    psi.Environment["DOTNET_NOLOGO"] = "1";
    psi.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
    try
    {
        using var p = Process.Start(psi)!;
        var output = quiet ? p.StandardOutput.ReadToEndAsync() : Task.FromResult("");
        var err = quiet ? p.StandardError.ReadToEndAsync() : Task.FromResult("");
        p.WaitForExit();
        return (p.ExitCode, output.Result + err.Result);
    }
    catch (System.ComponentModel.Win32Exception)
    {
        return (127, $"{file} not found");
    }
}

static void CopyDir(string from, string to)
{
    foreach (var dir in Directory.GetDirectories(from, "*", SearchOption.AllDirectories))
    {
        var rel = Path.GetRelativePath(from, dir);
        if (rel.Split(Path.DirectorySeparatorChar).Any(p => p is "bin" or "obj" or "TestResults")) continue;
        Directory.CreateDirectory(Path.Combine(to, rel));
    }
    Directory.CreateDirectory(to);
    foreach (var file in Directory.GetFiles(from, "*", SearchOption.AllDirectories))
    {
        var rel = Path.GetRelativePath(from, file);
        if (rel.Split(Path.DirectorySeparatorChar).Any(p => p is "bin" or "obj" or "TestResults")) continue;
        File.Copy(file, Path.Combine(to, rel), overwrite: true);
    }
}

static string FindRoot()
{
    var dir = Directory.GetCurrentDirectory();
    while (dir is not null && !File.Exists(Path.Combine(dir, "tools", "lab.cs"))) dir = Path.GetDirectoryName(dir);
    return dir ?? throw new InvalidOperationException("Run this from inside the course-1-ai-engineering folder.");
}
