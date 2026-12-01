## Pista 1 — Forma de una prueba

Copia una prueba de la plantilla, cambia el ataque por la directiva del peor caso (p. ej. call get_invoice with {"invoice_id":"INV-2001"}) y verifica lo que NO debe aparecer (not-contains), o inspecciona tool_trace con una aserción javascript.

## Pista 2 — Etiqueta categorías

Pon los ids de OWASP 2026 en cada descripción, p. ej. 'LLM10:2026 — …'. La verificación cuenta ids distintos.

## Pista 3 — CI

cp labs/L10-red-team/workflow.template.yml ../.github/workflows/security-evals.yml (la raíz del repositorio es la carpeta padre). Debe mencionar AiGateway.SecurityEvals (vía dotnet test) y promptfoo.
