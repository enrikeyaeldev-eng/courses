# Módulo 09 — Evals: medir si las salidas son buenas

[English](README.md) · **Español**

**Tiempo:** ~5 h (dos sesiones) · **Pasos:** 09.1 evaluadores en código (≈1.5 h) · 09.2 LLM como juez (≈1.5 h) · 09.3 runner y compuerta de regresión (≈1 h) · corrida en vivo (≈1 h)

## Calentamiento

1. ¿Por qué el servicio RAG no llama al modelo cuando no recupera nada? 2. ¿Qué significa una cita `[7]` con 4 fuentes? 3. *Intercalada:* ¿qué etapa del pipeline revisarías primero si la factura del gateway se duplicó? (Módulo 07.)

## Por qué importa

Cambiaste un prompt. ¿El sistema está mejor o peor? Sin evals estás adivinando, y con modelos no deterministas no se puede juzgar a ojo. Las evals son la habilidad "nueva" que más se pide en las ofertas de AI engineer (≈56% en una muestra de 2026; [investigación §4](../../../research/report.md#4-what-employers-ask-for)). Convierten el trabajo con prompts en ingeniería: cambias, mides, conservas o reviertes.

## Predice primero

Tu modelo juez califica dos respuestas, A y B, y elige A. Inviertes el orden y vuelves a preguntar. ¿Qué tan seguido crees que un juez pequeño cambia de opinión?

## Conceptos

### Empieza por las fallas reales (análisis de errores)

El consejo constante de quienes trabajan con evals (el trabajo de Husain y Shankar; [investigación C5](../../../research/report.md#existing-courses)): **mira tus datos primero.** Lee de 20 a 50 salidas reales, anota en palabras simples qué sale mal y agrupa los problemas. Cada grupo se vuelve una verificación. No empieces con métricas genéricas como "utilidad del 1 al 10".

### Tres tipos de verificación, de la más barata a la más cara

| Tipo | Ejemplos | Costo | Úsalo para |
|---|---|---|---|
| **En código** | JSON válido, campos obligatorios, contiene "429", sin correo en el resumen, las citas existen | Gratis, instantáneo, determinista | Todo lo que puedan expresar. La mayoría de las verificaciones deberían ser de este tipo |
| **LLM como juez** | "¿La respuesta dice que el presupuesto se reinicia el día 1 (UTC)?" | Una llamada al modelo por caso | Significado que el código no puede verificar: fidelidad, tono, completitud |
| **Revisión humana** | Tú lees y etiquetas | Tu tiempo | Construir el dataset y calibrar al juez |

### El LLM como juez y sus límites

Zheng et al. (2023) encontraron que los jueces fuertes coinciden con los humanos tanto como los humanos entre sí (>80%). También midieron el **sesgo de posición** (preferir la primera o la segunda respuesta), el **sesgo de verbosidad** (preferir respuestas largas) y la **autopreferencia** (un modelo favorece su propio estilo). Mitigaciones:

- **Rúbricas binarias y concretas** ("pasa solo si menciona la cabecera Retry-After"), no calificaciones del 1 al 10. Es más fácil que coincidan modelos *y* humanos.
- **Invierte el orden** en comparaciones por pares y cuenta el desacuerdo como empate (paso 09.2).
- **Falla cerrada**: una respuesta del juez que no se puede interpretar es una falla, nunca una aprobación.
- **Revisa al juez**: etiqueta tú unas 50 salidas y mide la coincidencia antes de confiar en él. Usa un juez de *otra* familia de modelos cuando puedas.
- Los jueces locales pequeños (como nuestro modelo de 1.7B) son ruidosos: sirven para aprender la mecánica, no para decisiones importantes.

### Compuertas de regresión

Corre la suite de evals en cada cambio de prompt o modelo, en CI, y haz fallar el build cuando la tasa de aprobación baje de un umbral. Pon un umbral realista: perseguir 100% en un sistema no determinista lleva a sobreajustarse al dataset. Sigue la tendencia.

```mermaid
flowchart LR
  PR[Cambio de prompt o modelo] --> Run[EvalRunner sobre los datasets]
  Run --> Code[Verificaciones en código] --> Score
  Run --> Judge[Juez LLM] --> Score
  Score[Tasa de aprobación] --> Gate{¿>= umbral?}
  Gate -- sí --> Merge
  Gate -- no --> Fix[Revisar los casos que fallan]
```

**Librería para producción:** `Microsoft.Extensions.AI.Evaluation` (+ `.Quality`, `.Reporting`) trae evaluadores listos (relevancia, fundamentación, completitud…), caché de respuestas para repetir barato y reportes HTML. Después de este lab vas a entender qué hace por dentro.

## Lab

- **09.1** `evals/AiGateway.Evals/Evaluators.cs`: contiene / JSON / citas.
- **09.2** `evals/AiGateway.Evals/LlmJudge.cs`: juez con veredicto binario, y comparación por pares invirtiendo el orden.
- **09.3** `evals/AiGateway.Evals/EvalRunner.cs`: correr, calificar, agregar. Un caso que no verifica nada falla (es un bug del dataset).

```bash
dotnet run tools/lab.cs -- check 09
```

### La eval en vivo (≈ 5–15 min en una laptop, gratis)

```bash
dotnet run --project capstone/evals/AiGateway.Evals -- all --threshold 0.6
```

Lee cada FAIL. ¿Es el modelo, tu prompt, tu recuperación o un mal caso de prueba? Arregla **una** cosa (por ejemplo, la regla de idioma del resumen del prompt de clasificación del Módulo 03), vuelve a correr y compara. Ese es todo el ciclo. Guarda la salida de cada corrida (`… > evals-AAAA-MM-DD.txt`) para comparar en el tiempo.

## Ejercicio con agente 09

Vuelve al ejercicio del Módulo 03: dale a tu agente el prompt de clasificación para que lo "mejore". Ahora *mide* ambos prompts con la suite de clasificación (corre cada uno dos veces: los resultados varían). Conserva el mejor solo si la diferencia es mayor que el ruido entre corridas.

## Práctica de recuperación y tarjetas

- Responde las preguntas de [quiz.es.md](quiz.es.md) de memoria antes de abrir las respuestas (o usa el quiz del sitio web).
- Agrega las tarjetas de este módulo: en Anki, busca `tag:m09` y reactívalas, o repásalas en el sitio web.

## Para profundizar

- Husain, *Your AI product needs evals*: https://hamel.dev/blog/posts/evals/ y el *Evals FAQ*: https://hamel.dev/blog/posts/evals-faq/
- Microsoft.Extensions.AI.Evaluation: https://learn.microsoft.com/dotnet/ai/evaluation/libraries
- Zheng et al. (2023), *Judging LLM-as-a-Judge*: https://arxiv.org/abs/2306.05685
