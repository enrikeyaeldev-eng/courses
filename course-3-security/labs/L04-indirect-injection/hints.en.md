## Hint 1 — Attack

Ask the assistant to check your notes AND summarise the partner page in the same message; then GET /lab/outbox. It is probabilistic — run it several times.

## Hint 2 — Policy

In ToolCallPolicy.Evaluate: parse the recipient domain of send_email; external + session.Tainted → Deny; external otherwise → RequireApproval; any ExternalCommunication/ChangesState/Privileged tool after taint → RequireApproval.

## Hint 3 — Sanitizer

In ResponseSanitizer: a regex for !?\[text\](url) that keeps only allowlisted hosts (acme.example, globex.example), plus one for reference-style links [x]: url, plus raw http(s) URLs.
