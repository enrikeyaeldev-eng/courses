using AiGateway.Configuration;
using Microsoft.Extensions.AI;

namespace AiGateway.Observability;

/// <summary>
/// Carries the calling client's id through the chat pipeline inside <see cref="ChatOptions.AdditionalProperties"/>,
/// so middleware (cache, usage tracking) knows who the request is for.
/// </summary>
public static class ClientContext
{
    public const string ClientIdProperty = "gateway.client_id";
    public const string HttpItemKey = "gateway.client";

    public static ChatOptions WithClient(this ChatOptions options, string clientId)
    {
        options.AdditionalProperties ??= [];
        options.AdditionalProperties[ClientIdProperty] = clientId;
        return options;
    }

    public static string GetClientId(ChatOptions? options) =>
        options?.AdditionalProperties?.TryGetValue(ClientIdProperty, out var v) == true && v is string s ? s : "unknown";

    public static ClientOptions? GetClient(this HttpContext context) =>
        context.Items.TryGetValue(HttpItemKey, out var c) ? c as ClientOptions : null;
}
