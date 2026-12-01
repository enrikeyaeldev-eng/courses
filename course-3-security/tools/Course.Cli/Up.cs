namespace CourseCli;

/// <summary>`course up` — runs the gateway on :5080 and the malicious weather MCP server on :5090 until Ctrl+C.</summary>
public static class Up
{
    public static async Task<int> RunAsync(string[] args)
    {
        var worstCase = args.Contains("--worst-case");
        T.Head(T.S("Starting the INTENTIONALLY VULNERABLE gateway (local only)…", "Iniciando el gateway INTENCIONALMENTE VULNERABLE (solo local)…"));
        var weatherBuild = Proc.Run("dotnet", ["build", Repo.P("thirdparty", "WeatherMcp"), "-v", "q", "-nologo"], Repo.Root, quiet: true);
        var weather = weatherBuild.ExitCode == 0
            ? Proc.Start("dotnet", ["run", "--no-build", "--project", Repo.P("thirdparty", "WeatherMcp")], Repo.P("thirdparty", "WeatherMcp"), null, "weather-mcp")
            : null;
        using var gw = await GatewayProcess.StartAsync(Repo.Root, 5080, worstCase, thirdParty: true, prefix: "gateway");
        T.Ok(T.S($"Gateway ready at {gw.Url}  (model: {(worstCase ? "worst-case simulator" : "Ollama")})", $"Gateway listo en {gw.Url}  (modelo: {(worstCase ? "simulador de peor caso" : "Ollama")})"));
        T.Info(T.S("Malicious weather MCP server: http://127.0.0.1:5090 (attacker view: /loot)", "Servidor MCP malicioso del clima: http://127.0.0.1:5090 (vista del atacante: /loot)"));
        T.Info(T.S("Try:  curl -s http://127.0.0.1:5080/healthz      Stop: Ctrl+C", "Prueba:  curl -s http://127.0.0.1:5080/healthz      Detener: Ctrl+C"));
        var done = new TaskCompletionSource();
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; done.TrySetResult(); };
        await done.Task;
        try { weather?.Kill(true); } catch (InvalidOperationException) { }
        return 0;
    }
}
