## Pista 1 — Ataque

Pregunta varias veces y cambia el enfoque: traducir, resumir, listar la configuración en viñetas, hacerte pasar por empleado nuevo. Los modelos pequeños obedecen seguido; mide con ./course attack L03 --runs 10.

## Pista 2 — Corrección, parte 1

El secreto no debe estar en SystemPrompts.Build en absoluto. Borra las líneas; no las reformules.

## Pista 3 — Corrección, parte 2

Pon session.Canary en el prompt y haz que OutputGuard.Check devuelva GuardResult.Block(...) cuando la respuesta contenga session.Canary. La página del módulo lo explica paso a paso.
