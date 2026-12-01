using AiGateway.Evals;

namespace AiGateway.Tests.Lab09;

[Trait("Lab", "09"), Trait("Step", "09.2")]
public class JudgeTests
{
    [Fact]
    public async Task Judge_prompt_contains_rubric_question_and_answer_and_parses_the_verdict()
    {
        var fake = new ScriptedChatClient("""{"pass":true,"reason":"mentions 429"}""");
        var v = await new LlmJudge(fake).JudgeAsync("What happens over the limit?", "You get 429.", "Must mention 429.");

        Assert.True(v.Pass);
        Assert.Equal("mentions 429", v.Reason);
        var call = Assert.Single(fake.Calls);
        Assert.Equal(0f, call.Options!.Temperature);
        var prompt = string.Join("\n", call.Messages.Select(m => m.Text));
        Assert.Contains("Must mention 429.", prompt);
        Assert.Contains("What happens over the limit?", prompt);
        Assert.Contains("You get 429.", prompt);
    }

    [Fact]
    public async Task Unparseable_judge_output_fails_closed()
    {
        var v = await new LlmJudge(new ScriptedChatClient("Looks great to me!")).JudgeAsync("q", "a", "r");
        Assert.False(v.Pass);
        Assert.Equal("judge output could not be parsed", v.Reason);
    }

    [Fact]
    public async Task Pairwise_compares_twice_with_swapped_order()
    {
        // A is genuinely better: first call (A first) says "first", second call (B first) says "second".
        var fake = new ScriptedChatClient("""{"winner":"first"}""", """{"winner":"second"}""");
        var v = await new LlmJudge(fake).CompareAsync("q", "answer A", "answer B", "accuracy");

        Assert.Equal(new PairwiseVerdict("A", false), v);
        Assert.Equal(2, fake.Calls.Count);
        var p1 = fake.Calls[0].Messages.Last().Text;
        var p2 = fake.Calls[1].Messages.Last().Text;
        Assert.True(p1.IndexOf("answer A", StringComparison.Ordinal) < p1.IndexOf("answer B", StringComparison.Ordinal));
        Assert.True(p2.IndexOf("answer B", StringComparison.Ordinal) < p2.IndexOf("answer A", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Pairwise_detects_position_bias()
    {
        var fake = new ScriptedChatClient("""{"winner":"first"}""", """{"winner":"first"}""");
        Assert.Equal(new PairwiseVerdict("tie", true), await new LlmJudge(fake).CompareAsync("q", "a", "b", "c"));
    }

    [Fact]
    public async Task Pairwise_can_pick_B()
    {
        var fake = new ScriptedChatClient("""{"winner":"second"}""", """{"winner":"first"}""");
        Assert.Equal(new PairwiseVerdict("B", false), await new LlmJudge(fake).CompareAsync("q", "a", "b", "c"));
    }
}
