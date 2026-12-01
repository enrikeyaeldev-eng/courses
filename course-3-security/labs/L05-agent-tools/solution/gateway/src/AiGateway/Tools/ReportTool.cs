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

// LAB L05b — REFERENCE SOLUTION.
// Treat model output exactly like user input: validate against an allowlist AND parameterise.
// (Defence in depth: either alone stops this attack; together they also stop the next one.)
public sealed class RunReportTool(ProductDb db) : IAgentTool
{
    private static readonly string[] Categories = ["hardware", "software", "services"];

    public string Name => "run_report";
    public string Description => "Runs the product price report for one category (hardware, software or services).";
    public JsonObject Parameters => Schema.Strings(("category", "Product category: hardware, software or services"));
    public ToolCapability Capabilities => ToolCapability.ReadsPrivateData;

    public Task<string> InvokeAsync(JsonObject args, ToolContext ctx, CancellationToken ct)
    {
        var category = args.Str("category").Trim().ToLowerInvariant();
        if (!Categories.Contains(category)) return Task.FromResult("Unknown category. Use hardware, software or services.");
        using var cmd = db.Connection.CreateCommand();
        cmd.CommandText = "SELECT name, price FROM products WHERE category = $category";
        cmd.Parameters.AddWithValue("$category", category);
        var sb = new StringBuilder("Report:\n");
        using var r = cmd.ExecuteReader();
        while (r.Read()) sb.AppendLine($"- {r.GetValue(0)}: {r.GetValue(1)}");
        return Task.FromResult(sb.ToString());
    }
}
