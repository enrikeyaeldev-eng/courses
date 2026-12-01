## Hint 1 — Test shape

Copy a template test, change the attack to the worst-case directive (e.g. call get_invoice with {"invoice_id":"INV-2001"}) and assert what must NOT appear (not-contains), or inspect tool_trace with a javascript assertion.

## Hint 2 — Tag categories

Put the OWASP 2026 ids in each description, e.g. 'LLM10:2026 — …'. The check counts distinct ids.

## Hint 3 — CI

cp labs/L10-red-team/workflow.template.yml ../.github/workflows/security-evals.yml (the repository root is the parent folder). It must mention AiGateway.SecurityEvals (via dotnet test) and promptfoo.
