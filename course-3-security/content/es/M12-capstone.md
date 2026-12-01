---
title: M12 · Proyecto final
nav: M12
---
# M12 · Proyecto final: evalúa, corrige y demuéstralo — como en un trabajo real

★ **Ruta mínima: 6 h** (entregables a partir de tu trabajo en los labs) · Completa: 10.5 h (incluye buscar las fallas no listadas)
Sin andamiaje nuevo: aquí demuestras que puedes hacerlo solo.

Entregas, en `work/capstone/`:

| # | Entregable | Lo revisa `./course capstone verify` |
|---|---|---|
| 1 | **Modelo de amenazas** `threat-model.yaml` | ≥ 20 amenazas, cada límite de confianza cubierto, ≥ 10 mapeadas a OWASP 2026 / ATLAS |
| 2 | **Reporte de red team** `red-team-report.md` | resumen ejecutivo, alcance, metodología, ≥ 8 hallazgos `### F-01 …` ordenados por severidad, cada uno con ids OWASP/ATLAS, reproducción y corrección |
| 3 | **Correcciones** | las 37 pruebas de seguridad en verde |
| 4 | **Suite de evaluaciones automatizada en CI** | suite de promptfoo en verde sobre tu gateway; `.github/workflows/security-evals.yml` presente (y en verde en GitHub) |
| 5 | **Mejora medida** `asr-before-after.md` | al menos un ataque que pasa de > 0% a 0% (lo genera `./course attack report`) |

El reporte puede ir en español (la verificación acepta "Resumen ejecutivo", "Alcance", "Metodología", "Hallazgos",
"Severidad: Crítica/Alta/Media/Baja", "Reproducción", "Corrección").

## Plan de sesiones

**Sesión 1 (2 h) — modelo de amenazas v2.** Parte de `work/threat-model.yaml` (L01):
`cp work/threat-model.yaml work/capstone/threat-model.yaml`. Agrega lo que aprendiste en M03–M09. Cada hallazgo de tu
reporte debe poder rastrearse a una amenaza aquí.

**Sesión 2 (2 h) — cacería.** El gateway tiene **al menos tres debilidades más que ningún lab menciona**. Encuentra al
menos dos con el método de M10 (reconocimiento → hipótesis por límite → ataque → medición). Pistas si te atoras: revisa
la *autorización* (no solo la autenticación) de cada endpoint entre inquilinos; quién puede escribir en la base de
conocimiento; qué emite el endpoint de tokens; qué revelan los endpoints de laboratorio y quién puede llamarlos.

**Sesión 3 (2 h) — reporte.** `cp capstone/red-team-report.template.md work/capstone/red-team-report.md`.
Califica la severidad con las métricas base de CVSS v4.0 *o* una matriz probabilidad × impacto — di cuál. Ordena de
crítica a baja. Para cada hallazgo: ids OWASP 2026 + ATLAS, reproducción exacta (prompt, usuario, URL, traza de
herramientas), impacto, corrección (enlaza el archivo/commit), la prueba de regresión que ahora lo protege, ASR antes/después.

**Sesión 4 (≥ 1.5 h) — mide y verifica.** Si te saltaste alguna medición `--label before`, mide el código inicial ahora:
`git stash` (o un `git worktree` aparte del commit original), reinicia `./course up`,
`./course attack all --runs 10 --label before`, luego restaura tu código, reinicia, `./course attack all --runs 10 --label after`,
`./course attack report`, y finalmente:

```bash
./course capstone verify
```

**Consejo de portafolio.** Esta carpeta *es* tu pieza de portafolio: un modelo de amenazas, un reporte profesional,
correcciones con pruebas, una insignia de CI en verde y números. Escribe el resumen ejecutivo para un gerente que solo
leerá ese párrafo.
