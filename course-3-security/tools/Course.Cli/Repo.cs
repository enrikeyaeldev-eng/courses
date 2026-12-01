using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace CourseCli;

/// <summary>Repository paths, the learner's progress file and flag computation.</summary>
public static class Repo
{
    public static readonly string Root = FindRoot();
    public static string P(params string[] parts) => Path.Combine([Root, .. parts]);
    public static string StateDir => Directory.CreateDirectory(P(".course")).FullName;

    private static string FindRoot()
    {
        var d = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (d is not null && !File.Exists(Path.Combine(d.FullName, ".course-root"))) d = d.Parent;
        if (d is not null) return d.FullName;
        d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !File.Exists(Path.Combine(d.FullName, ".course-root"))) d = d.Parent;
        return d?.FullName ?? throw new InvalidOperationException("Run this from inside the course repository.");
    }

    public static string InstallSecret()
    {
        var file = Path.Combine(StateDir, "install-secret");
        if (!File.Exists(file)) File.WriteAllText(file, Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
        return File.ReadAllText(file).Trim();
    }

    /// <summary>Same algorithm as gateway/src/AiGateway/Course/Flags.cs.</summary>
    public static string Flag(string lab)
    {
        var mac = HMACSHA256.HashData(Encoding.UTF8.GetBytes(InstallSecret()), Encoding.UTF8.GetBytes(lab.ToUpperInvariant()));
        return $"FLAG{{{lab.ToUpperInvariant()}-{Convert.ToHexString(mac)[..12].ToLowerInvariant()}}}";
    }

    public static string LabDir(string lab)
    {
        var id = lab.ToUpperInvariant()[..3];
        return Directory.GetDirectories(P("labs")).FirstOrDefault(d => Path.GetFileName(d).StartsWith(id, StringComparison.OrdinalIgnoreCase))
               ?? throw new ArgumentException($"Unknown lab {lab}");
    }
}

/// <summary>.course/progress.json — flags, checks, quiz state (Leitner boxes), language.</summary>
public sealed class Progress
{
    private static string FilePath => Path.Combine(Repo.StateDir, "progress.json");
    public JsonObject Data { get; }

    private Progress(JsonObject data) => Data = data;

    public static Progress Load()
    {
        try { return new(File.Exists(FilePath) ? JsonNode.Parse(File.ReadAllText(FilePath))!.AsObject() : new JsonObject()); }
        catch (JsonException) { return new(new JsonObject()); }
    }

    public void Save() => File.WriteAllText(FilePath, Data.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));

    public JsonObject Section(string name) => (Data[name] as JsonObject) ?? (JsonObject)(Data[name] = new JsonObject());

    public string Lang
    {
        get => Data["lang"]?.GetValue<string>() ?? Environment.GetEnvironmentVariable("COURSE_LANG") ?? "en";
        set => Data["lang"] = value;
    }

    public void Mark(string section, string key, JsonNode value) { Section(section)[key] = value; Save(); }
}
