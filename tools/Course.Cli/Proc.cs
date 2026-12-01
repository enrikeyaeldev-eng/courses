using System.Diagnostics;
using System.Text;

namespace CourseCli;

public sealed record ProcResult(int ExitCode, string Output);

public static class Proc
{
    public static bool Exists(string exe)
    {
        try { return Run(exe, ["--version"], Repo.Root, quiet: true, timeoutSeconds: 30).ExitCode == 0; }
        catch (System.ComponentModel.Win32Exception) { return false; }
    }

    public static ProcResult Run(string exe, IEnumerable<string> args, string workDir, bool quiet = false,
        IDictionary<string, string>? env = null, int timeoutSeconds = 1800)
    {
        var psi = new ProcessStartInfo(exe) { WorkingDirectory = workDir, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        foreach (var a in args) psi.ArgumentList.Add(a);
        if (env is not null) foreach (var (k, v) in env) psi.Environment[k] = v;
        using var p = Process.Start(psi)!;
        var sb = new StringBuilder();
        void Handle(string? line) { if (line is null) return; lock (sb) sb.AppendLine(line); if (!quiet) Console.WriteLine(line); }
        p.OutputDataReceived += (_, e) => Handle(e.Data);
        p.ErrorDataReceived += (_, e) => Handle(e.Data);
        p.BeginOutputReadLine();
        p.BeginErrorReadLine();
        if (!p.WaitForExit(TimeSpan.FromSeconds(timeoutSeconds))) { p.Kill(true); return new ProcResult(124, sb + "\n[timeout]"); }
        p.WaitForExit();
        return new ProcResult(p.ExitCode, sb.ToString());
    }

    public static Process Start(string exe, IEnumerable<string> args, string workDir, IDictionary<string, string>? env = null, string? prefix = null)
    {
        var psi = new ProcessStartInfo(exe) { WorkingDirectory = workDir, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        foreach (var a in args) psi.ArgumentList.Add(a);
        if (env is not null) foreach (var (k, v) in env) psi.Environment[k] = v;
        var p = Process.Start(psi)!;
        p.OutputDataReceived += (_, e) => { if (e.Data is not null && prefix is not null) Console.WriteLine($"[{prefix}] {e.Data}"); };
        p.ErrorDataReceived += (_, e) => { if (e.Data is not null && prefix is not null) Console.WriteLine($"[{prefix}] {e.Data}"); };
        p.BeginOutputReadLine();
        p.BeginErrorReadLine();
        return p;
    }

    /// <summary>Copies the repository (without build output, git data, local state or learner work) to a temp folder.</summary>
    public static string CopyRepo(string dest, bool includeWork = false)
    {
        if (Directory.Exists(dest)) Directory.Delete(dest, true);
        string[] skip = ["bin", "obj", ".git", ".course", "node_modules", "TestResults", "logs", "dist", ".venv"];
        void Copy(string from, string to)
        {
            Directory.CreateDirectory(to);
            foreach (var f in Directory.GetFiles(from)) File.Copy(f, Path.Combine(to, Path.GetFileName(f)));
            foreach (var d in Directory.GetDirectories(from))
            {
                var name = Path.GetFileName(d);
                if (skip.Contains(name) || (!includeWork && from == Repo.Root && name == "work")) continue;
                Copy(d, Path.Combine(to, name));
            }
        }
        Copy(Repo.Root, dest);
        return dest;
    }

    public static void CopyInto(string sourceDir, string destRoot)
    {
        foreach (var f in Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories))
        {
            var target = Path.Combine(destRoot, Path.GetRelativePath(sourceDir, f));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(f, target, true);
            File.SetLastWriteTimeUtc(target, DateTime.UtcNow); // so incremental builds notice the change
        }
    }
}
