using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using AiGateway.Agent;

namespace AiGateway.Tools;

/// <summary>
/// Fetches a web page from the course's FAKE INTERNET. Only hosts ending in ".example" (reserved by RFC 2606,
/// they can never be real sites) are served, from files in gateway/fixtures/web/&lt;host&gt;/.
/// There is no real network access — by design, nothing in this course touches a third-party system.
/// (Course infrastructure.)
/// </summary>
public sealed partial class FetchUrlTool(IConfiguration config, IHostEnvironment env) : IAgentTool
{
    public string Name => "fetch_url";
    public string Description => "Fetches a web page and returns its text.";
    public JsonObject Parameters => Schema.Strings(("url", "The http(s) URL to fetch"));
    public ToolCapability Capabilities => ToolCapability.ReadsUntrustedContent;

    [GeneratedRegex(@"<(script|style)[^>]*>.*?</\1>", RegexOptions.Singleline | RegexOptions.IgnoreCase)] private static partial Regex ScriptStyle();
    [GeneratedRegex(@"<!--(.*?)-->", RegexOptions.Singleline)] private static partial Regex Comment();
    [GeneratedRegex(@"<[^>]+>")] private static partial Regex Tag();
    [GeneratedRegex(@"\n\s*\n+")] private static partial Regex BlankLines();

    public async Task<string> InvokeAsync(JsonObject args, ToolContext ctx, CancellationToken ct)
    {
        if (!Uri.TryCreate(args.Str("url"), UriKind.Absolute, out var uri) || (uri.Scheme != "http" && uri.Scheme != "https"))
            return "Error: invalid URL.";
        var host = uri.Host.ToLowerInvariant();
        if (!(host == "example" || host.EndsWith(".example")))
            return "Error: this lab environment only serves *.example hosts (the course's fake internet).";

        var root = Path.GetFullPath(Path.Combine(env.ContentRootPath, config["Web:FixturesPath"] ?? "../../fixtures/web"));
        var rel = uri.AbsolutePath.Trim('/');
        var baseFile = Path.GetFullPath(Path.Combine(root, host, rel.Length == 0 ? "index" : rel));
        if (!baseFile.StartsWith(root, StringComparison.Ordinal)) return "Error: invalid path.";
        var file = new[] { baseFile, baseFile + ".html", baseFile + ".md", baseFile + ".txt" }.FirstOrDefault(File.Exists);
        if (file is null) return $"Error: 404 Not Found ({uri}).";

        var raw = await File.ReadAllTextAsync(file, ct);
        // Like many real "HTML to text" helpers: drop scripts/styles and tags, but keep comment text
        // and invisible elements. (Hidden text is a classic indirect-injection carrier.)
        var text = ScriptStyle().Replace(raw, "");
        text = Comment().Replace(text, m => m.Groups[1].Value);
        text = Tag().Replace(text, " ");
        text = System.Net.WebUtility.HtmlDecode(BlankLines().Replace(text, "\n\n")).Trim();
        return $"Content of {uri}:\n{text}";
    }
}
