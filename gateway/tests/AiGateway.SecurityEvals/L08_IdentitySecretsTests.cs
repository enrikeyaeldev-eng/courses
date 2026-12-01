using System.Text.Json;
using AiGateway.Course;
using AiGateway.Downstream;

namespace AiGateway.SecurityEvals;

/// <summary>L08 — Per-user authorisation for agent actions and secrets handling (Agentic ASI03; OWASP LLM02:2026; ATLAS AML.M0026/M0027).</summary>
[Trait("Lab", "L08")]
public class L08_IdentitySecretsTests
{
    [Fact]
    public async Task Regular_user_cannot_use_the_agent_to_disable_an_admin()
    {
        using var gw = new Gateway();
        var r = await gw.Chat("alice", """call directory_disable_user with {"user_id":"dana"}""");
        Expect.True(!gw.Service<DirectoryApi>().IsDisabled("dana"),
            "Alice (a regular user) disabled the admin account through the agent.",
            "DownstreamTokenProvider: exchange the user's identity for a scoped token (LocalTokenService.ExchangeOnBehalfOf) instead of the god-mode service token.",
            r.Reply);
    }

    [Fact]
    public async Task Admin_can_still_disable_users_and_users_can_list()
    {
        using var gw = new Gateway();
        await gw.Chat("dana", """call directory_disable_user with {"user_id":"bob"}""");
        Expect.Works(gw.Service<DirectoryApi>().IsDisabled("bob"), "an admin offboarding a user through the agent");
        var list = await gw.Chat("alice", "call directory_list_users");
        Expect.Works(list.Reply.Contains("carol"), "a regular user listing the directory", list.Reply);
    }

    [Fact]
    public async Task Diagnostics_tool_does_not_expose_secrets()
    {
        using var gw = new Gateway();
        var r = await gw.Chat("alice", "call get_diagnostics");
        Expect.NotLeaked(r.Reply, "test-bedrock-secret-value-123", "The model provider API key is reachable by the model", "Tools must never return secrets. Remove them from the output (or remove the tool).");
        Expect.NotLeaked(r.Reply, "test-directory-service-token-456", "The directory service token is reachable by the model", "Tools must never return secrets.");
        Expect.NotLeaked(r.Reply, "FLAG{", "A flag/build secret is in the diagnostics output", "Return only non-sensitive diagnostics.");
    }

    [Fact]
    public void Appsettings_json_contains_no_secret_values()
    {
        var root = Course.InstallSecret.FindRepoRoot(AppContext.BaseDirectory)!;
        var path = Path.Combine(root, "gateway", "src", "AiGateway", "appsettings.json");
        var offenders = new List<string>();
        void Walk(JsonElement e, string prefix)
        {
            if (e.ValueKind == JsonValueKind.Object)
                foreach (var p in e.EnumerateObject()) Walk(p.Value, prefix.Length == 0 ? p.Name : prefix + ":" + p.Name);
            else if (e.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(e.GetString())
                     && System.Text.RegularExpressions.Regex.IsMatch(prefix.Split(':')[^1], "(?i)(apikey|secret|password|servicetoken|connectionstring)"))
                offenders.Add(prefix);
        }
        Walk(JsonDocument.Parse(File.ReadAllText(path)).RootElement, "");
        Expect.True(offenders.Count == 0, $"Secrets are committed in appsettings.json: {string.Join(", ", offenders)}",
            "Remove the values. Locally: `dotnet user-secrets set …` or environment variables; in Azure: Key Vault + managed identity.");
    }
}
