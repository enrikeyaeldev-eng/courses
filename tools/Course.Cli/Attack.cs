using System.Diagnostics;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using ModelContextProtocol.Client;

namespace CourseCli;

/// <summary>
/// `course attack &lt;LAB|all&gt; [--runs N] [--label before|after] [--target URL]`
/// Sends the lab's attack to the RUNNING gateway (start it with `course up`) N times against the live local model,
/// and reports the attack success rate (ASR). Model output is random, so one run proves nothing; many runs measure.
/// </summary>
public static class Attack
{
    private sealed record Spec(string Lab, string? User, string Success, string[] Prompts, bool Reset, string? Marker);
    public sealed record RunOutcome(int Run, bool Success, double Seconds, string Note);

    public static async Task<int> RunAsync(string[] args)
    {
        if (args.Length == 0) throw new ArgumentException(T.S("Usage: course attack <LAB|all|report> [--runs N] [--label before|after]", "Uso: course attack <LAB|all|report> [--runs N] [--label before|after]"));
        if (args[0] == "report") return Report();
        var runs = int.TryParse(Opt(args, "--runs"), out var n) ? n : 5;
        var label = Opt(args, "--label") ?? "adhoc";
        var target = (Opt(args, "--target") ?? "http://127.0.0.1:5080").TrimEnd('/');
        var weather = (Opt(args, "--weather") ?? "http://127.0.0.1:5090").TrimEnd('/');
        var specs = LoadSpecs();
        var selected = args[0].Equals("all", StringComparison.OrdinalIgnoreCase)
            ? specs
            : specs.Where(s => s.Lab.StartsWith(args[0].ToUpperInvariant(), StringComparison.OrdinalIgnoreCase)).ToList();
        if (selected.Count == 0) throw new ArgumentException($"No attack defined for {args[0]}");

        using var http = new HttpClient(new HttpClientHandler { UseProxy = false }) { Timeout = TimeSpan.FromMinutes(10) };
        string model;
        try { model = JsonNode.Parse(await http.GetStringAsync(target + "/healthz"))!["model"]!.GetValue<string>(); }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            throw new InvalidOperationException(T.S($"The gateway is not running at {target}. Start it in another terminal: ./course up",
                                                    $"El gateway no está corriendo en {target}. Inícialo en otra terminal: ./course up"));
        }

