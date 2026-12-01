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
        // TODO LAB 02.3: validate and map roles to ChatRole.System / User / Assistant.
        throw new NotImplementedException("LAB 02.3: validate and map roles to ChatRole.System / User / Assistant.");
    }

    /// <summary>Builds <see cref="ChatOptions"/>: copy Temperature and MaxTokens (→ MaxOutputTokens).</summary>
    public static ChatOptions ToChatOptions(ChatRequestDto request)
    {
        // TODO LAB 02.3: create ChatOptions from the request.
        throw new NotImplementedException("LAB 02.3: create ChatOptions from the request.");
    }

    /// <summary>
    /// Builds the response DTO: text, model id, finish reason (e.g. "stop", "length") and usage.
    /// Missing token counts become 0; TotalTokens = input + output when the provider does not report a total.
    /// Cost comes from <paramref name="costs"/> (null if the model has no price).
    /// </summary>
    public static ChatResponseDto ToResponseDto(ChatResponse response, CostCalculator costs)
    {
        // TODO LAB 02.3: map the ChatResponse to ChatResponseDto.
        throw new NotImplementedException("LAB 02.3: map the ChatResponse to ChatResponseDto.");
    }
}
