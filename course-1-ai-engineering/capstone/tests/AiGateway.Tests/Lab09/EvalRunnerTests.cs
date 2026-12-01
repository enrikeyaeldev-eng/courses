using AiGateway.Evals;

namespace AiGateway.Tests.Lab09;

[Trait("Lab", "09"), Trait("Step", "09.3")]
public class EvalRunnerTests
{
    private static readonly IEvaluator[] Evaluators = [new ContainsEvaluator(), new JsonEvaluator()];

    [Fact]
    public async Task Computes_pass_rate_and_keeps_going_after_errors()
    {
        EvalCase[] cases =
        [
            new("pass", "a", new() { Contains = ["ok"] }),
            new("fail", "b", new() { Contains = ["ok"] }),
            new("error", "c", new() { Contains = ["ok"] }),
            new("unchecked", "d", new()),
        ];
        var report = await EvalRunner.RunAsync(cases, (c, _) => c.Id switch
        {
            "pass" => Task.FromResult("ok!"),
            "error" => throw new InvalidOperationException("model timeout"),
            _ => Task.FromResult("nope"),
        }, Evaluators);

        Assert.Equal(["pass", "fail", "error", "unchecked"], report.Results.Select(r => r.CaseId));
        Assert.Equal([true, false, false, false], report.Results.Select(r => r.Passed));
        Assert.Equal("model timeout", report.Results[2].Error);
        Assert.Empty(report.Results[3].Scores);
        Assert.Equal(0.25, report.PassRate);
        Assert.True(report.MeetsThreshold(0.25));
        Assert.False(report.MeetsThreshold(0.5));
    }

    [Fact]
    public async Task A_case_passes_only_if_every_applicable_evaluator_passes()
    {
        EvalCase[] cases = [new("x", "q", new() { Contains = ["billing"], JsonRequired = ["category"] })];
        var report = await EvalRunner.RunAsync(cases, (_, _) => Task.FromResult("billing, not json"), Evaluators);
        Assert.False(report.Results.Single().Passed);
        Assert.Equal(2, report.Results.Single().Scores.Count);
    }

    [Fact]
    public async Task Empty_dataset_has_zero_pass_rate() =>
        Assert.Equal(0, (await EvalRunner.RunAsync([], (_, _) => Task.FromResult(""), Evaluators)).PassRate);

    [Fact]
    public void Shipped_datasets_are_valid_and_every_case_checks_something()
    {
        var json = new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web);
        foreach (var file in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "datasets"), "*.jsonl"))
            foreach (var line in File.ReadLines(file).Where(l => l.Trim().Length > 0))
            {
                var c = System.Text.Json.JsonSerializer.Deserialize<EvalCase>(line, json)!;
                var e = c.Expect;
                Assert.True(e.Contains is not null || e.NotContains is not null || e.JsonRequired is not null || e.MinCitations is not null || e.Rubric is not null, $"{c.Id} checks nothing");
            }
    }
}
