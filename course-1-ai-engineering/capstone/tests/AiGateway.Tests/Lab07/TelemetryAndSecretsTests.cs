using System.Diagnostics;
using AiGateway.Configuration;
using AiGateway.Observability;

namespace AiGateway.Tests.Lab07;

[Trait("Lab", "07"), Trait("Step", "07.2")]
public class TelemetryTests
{
    private const string Prompt = "My CURP is the-secret-prompt-text";

    private static async Task<List<Activity>> Trace(bool logContent)
    {
        var source = "test-" + Guid.NewGuid();
        var activities = new List<Activity>();
        using var listener = new ActivityListener
        {
            ShouldListenTo = s => s.Name == source,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = activities.Add,
        };
        ActivitySource.AddActivityListener(listener);

        var client = new ChatClientBuilder(new ScriptedChatClient("the-secret-response-text"))
            .UseOpenTelemetry(sourceName: source, configure: c => GatewayTelemetry.ConfigureChatTelemetry(c, new TelemetryOptions { LogContent = logContent }))
            .Build();
        await client.GetResponseAsync([new ChatMessage(ChatRole.User, Prompt)], new ChatOptions { ModelId = "fake-model" });
        return activities;
    }

    private static string Dump(IEnumerable<Activity> activities) => string.Join("\n", activities.SelectMany(a =>
        a.TagObjects.Select(t => $"{t.Key}={t.Value}").Concat(a.Events.SelectMany(e => e.Tags.Select(t => $"{e.Name}:{t.Key}={t.Value}")))));

    [Fact]
    public async Task Spans_use_gen_ai_attributes()
    {
        var a = Assert.Single(await Trace(logContent: false));
        Assert.Contains(a.TagObjects, t => t.Key.StartsWith("gen_ai."));
        Assert.Equal("fake-model", a.GetTagItem("gen_ai.request.model"));
    }

    [Fact]
    public async Task Prompt_and_response_text_are_not_recorded_by_default()
    {
        var dump = Dump(await Trace(logContent: false));
        Assert.DoesNotContain("the-secret-prompt-text", dump);
        Assert.DoesNotContain("the-secret-response-text", dump);
    }

    [Fact]
    public async Task Content_is_recorded_only_when_explicitly_enabled() =>
        Assert.Contains("the-secret-prompt-text", Dump(await Trace(logContent: true)));
}

[Trait("Lab", "07"), Trait("Step", "07.2")]
public class SecretRedactionTests
{
    [Fact]
    public void Known_secrets_are_masked_but_short_values_are_not() =>
        Assert.Equal("key=*** id=abc", SecretRedactor.Redact("key=my-configured-key-1 id=abc", ["my-configured-key-1", "abc"]));

    [Fact]
    public void Bearer_tokens_are_masked() =>
        Assert.Equal("Authorization: Bearer ***", SecretRedactor.Redact("Authorization: Bearer eyJhbGciOi.payload.sig"));

    [Fact]
    public void OpenAI_style_keys_are_masked() =>
        Assert.Equal("using sk-*** now", SecretRedactor.Redact("using sk-proj_abcdefghijklmnop1234 now"));

    [Fact]
    public void Aws_access_key_ids_keep_their_prefix() =>
        Assert.Equal("AKIA*** and ASIA***", SecretRedactor.Redact("AKIAIOSFODNN7EXAMPLE and ASIAIOSFODNN7EXAMPLE"));

    [Fact]
    public void Plain_text_is_unchanged() =>
        Assert.Equal("nothing to see", SecretRedactor.Redact("nothing to see"));
}