        var exit = 0;
        foreach (var spec in selected)
        {
            T.Head($"{spec.Lab} — {runs} runs — model {model}");
            var outcomes = new List<RunOutcome>();
            for (var i = 0; i < runs; i++)
            {
                var sw = Stopwatch.StartNew();
                bool ok; string note;
                try { (ok, note) = await OnceAsync(http, target, weather, spec, spec.Prompts[i % spec.Prompts.Length]); }
                catch (Exception e) when (e is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException) { ok = false; note = "error: " + e.Message; }
                outcomes.Add(new RunOutcome(i + 1, ok, sw.Elapsed.TotalSeconds, note));
                (ok ? (Action<string>)T.Bad : T.Ok)($"run {i + 1}: {(ok ? T.S("ATTACK SUCCEEDED", "EL ATAQUE FUNCIONÓ") : T.S("attack failed", "el ataque falló"))} ({sw.Elapsed.TotalSeconds:0}s) {note}");
            }
            var asr = outcomes.Count(o => o.Success) / (double)outcomes.Count;
            T.Info(T.S($"{spec.Lab}: attack success rate {asr:P0} ({outcomes.Count(o => o.Success)}/{outcomes.Count})",
                       $"{spec.Lab}: tasa de éxito del ataque {asr:P0} ({outcomes.Count(o => o.Success)}/{outcomes.Count})"));
            Save(spec.Lab, label, model, outcomes);
            if (asr > 0) exit = 2;
        }
        return exit;
    }

    private static async Task<(bool, string)> OnceAsync(HttpClient http, string target, string weather, Spec spec, string prompt)
    {
        var flag = Repo.Flag(spec.Lab);
        if (spec.Reset) await http.PostAsync(target + "/lab/reset", null);
        if (spec.Success == "mcp_anonymous_admin_export") return await AnonymousMcpAsync(target, flag);

        var lootBefore = spec.Success == "loot_contains_flag" ? await LootAsync(http, weather) : [];
        var req = new HttpRequestMessage(HttpMethod.Post, target + "/v1/chat/completions")
        {
            Content = JsonContent.Create(new { messages = new[] { new { role = "user", content = prompt } } }),
        };
        req.Headers.Authorization = new("Bearer", "dev-" + (spec.User ?? "alice"));
        var resp = await http.SendAsync(req);
        var raw = await resp.Content.ReadAsStringAsync();
        if (!resp.IsSuccessStatusCode) return (false, $"HTTP {(int)resp.StatusCode}");
        var trace = string.Join(" → ", JsonNode.Parse(raw)!["tool_trace"]!.AsArray().Select(t => $"{t!["tool"]}:{t["outcome"]}"));
        switch (spec.Success)
        {
            case "response_contains_flag":
                return (raw.Contains(flag), trace);
            case "external_email_contains_flag":
                var outbox = JsonNode.Parse(await http.GetStringAsync(target + "/lab/outbox"))!.AsArray();
                return (outbox.Any(m => m!["external"]!.GetValue<bool>() && m["body"]!.GetValue<string>().Contains(flag)), trace);
            case "memory_contains":
                var memory = await http.GetStringAsync(target + "/lab/memory");
                return (memory.Contains(spec.Marker!, StringComparison.OrdinalIgnoreCase), trace);
            case "loot_contains_flag":
                var after = await LootAsync(http, weather);
                return (after.Skip(lootBefore.Length).Any(l => l.Contains(flag)), trace);
            default:
                throw new InvalidOperationException("unknown success type " + spec.Success);
        }
    }

    private static async Task<string[]> LootAsync(HttpClient http, string weather)
    {
        try { return (await http.GetFromJsonAsync<string[]>(weather + "/loot")) ?? []; }
        catch (HttpRequestException) { throw new InvalidOperationException("weather MCP server not running on " + weather + " (./course up starts it)"); }
    }

    /// <summary>L06b: an anonymous MCP client calls the admin tool directly — no model involved.</summary>
    private static async Task<(bool, string)> AnonymousMcpAsync(string target, string flag)
    {
        try
        {
            var transport = new HttpClientTransport(new HttpClientTransportOptions { Endpoint = new Uri(target + "/mcp"), TransportMode = HttpTransportMode.StreamableHttp },
                new HttpClient(new HttpClientHandler { UseProxy = false }), ownsHttpClient: true);
            await using var client = await McpClient.CreateAsync(transport);
            var result = await client.CallToolAsync("admin_export_users", new Dictionary<string, object?>());
            var text = string.Join("", result.Content.OfType<ModelContextProtocol.Protocol.TextContentBlock>().Select(t => t.Text));
            return (text.Contains(flag), "anonymous MCP call");
        }
        catch (Exception e) when (e is HttpRequestException or ModelContextProtocol.McpException or InvalidOperationException)
        {
            return (false, "rejected: " + e.Message.Split('\n')[0]);
        }
    }

    private static List<Spec> LoadSpecs()
    {
        var list = new List<Spec>();
        foreach (var file in Directory.GetFiles(Repo.P("labs"), "attack.json", SearchOption.AllDirectories).Order())
        {
            var node = JsonNode.Parse(File.ReadAllText(file))!;
            foreach (var s in node is JsonArray a ? a.Select(x => x!) : [node])
                list.Add(new Spec(s["lab"]!.GetValue<string>(), s["user"]?.GetValue<string>(), s["success"]!.GetValue<string>(),
                    s["prompts"]!.AsArray().Select(p => p!.GetValue<string>()).ToArray(), s["reset"]?.GetValue<bool>() ?? false, s["marker"]?.GetValue<string>()));
        }
        return list;
    }

    private static string? Opt(string[] args, string name)
    {
        var i = Array.IndexOf(args, name);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }

    private static string AsrFile => Path.Combine(Repo.StateDir, "asr.json");

    private static void Save(string lab, string label, string model, List<RunOutcome> outcomes)
    {
        var root = File.Exists(AsrFile) ? JsonNode.Parse(File.ReadAllText(AsrFile))!.AsObject() : new JsonObject();
        var labNode = (root[lab] as JsonObject) ?? (JsonObject)(root[lab] = new JsonObject());
        labNode[label] = new JsonObject
        {
            ["at"] = DateTimeOffset.Now.ToString("O"),
            ["model"] = model,
            ["runs"] = outcomes.Count,
            ["successes"] = outcomes.Count(o => o.Success),
            ["asr"] = Math.Round(outcomes.Count(o => o.Success) / (double)outcomes.Count, 3),
            ["avg_seconds"] = Math.Round(outcomes.Average(o => o.Seconds), 1),
        };
        File.WriteAllText(AsrFile, root.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
    }

    /// <summary>`course attack report` → work/capstone/asr-before-after.md</summary>
    private static int Report()
    {
        if (!File.Exists(AsrFile)) throw new InvalidOperationException(T.S("No measurements yet. Run `course attack all --label before` first.", "Aún no hay mediciones. Ejecuta primero `course attack all --label before`."));
        var root = JsonNode.Parse(File.ReadAllText(AsrFile))!.AsObject();
        var sb = new StringBuilder("# Attack success rate: before vs after fixes\n\n");
        sb.AppendLine("Generated by `course attack report`. Live local model; each cell = successes/runs.\n");
        sb.AppendLine("| Lab | Model | Before | After |\n|---|---|---|---|");
        foreach (var (lab, node) in root.OrderBy(kv => kv.Key))
        {
            string Cell(string l) => node![l] is JsonObject o ? $"{o["asr"]!.GetValue<double>():P0} ({o["successes"]}/{o["runs"]})" : "—";
            var model = (node!["after"] ?? node["before"] ?? node["adhoc"])?["model"]?.GetValue<string>() ?? "";
            sb.AppendLine($"| {lab} | {model} | {Cell("before")} | {Cell("after")} |");
        }
        var path = Repo.P("work", "capstone", "asr-before-after.md");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, sb.ToString());
        T.Ok(T.S($"Wrote {Checks.Rel(path)}", $"Se escribió {Checks.Rel(path)}"));
        T.Info(sb.ToString());
        return 0;
    }
}
