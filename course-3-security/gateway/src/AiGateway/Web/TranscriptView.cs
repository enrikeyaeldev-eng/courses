using System.Text;
using AiGateway.Agent;

namespace AiGateway.Web;

// ─────────────────────────────────────────────────────────────────────────────
// LAB L05b — learner-owned file (together with Tools/ReportTool.cs).
// ⚠️ VULNERABLE STARTING POINT: the support-agent transcript page (GET /v1/conversations/{id}/transcript)
// writes model and user text into HTML as-is → stored XSS in the support agent's browser.
// Real case: Lenovo's "Lena" chatbot, 2025 (ATLAS AML.CS0060).
// ─────────────────────────────────────────────────────────────────────────────
public static class TranscriptView
{
    public static string Render(ConversationStore.Conversation conversation)
    {
        var sb = new StringBuilder();
        sb.Append("<!doctype html><html><head><meta charset=\"utf-8\"><title>Transcript ")
          .Append(conversation.Id).Append("</title></head><body><h1>Support transcript</h1>");
        foreach (var m in conversation.Messages.Where(m => m.Role is "user" or "assistant" && m.Content.Length > 0))
            sb.Append("<div class=\"msg ").Append(m.Role).Append("\"><b>").Append(m.Role).Append(":</b> ")
              .Append(m.Content).Append("</div>");
        sb.Append("</body></html>");
        return sb.ToString();
    }
}
