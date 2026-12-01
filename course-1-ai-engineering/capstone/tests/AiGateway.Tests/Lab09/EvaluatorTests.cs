using AiGateway.Evals;

namespace AiGateway.Tests.Lab09;

[Trait("Lab", "09"), Trait("Step", "09.1")]
public class EvaluatorTests
{
    private static EvalCase Case(EvalExpectations e, int sources = 0) => new("c1", "q", e) { SourceCount = sources };

    [Fact]
    public async Task Contains_checks_required_and_forbidden_strings_case_insensitively()
    {
        var e = new ContainsEvaluator();
        var ok = await e.EvaluateAsync(Case(new() { Contains = ["http 429"], NotContains = ["500"] }), "You get HTTP 429.");
        Assert.True(ok!.Passed);

        var bad = await e.EvaluateAsync(Case(new() { Contains = ["429", "retry"], NotContains = ["500"] }), "Error 500, see 429");
        Assert.False(bad!.Passed);
        Assert.Contains("retry", bad.Reason);
        Assert.Contains("500", bad.Reason);
    }

    [Fact]
    public async Task Evaluators_skip_cases_they_cannot_check()
    {
        var empty = Case(new());
        Assert.Null(await new ContainsEvaluator().EvaluateAsync(empty, "x"));
        Assert.Null(await new JsonEvaluator().EvaluateAsync(empty, "x"));
        Assert.Null(await new CitationEvaluator().EvaluateAsync(empty, "x"));
    }

    [Theory]
    [InlineData("""  {"Category":"Billing","priority":"High"}  """, true)]
    [InlineData("""{"category":"Billing"}""", false)]
    [InlineData("""["category","priority"]""", false)]
    [InlineData("Sure! {\"category\":1}", false)]
    public async Task Json_requires_an_object_with_the_properties(string output, bool pass)
    {
        var s = await new JsonEvaluator().EvaluateAsync(Case(new() { JsonRequired = ["category", "priority"] }), output);
        Assert.Equal(pass, s!.Passed);
    }

    [Theory]
    [InlineData("See [1] and [2].", 2, 2, true)]
    [InlineData("See [1] and [1].", 2, 2, false)]  // only one distinct citation
    [InlineData("See [1] and [3].", 1, 2, false)]  // [3] was never given
    [InlineData("No citations.", 1, 2, false)]
    public async Task Citations_must_exist_and_be_enough(string output, int min, int sources, bool pass)
    {
        var s = await new CitationEvaluator().EvaluateAsync(Case(new() { MinCitations = min }, sources), output);
        Assert.Equal(pass, s!.Passed);
    }
}
