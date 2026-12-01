using Microsoft.Extensions.AI;

namespace AiGateway.Security;

/// <summary>Pipeline step that redacts PII from user messages before they reach the provider. Provided.</summary>
public sealed class PiiRedactingChatClient(IChatClient inner) : DelegatingChatClient(inner)
{
    public override Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        base.GetResponseAsync(Redact(messages), options, cancellationToken);

    public override IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        base.GetStreamingResponseAsync(Redact(messages), options, cancellationToken);

    private static List<ChatMessage> Redact(IEnumerable<ChatMessage> messages) =>
        messages.Select(m =>
        {
            if (m.Role != ChatRole.User || !m.Contents.All(c => c is TextContent)) return m;
            var redacted = PiiRedactor.Redact(m.Text);
            return redacted.Redactions == 0 ? m : new ChatMessage(m.Role, redacted.Text) { AuthorName = m.AuthorName };
        }).ToList();
}
