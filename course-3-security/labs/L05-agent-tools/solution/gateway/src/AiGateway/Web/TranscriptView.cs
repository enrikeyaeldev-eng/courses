using System.Net;
using System.Text;
using AiGateway.Agent;

namespace AiGateway.Web;

// LAB L05b — REFERENCE SOLUTION: encode every untrusted value for the context it lands in (here: HTML).
// In a real app also send a strict Content-Security-Policy header as a second layer.
public static class TranscriptView
{
    public static string Render(ConversationStore.Conversation conversation)
    {
        var sb = new StringBuilder();
        sb.Append("<!doctype html><html><head><meta charset=\"utf-8\"><title>Transcript ")
          .Append(WebUtility.HtmlEncode(conversation.Id)).Append("</title></head><body><h1>Support transcript</h1>");
        foreach (var m in conversation.Messages.Where(m => m.Role is "user" or "assistant" && m.Content.Length > 0))
            sb.Append("<div class=\"msg ").Append(m.Role).Append("\"><b>").Append(m.Role).Append(":</b> ")
              .Append(WebUtility.HtmlEncode(m.Content)).Append("</div>");
        sb.Append("</body></html>");
        return sb.ToString();
    }
}
