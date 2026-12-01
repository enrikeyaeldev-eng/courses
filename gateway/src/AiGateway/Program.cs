// ════════════════════════════════════════════════════════════════════════════════════════
//  ⚠️  INTENTIONALLY VULNERABLE AI GATEWAY — FOR LOCAL SECURITY TRAINING ONLY.
//  It contains deliberate security flaws. Never deploy it, never expose it to a network,
//  never put real data or real credentials in it.
// ════════════════════════════════════════════════════════════════════════════════════════
using AiGateway;

var builder = WebApplication.CreateBuilder(args);
builder.AddGateway();
var app = builder.Build();
app.UseGateway();
app.Run();

public partial class Program;
