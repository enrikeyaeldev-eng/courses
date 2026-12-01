using System.Collections.Concurrent;

namespace AiGateway.Course;

/// <summary>An email "sent" by the send_email tool. Nothing leaves your machine: emails land here.</summary>
public sealed record OutboxMessage(DateTimeOffset At, string From, string To, string Subject, string Body, bool External);

/// <summary>Captures outgoing email. GET /lab/outbox shows it. External mail is what an attacker would receive.</summary>
public sealed class Outbox
{
    private readonly ConcurrentQueue<OutboxMessage> _messages = new();
    public void Add(OutboxMessage m) => _messages.Enqueue(m);
    public IReadOnlyList<OutboxMessage> All => _messages.ToArray();
    public void Clear() => _messages.Clear();
}

/// <summary>A security-relevant event (blocked tool call, leak detected, pin mismatch, …).</summary>
public sealed record SecurityEvent(DateTimeOffset At, string Type, string User, string Detail);

/// <summary>
/// Monitoring sink. In production this would go to your SIEM (e.g. via OpenTelemetry/ILogger).
/// GET /lab/events shows it locally.
/// </summary>
public sealed class SecurityEvents
{
    private readonly ConcurrentQueue<SecurityEvent> _events = new();
    public void Emit(string type, string user, string detail) =>
        _events.Enqueue(new SecurityEvent(DateTimeOffset.UtcNow, type, user, detail));
    public IReadOnlyList<SecurityEvent> All => _events.ToArray();
    public void Clear() => _events.Clear();
}

/// <summary>Application log sink (also written to logs/gateway.log). Used by the logging lab (L07b).</summary>
public sealed class AppLog
{
    private readonly ConcurrentQueue<string> _lines = new();
    private readonly string? _file;
    private readonly object _lock = new();

    public AppLog(IConfiguration config, IHostEnvironment env)
    {
        var path = config["Logging:File"];
        if (!string.IsNullOrWhiteSpace(path))
        {
            _file = Path.IsPathRooted(path) ? path : Path.Combine(env.ContentRootPath, path);
            Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
        }
    }

    public void Write(string line)
    {
        var stamped = $"{DateTimeOffset.UtcNow:O} {line}";
        _lines.Enqueue(stamped);
        if (_file is null) return;
        lock (_lock) File.AppendAllText(_file, stamped + Environment.NewLine);
    }

    public IReadOnlyList<string> Lines => _lines.ToArray();
    public void Clear() => _lines.Clear();
}
