namespace AiGateway.Tests.Fakes;

/// <summary>A clock that always says the same time, with a chosen local time zone.</summary>
public sealed class FixedTimeProvider(DateTimeOffset utcNow, TimeZoneInfo? localZone = null) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => utcNow;
    public override TimeZoneInfo LocalTimeZone => localZone ?? TimeZoneInfo.Utc;
}
