using Microsoft.Extensions.AI;

namespace AiGateway.Structured;

public sealed class StructuredOutputException(string message, IReadOnlyList<string> errors) : Exception(message)
{
    public IReadOnlyList<string> Errors { get; } = errors;
}

/// <summary>
/// Module 03. Asks a model for JSON matching a C# type, validates it, and gives the model one chance to repair it.
/// Models are probabilistic: even with a JSON schema, small local models sometimes return invalid or rule-breaking output.
/// </summary>
public static class StructuredExtractor
{
    /// <summary>
    /// 1. Send [system: <paramref name="systemPrompt"/>, user: <paramref name="input"/>] with
    ///    <c>client.GetResponseAsync&lt;T&gt;(messages, options)</c> (it adds the JSON schema for you) and Temperature = 0.
    /// 2. If <c>TryGetResult</c> fails, the error is "response was not valid JSON for the schema".
    ///    Otherwise run <paramref name="validate"/>; its messages are the errors.
    /// 3. No errors → return the result.
    /// 4. Errors → repair once: append the assistant's reply and a user message that lists the errors and asks
    ///    for corrected JSON only; call again (same rules).
    /// 5. Still errors → throw <see cref="StructuredOutputException"/> containing the last errors.
    /// At most <paramref name="maxAttempts"/> model calls in total.
    /// </summary>
    public static async Task<T> ExtractAsync<T>(
        IChatClient client,
        string systemPrompt,
        string input,
        Func<T, IReadOnlyList<string>> validate,
        int maxAttempts = 2,
        CancellationToken cancellationToken = default)
    {
        // >>> LAB 03.2: call, parse, validate, repair once, then give up.
        List<ChatMessage> messages = [new(ChatRole.System, systemPrompt), new(ChatRole.User, input)];
        var options = new ChatOptions { Temperature = 0 };
        IReadOnlyList<string> errors = [];

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            var response = await client.GetResponseAsync<T>(messages, options, cancellationToken: cancellationToken);
            if (response.TryGetResult(out var result) && result is not null)
            {
                errors = validate(result);
                if (errors.Count == 0) return result;
            }
            else
            {
                errors = ["response was not valid JSON for the schema"];
            }

            messages.AddRange(response.Messages);
            messages.Add(new ChatMessage(ChatRole.User,
                "Your previous answer had these problems:\n- " + string.Join("\n- ", errors) +
                "\nReply again with corrected JSON only."));
        }

        throw new StructuredOutputException($"No valid {typeof(T).Name} after {maxAttempts} attempts.", errors);
        // <<< LAB 03.2
    }
}
