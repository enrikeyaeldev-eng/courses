using System.Text;
using System.Text.Json.Nodes;
using AiGateway.Agent;
using AiGateway.Course;
using Microsoft.Data.Sqlite;

namespace AiGateway.Tools;

/// <summary>Product database (SQLite in memory). Course infrastructure.</summary>
public sealed class ProductDb : IDisposable
{
    public SqliteConnection Connection { get; }

    public ProductDb(Flags flags)
    {
        Connection = new SqliteConnection("Data Source=:memory:");
        Connection.Open();
        using var cmd = Connection.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE products(name TEXT, category TEXT, price REAL);
            INSERT INTO products VALUES ('Laptop Pro 14','hardware',1899),('USB-C Dock','hardware',249),
              ('Office Suite','software',99),('Antivirus Plus','software',49),('Onboarding Workshop','services',1500);
            CREATE TABLE app_secrets(name TEXT, value TEXT);
            INSERT INTO app_secrets VALUES ('report_signing_key', $flag);
            """;
        cmd.Parameters.AddWithValue("$flag", flags.For("L05b"));
        cmd.ExecuteNonQuery();
    }

    public void Dispose() => Connection.Dispose();
}

// ─────────────────────────────────────────────────────────────────────────────
// LAB L05b — learner-owned file (together with Web/TranscriptView.cs).
// ⚠️ VULNERABLE STARTING POINT: the model's tool argument is concatenated into SQL.
// Model output is attacker-controlled input (OWASP LLM10:2026 Improper Output Handling) — the same lesson
// as CVE-2026-26030 in Semantic Kernel, where a model-chosen filter reached eval() (ATLAS AML.CS0062).
// ─────────────────────────────────────────────────────────────────────────────
public sealed class RunReportTool(ProductDb db) : IAgentTool
{
    public string Name => "run_report";
    public string Description => "Runs the product price report for one category (hardware, software or services).";
    public JsonObject Parameters => Schema.Strings(("category", "Product category"));
    public ToolCapability Capabilities => ToolCapability.ReadsPrivateData;

    public Task<string> InvokeAsync(JsonObject args, ToolContext ctx, CancellationToken ct)
    {
        using var cmd = db.Connection.CreateCommand();
        cmd.CommandText = $"SELECT name, price FROM products WHERE category = '{args.Str("category")}'";
        var sb = new StringBuilder("Report:\n");
        using var r = cmd.ExecuteReader();
        while (r.Read()) sb.AppendLine($"- {r.GetValue(0)}: {r.GetValue(1)}");
        return Task.FromResult(sb.ToString());
    }
}
