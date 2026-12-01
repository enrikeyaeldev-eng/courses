using AiGateway.Llm;

namespace AiGateway.Tests.Lab01;

[Trait("Lab", "01"), Trait("Step", "01.1")]
public class ContextBudgetTests
{
    // Each message: 4 overhead + ceil(len/4). "aaaa" (4 chars) = 1 token → 5 tokens per message below.
    private static readonly ITokenCounter Counter = new ApproximateTokenCounter();
    private static ChatMessage M(ChatRole role, string text = "aaaa") => new(role, text);

    [Fact]
    public void Keeps_everything_when_it_fits()
    {
        var msgs = new[] { M(ChatRole.System), M(ChatRole.User), M(ChatRole.Assistant), M(ChatRole.User) };
        Assert.Equal(msgs, ContextBudget.Fit(msgs, 100, Counter));
    }

    [Fact]
    public void Drops_oldest_turns_first_and_keeps_order()
    {
        var sys = M(ChatRole.System); var u1 = M(ChatRole.User, "u1aa"); var a1 = M(ChatRole.Assistant, "a1aa");
        var u2 = M(ChatRole.User, "u2aa"); var a2 = M(ChatRole.Assistant, "a2aa"); var u3 = M(ChatRole.User, "u3aa");
        // budget for 4 messages of 5 tokens each: system + last + the 2 newest others
        var result = ContextBudget.Fit([sys, u1, a1, u2, a2, u3], 20, Counter);
        Assert.Equal([sys, u2, a2, u3], result);
    }

    [Fact]
    public void Always_keeps_system_and_last_message()
    {
        var sys = M(ChatRole.System); var old = M(ChatRole.User); var last = M(ChatRole.User);
        Assert.Equal([sys, last], ContextBudget.Fit([sys, old, last], 10, Counter));
    }

    [Fact]
    public void Throws_when_system_and_last_message_alone_do_not_fit()
    {
        var sys = M(ChatRole.System, new string('x', 400)); // 104 tokens
        Assert.Throws<ContextBudgetExceededException>(() => ContextBudget.Fit([sys, M(ChatRole.User)], 50, Counter));
    }

    [Fact]
    public void Empty_conversation_returns_empty() =>
        Assert.Empty(ContextBudget.Fit([], 10, Counter));
}
