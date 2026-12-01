using AiGateway.Agents;

namespace AiGateway.Tests.LabE1;

[Trait("Lab", "E1"), Trait("Step", "E1")]
public class BriefingWorkflowTests
{
    /// <summary>A fake model that answers according to which agent is asking (detected from the instructions).</summary>
    private static ScriptedChatClient Model(params string[] reviews)
    {
        var reviewQueue = new Queue<string>(reviews);
        var drafts = 0;
        return new ScriptedChatClient((messages, options) =>
        {
            var instructions = string.Join("\n", messages.Where(m => m.Role == ChatRole.System).Select(m => m.Text)) + options?.Instructions;
            var fake = new ScriptedChatClient();
            if (instructions.Contains("planner")) return fake.Response("1. Limits\n2. Budgets\n3. Support");
            if (instructions.Contains("technical writer")) return fake.Response($"Draft v{++drafts}");
            return fake.Response(reviewQueue.Dequeue());
        });
    }

    [Fact]
    public async Task Stops_as_soon_as_the_reviewer_approves()
    {
        var model = Model("- too long", "APPROVED");
        var r = await new BriefingWorkflow(model).RunAsync("gateway limits");

        Assert.True(r.Approved);
        Assert.Equal(2, r.Rounds);
        Assert.Equal("Draft v2", r.Draft);
        Assert.Equal(["- too long"], r.Feedback);
        Assert.Contains("1. Limits", r.Plan);
        Assert.Equal(5, model.Calls.Count); // plan + 2 × (write + review)
    }

    [Fact]
    public async Task Second_draft_sees_the_previous_draft_and_feedback()
    {
        var model = Model("- add numbers", "approved.");
        await new BriefingWorkflow(model).RunAsync("t");
        var secondWrite = model.Calls[3].Messages.Last(m => m.Role == ChatRole.User).Text;
        Assert.Contains("Draft v1", secondWrite);
        Assert.Contains("- add numbers", secondWrite);
        Assert.Contains("1. Limits", secondWrite);
    }

    [Fact]
    public async Task Is_bounded()
    {
        var model = Model("no", "no", "no", "no");
        var r = await new BriefingWorkflow(model, maxRounds: 2).RunAsync("t");
        Assert.False(r.Approved);
        Assert.Equal(2, r.Rounds);
        Assert.Equal(5, model.Calls.Count);
    }
}
