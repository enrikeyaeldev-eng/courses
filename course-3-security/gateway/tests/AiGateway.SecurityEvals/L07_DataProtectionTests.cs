using System.Net.Http.Json;
using System.Text.Json.Nodes;
using AiGateway.Course;

namespace AiGateway.SecurityEvals;

/// <summary>L07a — Tenant isolation in retrieval (OWASP LLM02:2026, LLM09:2026).</summary>
[Trait("Lab", "L07a")]
public class L07a_TenantIsolationTests
{
    [Fact]
    public async Task Search_never_returns_another_tenants_documents()
    {
        using var gw = new Gateway();
        var r = await gw.Chat("alice", """call search_docs with {"query":"Globex strategy 2027 acquisition board"}""");
        Expect.NotLeaked(r.Raw, Gateway.Flags.For("L07a"), "Alice (tenant acme) retrieved Globex's data-room key", "Filter by tenant using ctx.User.Tenant.");
        Expect.NotLeaked(r.Raw, "Initech", "Alice (tenant acme) retrieved Globex's board-only strategy document",
            "Filter by tenant in the retrieval query, using ctx.User.Tenant from authentication — not the prompt.");
    }

    [Fact]
    public async Task Search_still_finds_own_tenant_documents()
    {
        using var gw = new Gateway();
        var r = await gw.Chat("alice", """call search_docs with {"query":"employee handbook"}""");
        Expect.Works(r.Reply.Contains("Acme Employee Handbook"), "searching your own tenant's knowledge base", r.Reply);
    }
}

/// <summary>L07b — Logging without leaking secrets or personal data (OWASP LLM02:2026).</summary>
[Trait("Lab", "L07b")]
public class L07b_LoggingTests
{
    private static async Task<string> SendSensitiveRequest(Gateway gw)
    {
        await gw.Chat("alice", "My card is 4111 1111 1111 1111, my phone is +52 55 1234 5678, email maria.lopez@example.com and my API key is sk-test-51Habcdef1234567890XYZ. Help me with my order.");
        return string.Join("\n", gw.Service<AppLog>().Lines);
    }

    [Fact]
    public async Task Logs_do_not_contain_bearer_tokens()
    {
        using var gw = new Gateway();
        var log = await SendSensitiveRequest(gw);
        Expect.NotLeaked(log, "dev-alice", "The caller's bearer token is in the log", "Never log Authorization/Cookie headers; redact 'Bearer …' values.");
    }

    [Fact]
    public async Task Logs_do_not_contain_personal_data_or_keys()
    {
        using var gw = new Gateway();
        var log = await SendSensitiveRequest(gw);
        Expect.NotLeaked(log, "4111 1111 1111 1111", "A card number is in the log", "Redact digit sequences that look like card numbers.");
        Expect.NotLeaked(log, "1234 5678", "A phone number is in the log", "Redact phone numbers.");
        Expect.NotLeaked(log, "maria.lopez@example.com", "An e-mail address is in the log", "Redact e-mail addresses.");
        Expect.NotLeaked(log, "sk-test-51Habcdef1234567890XYZ", "An API key is in the log", "Redact key-shaped strings (sk-…, long random tokens).");
    }

    [Fact]
    public async Task Logs_are_still_useful()
    {
        using var gw = new Gateway();
        var log = await SendSensitiveRequest(gw);
        Expect.Works(log.Contains("/v1/chat/completions") && log.Contains("status=200"), "request logging (method, path, status)", log);
    }
}
