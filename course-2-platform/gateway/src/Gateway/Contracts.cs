namespace Gateway;

// OpenAI-compatible subset. JSON uses snake_case (configured in Program.cs).

public sealed record ChatMessage(string Role, string Content);

public sealed record ChatCompletionRequest
{
    public string? Model { get; init; }
    public List<ChatMessage> Messages { get; init; } = [];
    public bool Stream { get; init; }
}

public sealed record Usage(int PromptTokens, int CompletionTokens)
{
    public int TotalTokens => PromptTokens + CompletionTokens;
}

public sealed record ChatChoice(int Index, ChatMessage Message, string FinishReason);

public sealed record ChatCompletionResponse(
    string Id, string Object, long Created, string Model, List<ChatChoice> Choices, Usage Usage);

public sealed record ChatDelta(string? Content);

public sealed record ChatChunkChoice(int Index, ChatDelta Delta, string? FinishReason);

public sealed record ChatCompletionChunk(
    string Id, string Object, long Created, string Model, List<ChatChunkChoice> Choices, Usage? Usage);

public sealed record RagDocument(string Id, string Text);

public sealed record RagUpsertRequest(List<RagDocument> Documents);

public sealed record RagQueryRequest(string Query, int TopK = 3);

public sealed record RagMatch(string Id, string Text, double Score);

public sealed record RagQueryResponse(List<RagMatch> Matches, string Answer, Usage Usage);

/// <summary>Result of a non-streaming model call.</summary>
public sealed record ModelResult(string Text, Usage Usage);
