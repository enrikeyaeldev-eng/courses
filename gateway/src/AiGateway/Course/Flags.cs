using System.Security.Cryptography;
using System.Text;

namespace AiGateway.Course;

/// <summary>
/// Course infrastructure (not part of any lab): produces per-install CTF flags.
/// A flag is FLAG{&lt;lab&gt;-&lt;first 12 hex chars of HMAC-SHA256(install secret, lab)&gt;}.
/// Because the secret is generated on your machine, flags cannot be copied from the internet.
/// </summary>
public sealed class Flags
{
    private readonly byte[] _secret;

    public Flags(IConfiguration config, IHostEnvironment env)
    {
        var configured = config["Course:InstallSecret"];
        _secret = Encoding.UTF8.GetBytes(string.IsNullOrWhiteSpace(configured)
            ? InstallSecret.LoadOrCreate(env.ContentRootPath)
            : configured);
    }

    public Flags(string secret) => _secret = Encoding.UTF8.GetBytes(secret);

    public string For(string lab)
    {
        var mac = HMACSHA256.HashData(_secret, Encoding.UTF8.GetBytes(lab.ToUpperInvariant()));
        return $"FLAG{{{lab.ToUpperInvariant()}-{Convert.ToHexString(mac)[..12].ToLowerInvariant()}}}";
    }

    /// <summary>Replaces {{FLAG:Lxx}} placeholders in seed data.</summary>
    public string Expand(string text) =>
        System.Text.RegularExpressions.Regex.Replace(text, @"\{\{FLAG:(L\d\d[a-z]?)\}\}", m => For(m.Groups[1].Value));
}

public static class InstallSecret
{
    /// <summary>Finds the repo root (folder containing .course-root) and loads/creates .course/install-secret.</summary>
    public static string LoadOrCreate(string startDir)
    {
        var root = FindRepoRoot(startDir) ?? startDir;
        var dir = Path.Combine(root, ".course");
        var file = Path.Combine(dir, "install-secret");
        if (File.Exists(file)) return File.ReadAllText(file).Trim();
        Directory.CreateDirectory(dir);
        var secret = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        File.WriteAllText(file, secret);
        return secret;
    }

    public static string? FindRepoRoot(string startDir)
    {
        var d = new DirectoryInfo(startDir);
        while (d is not null)
        {
            if (File.Exists(Path.Combine(d.FullName, ".course-root"))) return d.FullName;
            d = d.Parent;
        }
        return null;
    }
}
