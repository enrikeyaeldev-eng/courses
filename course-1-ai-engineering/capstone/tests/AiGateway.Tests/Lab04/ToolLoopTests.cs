using AiGateway.Tools;

namespace AiGateway.Tests.Lab04;

[Trait("Lab", "04"), Trait("Step", "04.2")]
public class ToolLoopTests
{
    private static readonly AIFunction Convert = AIFunctionFactory.Create(BuiltInTools.ConvertCurrency, "convert_currency");
    private static readonly AIFunction Boom = AIFunctionFactory.Create(string () => throw new InvalidOperationException("db is down"), "boom");

    [Fact]
    public async Task Runs_the_requested_tool_and_returns_the_final_answer()
    {
        var fake = new ScriptedChatClient()
            .ThenToolCall("convert_currency", new() { ["amount"] = 100, ["from"] = "USD", ["to"] = "MXN" }, input: 100, output: 20)
            .Then("100 USD is 1850 MXN.", input: 150, output: 10);
        List<ChatMessage> history = [new(ChatRole.User, "100 USD in MXN?")];

        var result = await ToolLoop.RunAsync(fake, history, null, [Convert]);

        Assert.Equal("100 USD is 1850 MXN.", result.Final.Text);
        Assert.Equal(2, result.ModelCalls);
        Assert.Equal(["convert_currency"], result.ToolCalls);
        // The second model call must have seen the tool result.
        var toolMessage = fake.Calls[1].Messages.Single(m => m.Role == ChatRole.Tool);
        var fr = Assert.IsType<FunctionResultContent>(Assert.Single(toolMessage.Contents));
        Assert.Equal("call-1", fr.CallId);
        Assert.Contains("1850", fr.Result?.ToString());
        // Tools were offered to the model.
        Assert.Contains(fake.Calls[0].Options!.Tools!, t => t.Name == "convert_currency");
    }

    [Fact]
    public async Task Usage_is_summed_across_all_model_calls()
    {
        var fake = new ScriptedChatClient()
            .ThenToolCall("convert_currency", new() { ["amount"] = 1, ["from"] = "USD", ["to"] = "MXN" }, input: 100, output: 20)
            .Then("done", input: 150, output: 10);
        var result = await ToolLoop.RunAsync(fake, [new(ChatRole.User, "x")], null, [Convert]);
        Assert.Equal(250, result.Usage.InputTokenCount);
        Assert.Equal(30, result.Usage.OutputTokenCount);
        Assert.Equal(250, result.Final.Usage!.InputTokenCount);
    }

    [Fact]
    public async Task Unknown_tools_and_tool_errors_are_reported_back_to_the_model_without_stack_traces()
    {
        var fake = new ScriptedChatClient().ThenToolCall("delete_everything", callId: "a").ThenToolCall("boom", callId: "b").Then("sorry");
        var result = await ToolLoop.RunAsync(fake, [new(ChatRole.User, "x")], null, [Convert, Boom]);

        var results = fake.Calls[2].Messages.Where(m => m.Role == ChatRole.Tool).SelectMany(m => m.Contents).OfType<FunctionResultContent>().ToList();
        Assert.Equal("Error: unknown tool 'delete_everything'", results.Single(r => r.CallId == "a").Result?.ToString());
        var boom = results.Single(r => r.CallId == "b").Result?.ToString()!;
        Assert.StartsWith("Error: ", boom);
        Assert.Contains("db is down", boom);
        Assert.DoesNotContain(" at ", boom);
        Assert.Equal("sorry", result.Final.Text);
    }

    [Fact]
    public async Task Stops_runaway_loops()
    {
        var fake = new ScriptedChatClient((_, _) => new ChatResponse(new ChatMessage(ChatRole.Assistant,
            [new FunctionCallContent(Guid.NewGuid().ToString(), "convert_currency", new Dictionary<string, object?> { ["amount"] = 1, ["from"] = "USD", ["to"] = "MXN" })])));
        await Assert.ThrowsAsync<ToolLoopLimitExceededException>(() => ToolLoop.RunAsync(fake, [new(ChatRole.User, "x")], null, [Convert], maxModelCalls: 3));
        Assert.Equal(3, fake.Calls.Count);
    }

    [Fact]
    public async Task Does_not_mutate_the_callers_options()
    {
        var options = new ChatOptions { Temperature = 0.1f };
        await ToolLoop.RunAsync(new ScriptedChatClient("hi"), [new(ChatRole.User, "x")], options, [Convert]);
        Assert.Null(options.Tools);
    }
}
