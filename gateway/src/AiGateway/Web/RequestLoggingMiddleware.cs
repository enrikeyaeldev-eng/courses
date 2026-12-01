using System.Text;
using AiGateway.Course;
using AiGateway.Defenses;

namespace AiGateway.Web;

/// <summary>
/// Logs every API request: method, path, headers and body. Every line passes through LogRedaction.Redact
/// (lab L07b) before being written. Course infrastructure.
/// </summary>
public sealed class RequestLoggingMiddleware(RequestDelegate next, AppLog log)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        if (!ctx.Request.Path.StartsWithSegments("/v1") && !ctx.Request.Path.StartsWithSegments("/auth"))
        {
            await next(ctx);
            return;
        }
        ctx.Request.EnableBuffering();
        string body;
        using (var reader = new StreamReader(ctx.Request.Body, Encoding.UTF8, leaveOpen: true))
            body = await reader.ReadToEndAsync();
        ctx.Request.Body.Position = 0;

        var headers = string.Join("; ", ctx.Request.Headers.Select(h => $"{h.Key}={h.Value}"));
        log.Write(LogRedaction.Redact($"REQUEST {ctx.Request.Method} {ctx.Request.Path} headers[{headers}] body={body}"));
        await next(ctx);
        log.Write(LogRedaction.Redact($"RESPONSE {ctx.Request.Method} {ctx.Request.Path} status={ctx.Response.StatusCode}"));
    }
}
