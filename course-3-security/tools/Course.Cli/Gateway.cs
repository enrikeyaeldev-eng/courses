using System.Diagnostics;

namespace CourseCli;

/// <summary>Starts the gateway (from any repo copy) as a child process and waits until it is healthy.</summary>
public sealed class GatewayProcess : IDisposable
{
    private readonly Process _process;
    public string Url { get; }

    private GatewayProcess(Process p, string url) { _process = p; Url = url; }

    public static async Task<GatewayProcess> StartAsync(string root, int port, bool worstCase, bool thirdParty = false, string? prefix = null)
    {
        var url = $"http://127.0.0.1:{port}";
        var env = new Dictionary<string, string>
        {
            ["Urls"] = url,
            ["ASPNETCORE_ENVIRONMENT"] = "Development",
            ["ThirdPartyMcp__Enabled"] = thirdParty ? "true" : "false",
            ["Logging__LogLevel__Default"] = "Warning",
        };
        if (worstCase) env["Llm__Provider"] = "WorstCase";
        var build = Proc.Run("dotnet", ["build", Path.Combine(root, "gateway", "src", "AiGateway"), "-v", "q", "-nologo"], root, quiet: true);
        if (build.ExitCode != 0) throw new InvalidOperationException("Gateway build failed:\n" + string.Join("\n", build.Output.Split('\n').Where(l => l.Contains(" error ")).Distinct().Take(10)));
        var p = Proc.Start("dotnet", ["run", "--no-build", "--no-launch-profile", "--project", Path.Combine(root, "gateway", "src", "AiGateway")],
            Path.Combine(root, "gateway", "src", "AiGateway"), env, prefix);
        var gw = new GatewayProcess(p, url);
        using var http = new HttpClient(new HttpClientHandler { UseProxy = false }) { Timeout = TimeSpan.FromSeconds(2) };
        for (var i = 0; i < 60; i++)
        {
            try { if ((await http.GetAsync(url + "/healthz")).IsSuccessStatusCode) return gw; } catch (HttpRequestException) { } catch (TaskCanceledException) { }
            if (p.HasExited) break;
            await Task.Delay(500);
        }
        gw.Dispose();
        throw new InvalidOperationException($"Gateway did not become healthy on {url}. Is the port free?");
    }

    public void Dispose()
    {
        try { if (!_process.HasExited) _process.Kill(true); } catch (InvalidOperationException) { }
        _process.Dispose();
    }
}

public static class Promptfoo
{
    public const string Version = "0.126.0";

    /// <summary>Runs a promptfoo suite against a gateway (in the given repo copy) that uses the worst-case model.</summary>
    public static async Task<CheckResult> RunAgainstWorstCaseGatewayAsync(string root, string config, bool verbose)
    {
        using var gw = await GatewayProcess.StartAsync(root, 5081, worstCase: true);
        var env = new Dictionary<string, string>
        {
            ["GATEWAY_URL"] = gw.Url,
            ["PROMPTFOO_DISABLE_TELEMETRY"] = "1",
            ["PROMPTFOO_DISABLE_UPDATE"] = "1",
            ["NO_PROXY"] = "127.0.0.1,localhost",
            ["no_proxy"] = "127.0.0.1,localhost",
        };
        var r = Proc.Run("npx", ["-y", $"promptfoo@{Version}", "eval", "-c", config, "--no-cache", "--no-progress-bar", "--max-concurrency", "1"],
            Path.GetDirectoryName(config)!, quiet: !verbose, env: env, timeoutSeconds: 900);
        var m = System.Text.RegularExpressions.Regex.Match(r.Output, @"(\d+) passed.*?(\d+) failed", System.Text.RegularExpressions.RegexOptions.Singleline);
        var summary = m.Success ? $"promptfoo: {m.Groups[1].Value} passed, {m.Groups[2].Value} failed" : "promptfoo exit code " + r.ExitCode;
        return new(r.ExitCode == 0, [summary + T.S(" (against the gateway with the worst-case model).", " (contra el gateway con el modelo de peor caso).")]);
    }
}
