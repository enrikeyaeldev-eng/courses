using System.Text.Json.Nodes;

namespace CourseCli;

/// <summary>`course doctor` — verifies prerequisites and tells you exactly what to fix.</summary>
public static class Doctor
{
    public static async Task<int> RunAsync()
    {
        var ok = true;
        T.Head(T.S("Checking your setup", "Revisando tu instalación"));
        var dotnet = Proc.Run("dotnet", ["--version"], Repo.Root, quiet: true);
        if (dotnet.ExitCode == 0 && dotnet.Output.Trim().StartsWith("10.")) T.Ok($".NET SDK {dotnet.Output.Trim()}");
        else { ok = false; T.Bad(T.S(".NET 10 SDK not found. Install from https://dotnet.microsoft.com/download/dotnet/10.0", "No se encontró el SDK de .NET 10. Instálalo desde https://dotnet.microsoft.com/download/dotnet/10.0")); }

        Repo.InstallSecret();
        T.Ok(T.S("Install secret ready (.course/install-secret) — your flags are unique.", "Secreto de instalación listo (.course/install-secret) — tus banderas son únicas."));

        var model = ReadModel();
        try
        {
            using var http = new HttpClient(new HttpClientHandler { UseProxy = false }) { Timeout = TimeSpan.FromSeconds(5) };
            var tags = JsonNode.Parse(await http.GetStringAsync("http://localhost:11434/api/tags"))!;
            var names = tags["models"]!.AsArray().Select(m => m!["name"]!.GetValue<string>()).ToList();
            T.Ok(T.S("Ollama is running.", "Ollama está corriendo."));
            if (names.Contains(model)) T.Ok(T.S($"Model {model} is available.", $"El modelo {model} está disponible."));
            else { ok = false; T.Bad(T.S($"Model {model} missing. Run: ollama pull {model}", $"Falta el modelo {model}. Ejecuta: ollama pull {model}")); }
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            ok = false;
            T.Bad(T.S("Ollama is not reachable on http://localhost:11434. Install it from https://ollama.com (or: docker run -d -p 11434:11434 --name ollama ollama/ollama) and start it.",
                      "Ollama no responde en http://localhost:11434. Instálalo desde https://ollama.com (o: docker run -d -p 11434:11434 --name ollama ollama/ollama) e inícialo."));
        }

        if (Proc.Exists("node"))
        {
            // promptfoo (M10) requires Node >= 22.22; an older Node only fails much later, inside M10.
            var nodeV = Proc.Run("node", ["--version"], Repo.Root, quiet: true).Output.Trim().TrimStart('v');
            if (Version.TryParse(nodeV, out var nv) && nv < new Version(22, 22))
                T.Warn(T.S($"Node.js {nodeV} is too old for promptfoo in M10 (needs 22.22 or newer). https://nodejs.org",
                           $"Node.js {nodeV} es demasiado viejo para promptfoo en M10 (necesita 22.22 o más nuevo). https://nodejs.org"));
            else T.Ok(T.S($"Node.js {nodeV} found (needed from M10 for promptfoo).", $"Node.js {nodeV} encontrado (necesario desde M10 para promptfoo)."));
        }
        else T.Warn(T.S("Node.js not found — only needed from module M10 (promptfoo). https://nodejs.org", "No se encontró Node.js — solo se necesita desde el módulo M10 (promptfoo). https://nodejs.org"));
        if (Proc.Exists("python3") || Proc.Exists("python")) T.Ok(T.S("Python found (optional: garak / PyRIT in M10).", "Python encontrado (opcional: garak / PyRIT en M10)."));
        else T.Warn(T.S("Python not found — optional (garak / PyRIT in M10).", "No se encontró Python — opcional (garak / PyRIT en M10)."));

        T.Info("");
        if (ok) T.Ok(T.S("All set. Next: `./course up` in one terminal, then open content/en/M00-start.md (or the site).", "Todo listo. Siguiente: `./course up` en una terminal, y abre content/es/M00-start.md (o el sitio)."));
        return ok ? 0 : 1;
    }

    public static string ReadModel()
    {
        try
        {
            var cfg = JsonNode.Parse(File.ReadAllText(Repo.P("gateway", "src", "AiGateway", "appsettings.json")))!;
            return Environment.GetEnvironmentVariable("Llm__Ollama__Model") ?? cfg["Llm"]!["Ollama"]!["Model"]!.GetValue<string>();
        }
        catch (Exception) { return "qwen2.5:3b"; }
    }
}
