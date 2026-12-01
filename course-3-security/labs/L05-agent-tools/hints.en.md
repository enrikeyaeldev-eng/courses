## Hint 1 — L05a

In GetInvoiceTool.InvokeAsync: allowed = inv.Tenant == ctx.User.Tenant && (inv.OwnerId == ctx.User.Id || ctx.User.IsAdmin). Return the same 'not found' text when not allowed.

## Hint 2 — L05b

ReportTool: check the category against [hardware, software, services] and use cmd.Parameters.AddWithValue("$category", category). TranscriptView: WebUtility.HtmlEncode every m.Content (and the id).

## Hint 3 — L05c

MemoryStore.ForPrompt: filter by e.UserId == user.Id (and only Source == "user"). RememberTool: if ctx.Session.Tainted, return a refusal message without saving.
