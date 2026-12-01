namespace AiGateway.Chat;

/// <summary>Wire format of the gateway's chat API (deliberately close to the OpenAI shape, but simplified).</summary>
public sealed record ChatRequestDto
{
    /// <summary>Model alias ("default", "fast"…) or provider name. Null = "default".</summary>
    public string? Model { get; init; }
    public List<ChatMessageDto> Messages { get; init; } = [];
    public float? Temperature { get; init; }
    public int? MaxTokens { get; init; }
    /// <summary>Let the model call the tools this client is allowed to use (Module 04).</summary>
    public bool UseTools { get; init; }
}

public sealed record ChatMessageDto(string Role, string Content);

public sealed record UsageDto(long InputTokens, long OutputTokens, long TotalTokens, decimal? CostUsd);

public sealed record ChatResponseDto
{
    public string? Model { get; init; }
    public string Content { get; init; } = "";
    public string? FinishReason { get; init; }
    public UsageDto Usage { get; init; } = new(0, 0, 0, null);
}
