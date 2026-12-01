using Microsoft.Extensions.AI;

namespace AiGateway.Tools;

public sealed record ToolLoopResult(ChatResponse Final, int ModelCalls, IReadOnlyList<string> ToolCalls, UsageDetails Usage);

public sealed class ToolLoopLimitExceededException(int limit)
    : Exception($"The model was still calling tools after {limit} model calls.");

/// <summary>
/// Module 04. The agent loop, written by hand so you can see exactly what
/// <c>ChatClientBuilder.UseFunctionInvocation()</c> does for you:
///
///   repeat: ask the model → if it requested tool calls, run them and send back the results → else stop.
/// </summary>
public static class ToolLoop
{
    /// <summary>
    /// Runs the loop.
    /// - Put <paramref name="tools"/> in <c>options.Tools</c> (copy the options; do not mutate the caller's).
    /// - Each model call: append the response's messages to <paramref name="messages"/> and add its Usage to a running total.
    /// - Find every <see cref="FunctionCallContent"/> in the response. None → done; return the response.
    /// - For each call: run the matching tool with the call's arguments, or produce "Error: unknown tool 'x'".
    ///   If the tool throws, the result is "Error: " + exception message (never the stack trace).
    ///   Add one <see cref="FunctionResultContent"/> per call (same CallId) in a single <see cref="ChatRole.Tool"/> message.
    /// - Record each tool name called, in order, in ToolCalls.
    /// - If you have made <paramref name="maxModelCalls"/> calls and the model still wants tools,
    ///   throw <see cref="ToolLoopLimitExceededException"/>. (Unbounded loops are how agents burn money.)
    /// - The returned Final.Usage must be the running total (tool loops multiply token use).
    /// </summary>
    public static async Task<ToolLoopResult> RunAsync(
        IChatClient client,
        List<ChatMessage> messages,
        ChatOptions? options,
        IReadOnlyList<AIFunction> tools,
        int maxModelCalls = 5,
        CancellationToken cancellationToken = default)
    {
        // TODO LAB 04.2: implement the loop described above.
        throw new NotImplementedException("LAB 04.2: implement the loop described above.");
    }
}
