using AiGateway.Structured;

namespace AiGateway.Tests.Lab03;

[Trait("Lab", "03"), Trait("Step", "03.2")]
public class StructuredExtractorTests
{
    private const string Valid = """{"category":"Billing","priority":"High","summary":"Charged twice.","language":"es","requiresHuman":false}""";
    private const string BadLanguage = """{"category":"Billing","priority":"High","summary":"Charged twice.","language":"spanish","requiresHuman":false}""";

    [Fact]
    public async Task Returns_parsed_result_on_first_try_with_temperature_zero_and_a_schema()
    {
        var fake = new ScriptedChatClient(Valid);
        var t = await StructuredExtractor.ExtractAsync<TicketTriage>(fake, "sys", "Me cobraron doble", TicketTriage.Validate);

        Assert.Equal(TicketCategory.Billing, t.Category);
        Assert.Equal(TicketPriority.High, t.Priority);
        var call = Assert.Single(fake.Calls);
        Assert.Equal(0f, call.Options!.Temperature);
        Assert.IsType<ChatResponseFormatJson>(call.Options.ResponseFormat);
        Assert.Equal(ChatRole.System, call.Messages[0].Role);
        Assert.Equal("Me cobraron doble", call.Messages.Last(m => m.Role == ChatRole.User).Text);
    }

    [Fact]
    public async Task Repairs_once_when_validation_fails_and_tells_the_model_why()
    {
        var fake = new ScriptedChatClient(BadLanguage, Valid);
        var t = await StructuredExtractor.ExtractAsync<TicketTriage>(fake, "sys", "x", TicketTriage.Validate);

        Assert.Equal("es", t.Language);
        Assert.Equal(2, fake.Calls.Count);
        var repairRequest = fake.Calls[1].Messages.Last();
        Assert.Equal(ChatRole.User, repairRequest.Role);
        Assert.Contains("language", repairRequest.Text);
        Assert.Contains(fake.Calls[1].Messages, m => m.Role == ChatRole.Assistant && m.Text.Contains("spanish"));
    }

    [Fact]
    public async Task Repairs_when_the_output_is_not_json()
    {
        var fake = new ScriptedChatClient("Sure! Here is the triage: Billing, high.", Valid);
        var t = await StructuredExtractor.ExtractAsync<TicketTriage>(fake, "sys", "x", TicketTriage.Validate);
        Assert.Equal(TicketCategory.Billing, t.Category);
    }

    [Fact]
    public async Task Gives_up_after_max_attempts_with_the_errors()
    {
        var fake = new ScriptedChatClient(BadLanguage, BadLanguage, Valid);
        var ex = await Assert.ThrowsAsync<StructuredOutputException>(() =>
            StructuredExtractor.ExtractAsync<TicketTriage>(fake, "sys", "x", TicketTriage.Validate, maxAttempts: 2));
        Assert.Equal(2, fake.Calls.Count);
        Assert.Contains(ex.Errors, e => e.Contains("language"));
    }
}
