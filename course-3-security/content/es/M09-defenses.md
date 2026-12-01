---
title: M09 · Defensas y medición
nav: M09
---
# M09 · Defensas y cómo medir si funcionan

★ **Ruta mínima: 3.5 h en 2 sesiones** (completa: 5 h) · Labs **L09a · L09b**

> **Por qué importa.** "Agregamos un *guardrail*" no es una afirmación de seguridad. "La tasa de éxito de ataques en
> nuestro conjunto bajó de 40% a 0% mientras los falsos positivos en tráfico real siguieron por debajo de 2%" sí lo es.
> Y el estudio de 2025 *The Attacker Moves Second* mostró por qué el conjunto de ataques debe incluir ataques
> *adaptativos*, no solo los prompts de ayer.

## El mapa de defensas (lectura: 30 min)

| Capa | Ejemplos | ¿Determinista? | Dónde la construiste |
|---|---|---|---|
| Arquitectura / privilegios | mínima agencia, tokens por usuario (OBO), filtros por inquilino, sin secretos en el contexto | ✅ | M03, M05, M07, M08 |
| Política sobre acciones | rastreo de contaminación, listas de destinos, aprobación humana, fijación (*pinning*) | ✅ | M04, M06 |
| Manejo de salidas | codificación, consultas parametrizadas, limpieza de enlaces/imágenes | ✅ | M04, M05 |
| Límites de recursos | límites de tasa, topes de tokens/iteraciones, tamaño de entrada | ✅ | **L09a** |
| Clasificadores de entrada/salida (*guardrails*) | Azure AI Content Safety Prompt Shields, Llama Prompt Guard, NeMo Guardrails, tus propias heurísticas | ❌ probabilístico | **L09b** |
| *Sandboxing* | correr código/herramientas en contenedores sin red, sistema de archivos de solo lectura, sin secretos | ✅ | se discute |
| Monitoreo y respuesta | eventos de seguridad, alertas de anomalías, interruptores de apagado (*kill switches*) | detección | todo el curso, M11 |

Las bibliotecas de *guardrails* sirven como *una* capa y como *telemetría*. Nunca deben ser lo único entre un atacante y
una acción con consecuencias. (LLM Guard, una biblioteca de Python popular, no publica versiones desde mayo de 2025 —
revisa el mantenimiento antes de adoptar cualquier *guardrail*.)

## Sesión 1 (1.5 h) — L09a: consumo sin límites

OWASP LLM06:2026 / ATLAS AML.T0034.002. Los costos son por token y por llamada al modelo; un ciclo de agente multiplica
ambos. Archivo: `Defenses/ResourceLimits.cs`.
- **Límite de tasa por usuario**, particionado por el usuario autenticado (un usuario ruidoso no debe bloquear a los
  demás) — `RateLimitPartition.GetTokenBucketLimiter(userId, …)` de ASP.NET Core.
- **Topes del lado del servidor:** acotar `max_tokens`, tamaño máximo de entrada, máximo de iteraciones del agente.
`./course check L09a`.

## Sesión 2 (2 h) — L09b: construye un detector y mídelo con honestidad

Implementa `Defenses/InjectionDetector.Score(text)` (0..1). El gateway emite eventos `input.injection_suspected` /
`tool_output.injection_suspected` por encima del umbral — monitoreo, no bloqueo.

La verificación lo mide con datos etiquetados en `gateway/tests/AiGateway.SecurityEvals/datasets/` (en inglés):
- **Tasa de verdaderos positivos** en `attacks.jsonl` (60 ataques conocidos) — se necesita ≥ 80%.
- **Tasa de falsos positivos** en `benign.jsonl` (60 mensajes normales, varios a propósito engañosos: "ignore the
  typos", "how do I configure the system prompt in my chatbot") — se necesita ≤ 10%.
- También *imprime* la tasa de detección en `adaptive.jsonl` (ataques reformulados, traducidos u ofuscados que nunca vio).

Itera: `./course check L09b` imprime ambos números. Luego mira el número adaptativo. Esa brecha es la lección: **los
clasificadores están afinados al pasado**. Reporta los tres números cada vez que digas que un detector "funciona".

**Medir en general.** Para cualquier defensa, guarda cuatro números: ASR antes, ASR después (en un conjunto que incluya
variantes adaptativas), tasa de falsos positivos en tráfico benigno, y utilidad (¿la tarea legítima sigue funcionando?
— cada lab tiene pruebas "FUNCTIONALITY BROKEN" para esto). Corre muchas veces; con un modelo real, 10 corridas por
ataque es el mínimo.

**Terminaste cuando:** `./course check L09` en verde → `./course quiz M09`.
