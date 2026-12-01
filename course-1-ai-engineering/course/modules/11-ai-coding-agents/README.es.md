# Módulo 11 — Trabajar con agentes de código con IA: dirigir y revisar

[English](README.md) · **Español**

**Tiempo:** ~3 h (una o dos sesiones) · **Pasos:** 11.1 una lista de revisión en AGENTS.md (≈45 min) · 11.2 kata de revisión: atrapa los bugs del agente (≈2 h)

## Calentamiento

1. Nombra las tres patas del lethal trifecta. 2. ¿Por qué no basta un filtro de inyección con regex? 3. *Intercalada:* la tasa de aprobación de las evals bajó de 85% a 70% tras actualizar el modelo. ¿Qué haces primero? (Módulo 09.)

## Por qué importa

Los agentes de código con IA ya escriben una gran parte del código, y los equipos contratan a quienes saben hacerlos productivos *y seguros*. En la encuesta 2025 de Stack Overflow, más desarrolladores desconfían de la exactitud de la IA (46%) de los que confían (33%), y la principal frustración es el código "casi correcto, pero no del todo" ([investigación J8](../../../research/report.md#4-what-employers-ask-for)). La habilidad escasa no es escribir prompts: es **especificar con precisión y revisar con rigor**.

## Predice primero

El PR de un agente trae pruebas, y todas pasan. ¿Qué probabilidad hay de que el código sea correcto? ¿Qué te daría más confianza?

## Conceptos

### 1. Prepara el repo para los agentes

- **`AGENTS.md`** (la convención entre herramientas; Claude Code también lee `CLAUDE.md`): comandos exactos de compilación y pruebas, convenciones y **límites** (lo que nunca se toca). Breve y verdadero es mejor que largo y aspiracional: los agentes lo siguen al pie de la letra.
- **Pruebas rápidas y deterministas.** Un agente solo puede verificar su trabajo si las pruebas corren en segundos, sin secretos ni red. Por eso las pruebas de este curso usan modelos falsos: construiste un repo amigable para agentes sin darte cuenta.
- **Módulos pequeños con especificaciones en comentarios**, como las de los `TODO LAB`. A los agentes (y a las personas) les va mejor con un contrato local preciso.

### 2. Dirígelos con precisión

Una buena tarea para un agente tiene: el **objetivo**, los **archivos** involucrados, las **restricciones** (de AGENTS.md), la **definición de terminado** ("`check 07` en verde y una prueba nueva para X") y lo que *no* debe hacer. Las tareas vagas producen trabajo seguro de sí, plausible y equivocado. En todo lo que no sea trivial, pide **primero un plan** y revísalo antes de que escriba código.

### 3. Revisa como si lo hubiera escrito un junior rápido y muy seguro de sí

Los errores de los agentes se concentran en lugares predecibles. Busca ahí primero:

| Busca | Ejemplo de este curso |
|---|---|
| Condiciones límite | `<` vs `<=` en un presupuesto |
| Valores por defecto que dejan pasar todo | cliente desconocido → permitido |
| Zonas horarias y fechas | "este mes" calculado con la hora local del servidor |
| Aislamiento entre clientes | sumar el gasto de *todos* los clientes |
| Pruebas que confirman el bug | una prueba escrita desde la implementación, no desde la especificación |
| Pruebas debilitadas | aserciones borradas o relajadas "para que pase el CI" |
| Costo y secretos | bucles sin límite de llamadas al modelo, keys en la configuración |

**Revisa desde la especificación, no desde el código.** Escribe una prueba por cada regla de la especificación *antes* de leer a fondo la implementación. Así cada prueba es una verificación independiente y no un eco de las suposiciones del agente.

## Lab

### Paso 11.1 — Lista de revisión (≈ 45 min)

Agrega una sección `## Review checklist` al `AGENTS.md` del repo con al menos 5 casillas (`- [ ] …`). Debe cubrir pruebas (tests), secretos (secrets) y costo (cost). El título y las casillas van en inglés, porque la prueba busca esas palabras. Hazla tuya: incluye los errores que cometiste o viste en los Módulos 01–10.

```bash
dotnet run tools/lab.cs -- check 11.1
```

### Paso 11.2 — Kata de revisión (≈ 2 h)

`capstone/src/AiGateway/Observability/MonthlyBudgetGuard.cs` fue "escrito por un agente" a partir de la especificación en su comentario de documentación. Llegó con una prueba que pasa. Tiene varios defectos.

1. Lee **solo la especificación** (el comentario). En `capstone/tests/AiGateway.Tests/Lab11/MyBudgetGuardTests.cs`, escribe una prueba por cada regla. Usa `FixedTimeProvider` para controlar el reloj y la zona horaria local.
2. Corre tus pruebas: deberían fallar con el código del agente. Cada falla es un defecto que encontraste.
3. Corrige `MonthlyBudgetGuard`.
4. Evalúa las dos habilidades:

```bash
dotnet run tools/lab.cs -- check 11.2
```

Corre las pruebas calificadoras contra tu corrección y después vuelve a correr **tus** pruebas contra cada defecto sembrado, uno por uno. Tus pruebas deben atrapar todos. (Es mutation testing, una buena forma de medir la calidad de las pruebas en cualquier proyecto.)

<details><summary>Pista (solo después de 20 minutos)</summary>Hay un defecto por cada regla de la especificación excepto la del estimado negativo. Uno solo aparece cuando la zona horaria local del servidor no es UTC: prueba America/Mexico_City justo después de la medianoche UTC del día 1.</details>

## Ejercicio con agente 11 (el ejercicio final)

Elige una mejora real para *tu* gateway, por ejemplo: límites de tokens por minuto, caché en Redis, un endpoint `/v1/embeddings` o un mejor prompt de clasificación. Luego:

1. Escribe la tarea para tu agente (objetivo, archivos, restricciones, definición de terminado).
2. Pide un plan y revísalo.
3. Deja que lo implemente. Revísalo con tu lista. Corre `lab progress` y las evals en vivo.
4. Escribe 3 líneas en tus notas: qué hizo bien, qué hizo mal y qué especificarías distinto la próxima vez.

## Práctica de recuperación y tarjetas

- Responde las preguntas de [quiz.es.md](quiz.es.md) de memoria antes de abrir las respuestas (o usa el quiz del sitio web).
- Agrega las tarjetas de este módulo: en Anki, busca `tag:m11` y reactívalas, o repásalas en el sitio web.

## Para profundizar

- Convención AGENTS.md: https://agents.md/
- Anthropic, buenas prácticas de Claude Code: https://www.anthropic.com/engineering/claude-code-best-practices
