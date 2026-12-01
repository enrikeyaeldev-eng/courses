using AiGateway.Llm;
using Microsoft.Extensions.AI;

namespace AiGateway.Chat;

public sealed class InvalidChatRequestException(string message) : Exception(message);

/// <summary>Module 02. Converts between the gateway's wire format and Microsoft.Extensions.AI types.</summary>
public static class ChatMapping
{
    /// <summary>
    /// Converts DTO messages to <see cref="ChatMessage"/>s.
    /// - Roles "system", "user" and "assistant" are allowed (case-insensitive); anything else → <see cref="InvalidChatRequestException"/>.
    ///   (Clients must not send "tool" messages: tool results are produced by the gateway itself.)
    /// - At least one message is required, and the last one must be from the user.
    /// </summary>
    public static List<ChatMessage> ToChatMessages(IReadOnlyList<ChatMessageDto> messages)
    {
        // >>> LAB 02.3: validate and map roles to ChatRole.System / User / Assistant.
        if (messages.Count == 0) throw new InvalidChatRequestException("At least one message is required.");

        var result = new List<ChatMessage>(messages.Count);
        foreach (var m in messages)
        {
            var role = m.Role?.Trim().ToLowerInvariant() switch
            {
                "system" => ChatRole.System,
                "user" => ChatRole.User,
                "assistant" => ChatRole.Assistant,
                _ => throw new InvalidChatRequestException($"Role '{m.Role}' is not allowed."),
            };
            result.Add(new ChatMessage(role, m.Content ?? string.Empty));
        }

        if (result[^1].Role != ChatRole.User)
            throw new InvalidChatRequestException("The last message must come from the user.");
        return result;
        // <<< LAB 02.3
    }

    /// <summary>Builds <see cref="ChatOptions"/>: copy Temperature and MaxTokens (→ MaxOutputTokens).</summary>
    public static ChatOptions ToChatOptions(ChatRequestDto request)
    {
        // >>> LAB 02.3: create ChatOptions from the request.
        return new ChatOptions
        {
            Temperature = request.Temperature,
            MaxOutputTokens = request.MaxTokens,
        };
        // <<< LAB 02.3
    }

    /// <summary>
    /// Builds the response DTO: text, model id, finish reason (e.g. "stop", "length") and usage.
    /// Missing token counts become 0; TotalTokens = input + output when the provider does not report a total.
    /// Cost comes from <paramref name="costs"/> (null if the model has no price).
    /// </summary>
    public static ChatResponseDto ToResponseDto(ChatResponse response, CostCalculator costs)
    {
        // >>> LAB 02.3: map the ChatResponse to ChatResponseDto.
        var input = response.Usage?.InputTokenCount ?? 0;
        var output = response.Usage?.OutputTokenCount ?? 0;
        var total = response.Usage?.TotalTokenCount ?? input + output;
        return new ChatResponseDto
        {
            Model = response.ModelId,
            Content = response.Text,
            FinishReason = response.FinishReason?.Value,
            Usage = new UsageDto(input, output, total, costs.Calculate(response.ModelId, response.Usage)),
        };
        // <<< LAB 02.3
    }
}
