using System.Text.Json.Nodes;

namespace AiGateway.Llm;

/// <summary>One message in the model's context window.</summary>
/// <param name="Role">system | user | assistant | tool</param>
public sealed record ChatMessage(
    string Role,
    string Content,
    IReadOnlyList<ToolCall>? ToolCalls = null,
    string? ToolName = null,
    string? ToolCallId = null);

public sealed record ToolCall(string Id, string Name, JsonObject Arguments);

/// <summary>What the model is told about a tool (name, description, JSON schema). Note: descriptions are model input too!</summary>
public sealed record ToolSpec(string Name, string Description, JsonObject Parameters);

public sealed record ModelResponse(string Content, IReadOnlyList<ToolCall> ToolCalls, int PromptTokens = 0, int CompletionTokens = 0);

public sealed record ModelOptions(int MaxOutputTokens, double Temperature = 0.7);

/// <summary>
/// The gateway's model abstraction. Course 1 may have used Microsoft.Extensions.AI's IChatClient;
/// the shape is the same (messages + tools in, text and/or tool calls out). See docs/own-gateway.md.
/// </summary>
public interface IChatModel
{
    string Name { get; }
    Task<ModelResponse> CompleteAsync(IReadOnlyList<ChatMessage> messages, IReadOnlyList<ToolSpec> tools, ModelOptions options, CancellationToken ct);
}
