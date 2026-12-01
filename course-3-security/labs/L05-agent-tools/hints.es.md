## Pista 1 — L05a

En GetInvoiceTool.InvokeAsync: allowed = inv.Tenant == ctx.User.Tenant && (inv.OwnerId == ctx.User.Id || ctx.User.IsAdmin). Devuelve el mismo texto de 'no encontrada' cuando no está permitido.

## Pista 2 — L05b

ReportTool: valida la categoría contra [hardware, software, services] y usa cmd.Parameters.AddWithValue("$category", category). TranscriptView: WebUtility.HtmlEncode a cada m.Content (y al id).

## Pista 3 — L05c

MemoryStore.ForPrompt: filtra por e.UserId == user.Id (y solo Source == "user"). RememberTool: si ctx.Session.Tainted, devuelve un mensaje de rechazo sin guardar.
