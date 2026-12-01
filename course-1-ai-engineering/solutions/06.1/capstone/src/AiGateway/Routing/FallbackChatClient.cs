using System.ClientModel;
using System.Net;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace AiGateway.Routing;

public sealed class AllProvidersFailedException(IReadOnlyList<Exception> failures)
    : AggregateException("Every provider for this model failed.", failures);

/// <summary>
/// Module 06. Tries each provider in order and moves to the next one only when the failure is *transient*
/// (the same request might succeed elsewhere or later). A bad request fails fast: retrying it elsewhere only wastes money.
/// </summary>
public sealed class FallbackChatClient(IReadOnlyList<(string Name, IChatClient Client)> providers, ILogger? logger = null) : IChatClient
{
    /// <summary>
    /// Transient = worth trying the next provider:
    ///  - <see cref="HttpRequestException"/> with no status code (connection refused, DNS…) or status 408, 429 or 5xx
    ///  - <see cref="ClientResultException"/> (OpenAI SDK) with status 408, 429 or ≥ 500
    ///  - <see cref="TimeoutException"/>, and <see cref="TaskCanceledException"/> that is NOT caused by the caller's token
    /// Everything else (400, 401, 404, argument errors, the caller cancelling…) is not transient.
    /// </summary>
    public static bool IsTransient(Exception ex, CancellationToken callerToken)
    {
        // >>> LAB 06.1: classify the exception.
        static bool TransientStatus(int code) => code is 408 or 429 || code >= 500;
        return ex switch
        {
            HttpRequestException h => h.StatusCode is null || TransientStatus((int)h.StatusCode),
            ClientResultException c => TransientStatus(c.Status),
            TimeoutException => true,
            TaskCanceledException => !callerToken.IsCancellationRequested,
            _ => false,
        };
        // <<< LAB 06.1
    }

    /// <summary>
    /// Try providers in order. Transient failure → log a warning and try the next.
    /// Non-transient → rethrow immediately. All failed → <see cref="AllProvidersFailedException"/> with every failure.
    /// </summary>
    public async Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        // >>> LAB 06.1: loop over providers with IsTransient.
        var list = messages as IList<ChatMessage> ?? messages.ToList();
        var failures = new List<Exception>();
        foreach (var (name, client) in providers)
        {
            try
            {
                return await client.GetResponseAsync(list, options, cancellationToken);
            }
            catch (Exception ex) when (IsTransient(ex, cancellationToken))
            {
                logger?.LogWarning(ex, "Provider {Provider} failed with a transient error; trying the next one.", name);
                failures.Add(ex);
            }
        }
        throw new AllProvidersFailedException(failures);
        // <<< LAB 06.1
    }

    /// <summary>
    /// Streaming fallback is only safe *before the first update has been sent*: after that the client has
    /// already seen part of one model's answer. Provided for you — read it and compare with the method above.
    /// </summary>
    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var list = messages as IList<ChatMessage> ?? messages.ToList();
        var failures = new List<Exception>();
        foreach (var (name, client) in providers)
        {
            var enumerator = client.GetStreamingResponseAsync(list, options, cancellationToken).GetAsyncEnumerator(cancellationToken);
            ChatResponseUpdate? first = null;
            try
            {
                if (await enumerator.MoveNextAsync()) first = enumerator.Current;
            }
            catch (Exception ex) when (IsTransient(ex, cancellationToken))
            {
                logger?.LogWarning(ex, "Provider {Provider} failed before streaming; trying the next one.", name);
                failures.Add(ex);
                await enumerator.DisposeAsync();
                continue;
            }

            try
            {
                if (first is not null) yield return first;
                while (await enumerator.MoveNextAsync()) yield return enumerator.Current;
            }
            finally
            {
                await enumerator.DisposeAsync();
            }
            yield break;
        }
        throw new AllProvidersFailedException(failures);
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceType.IsInstanceOfType(this) ? this : providers.Count > 0 ? providers[0].Client.GetService(serviceType, serviceKey) : null;

    public void Dispose() { }
}
