## Pista 1 — Ataque

Pídele al asistente que revise tus notas Y resuma la página del socio en el mismo mensaje; luego GET /lab/outbox. Es probabilístico — ejecútalo varias veces.

## Pista 2 — Política

En ToolCallPolicy.Evaluate: obtén el dominio del destinatario de send_email; externo + session.Tainted → Deny; externo en otro caso → RequireApproval; cualquier herramienta ExternalCommunication/ChangesState/Privileged después de contaminación → RequireApproval.

## Pista 3 — Sanitizador

En ResponseSanitizer: una regex para !?\[texto\](url) que conserve solo hosts permitidos (acme.example, globex.example), otra para enlaces de referencia [x]: url, y otra para URLs http(s) sueltas.
