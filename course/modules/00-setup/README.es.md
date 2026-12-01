# Módulo 00 — Preparación, recorrido del repo y plan de estudio

[English](README.md) · **Español**

**Tiempo:** ~2 h (una sesión) · **Terminas con:** las herramientas funcionando, una primera llamada a un modelo desde C#, un plan de estudio y un agente de código que conoce el repo.

## Por qué importa

La mayoría de quienes empiezan un curso a su ritmo nunca lo terminan, y la mitad no pasa de la primera página ([investigación §1.4](../../../research/report.md#14-self-paced-dropout)). Los dos factores que más predicen terminar y que tú controlas son un **logro temprano** y un **plan concreto**. Este módulo te da ambos en una sesión.

## 1. Instalar (≈ 20 min, casi todo descargas)

| Herramienta | Para qué | Comando / enlace |
|---|---|---|
| SDK de .NET 10 | Todo | https://dotnet.microsoft.com/download/dotnet/10.0 — verifica con `dotnet --version` (10.0.x) |
| Ollama | Modelos locales gratuitos | https://ollama.com/download — luego `ollama serve` si no está corriendo |
| Modelos | ~1.5 GB en total | `ollama pull qwen3:1.7b` y `ollama pull all-minilm` |
| Un editor | | VS Code + C# Dev Kit, Visual Studio 2026 o Rider |
| *(opcional)* Python 3.11+ | Extensión E2 | |
| *(opcional)* Node.js 20+ | Construir el sitio web del curso | |

> **Hardware.** `qwen3:1.7b` corre en cualquier laptop con 8 GB de RAM, sin GPU. Espera una respuesta corta en 2–30 s en CPU. Con 16 GB o más, prueba `qwen3:8b` para mejores respuestas: `Gateway__Providers__local__Model=qwen3:8b`.

Revisa todo de una vez:

```bash
dotnet run tools/lab.cs -- doctor
```

## 2. Primera llamada a un modelo (≈ 10 min)

Crea `hello.cs` en cualquier carpeta (es una *aplicación de un solo archivo* de .NET 10: no necesita proyecto):

```csharp
#:package OllamaSharp@5.5.2
#:property PublishAot=false
using Microsoft.Extensions.AI;
using OllamaSharp;

IChatClient chat = new OllamaApiClient(new Uri("http://localhost:11434"), "qwen3:1.7b");
var response = await chat.GetResponseAsync("Explain what an AI gateway is in one sentence.");
Console.WriteLine(response.Text);
Console.WriteLine($"Tokens: {response.Usage?.InputTokenCount} in, {response.Usage?.OutputTokenCount} out");
```

```bash
dotnet run hello.cs
```

> La línea `#:property PublishAot=false` importa: las aplicaciones de un solo archivo usan por defecto la configuración de Native AOT, que desactiva el JSON basado en reflexión que usa OllamaSharp. Sin ella aparece *"Reflection-based serialization has been disabled"*. (Lo encontramos al probar este curso.)

**Predice primero:** antes de correrlo, anota cuántos tokens de salida esperas para una sola oración. Luego compara. (Si el número te sorprende, bien: el Módulo 01 lo explica.)

## 3. Recorrido del repo (≈ 15 min)

```
README.md          empieza aquí
AGENTS.md          instrucciones para agentes de código con IA (y un buen resumen para humanos)
CAPSTONE.md        arquitectura e interfaces del gateway (los Cursos 2 y 3 dependen de él)
course/            lecciones (este archivo), quizzes, tarjetas, plan de estudio, diagnóstico
capstone/          el AI gateway que construyes: src/ (app), evals/, tests/ (los calificadores)
solutions/         soluciones de referencia por paso; míralas solo después de un intento real
python/            versiones opcionales en Python de tres labs (Extensión E2)
tools/lab.cs       el runner de labs: doctor, check, progress, live, reference
site/              construye el material de lectura como sitio web estático (para tu celular)
```

Cómo funciona cada lab:

1. El texto del módulo explica el concepto y señala un **ejemplo resuelto** que ya está en el capstone.
2. Abres los archivos con `// TODO LAB NN.N` y reemplazas el `throw new NotImplementedException(...)` (o el marcador inseguro) con código real. El comentario de documentación encima de cada TODO es la especificación.
3. `dotnet run tools/lab.cs -- check NN.N` corre las pruebas de ese paso en segundos, sin conexión, con modelos falsos. Verde = terminado.
4. Opcional: `dotnet run tools/lab.cs -- live` corre tu código contra el modelo local real.
5. Haz los labs **en orden**. Algunas pruebas posteriores llaman al gateway de punta a punta y necesitan también los labs anteriores (por ejemplo, la prueba de caché del Módulo 06 hace una petición real a `/v1/chat`, que necesita el Lab 02).

Corre ahora `dotnet run tools/lab.cs -- progress`: todo aparece como `todo`. Esa tabla es tu barra de progreso.

## 4. Planea tus semanas (≈ 15 min): no te lo saltes

Abre [`course/study-plan.es.md`](../../study-plan.es.md). Elige el ritmo rápido (2–3 h casi todos los días entre semana, ~4 semanas) o el estándar (5–8 h por semana, ~10 semanas). Luego escribe **planes si-entonces** en tu calendario, por ejemplo:

- *"Si es lunes, martes o jueves a las 19:30, entonces abro el siguiente paso en `lab progress` y trabajo hasta que esté en verde."*
- *"Si me salto una sesión, entonces hago 15 minutos de tarjetas y sigo en la siguiente sesión."*

Los planes si-entonces aumentan de forma importante el cumplimiento frente a una simple intención (d = 0.65 en 94 estudios; [investigación L15](../../../research/report.md#11-findings-ranked-by-strength-of-evidence)).

Configura el repaso espaciado: instala [Anki](https://apps.ankiweb.net/) (gratis en escritorio y Android), activa **FSRS** en las opciones del mazo e importa `course/flashcards/deck.es.tsv` (o `deck.tsv` para inglés) con Archivo → Importar. Luego abre Explorar, selecciona todas las tarjetas nuevas y **suspéndelas**. Al terminar cada módulo, reactiva las de ese módulo (busca `tag:m01`, `tag:m02`, …), así solo repasas lo que ya aprendiste. También puedes usar la página de tarjetas del sitio web.

## 5. Presenta el repo a tu agente de código (≈ 10 min)

Lee [`AGENTS.md`](../../../AGENTS.md). Agentes como Claude Code, Copilot o Cursor lo leen automáticamente: les dice los comandos de compilación y pruebas, las convenciones y lo que no deben tocar (soluciones, calificadores, secretos).

**Regla de este curso:** el código de los labs lo escribes tú. Si un agente te escribe el lab, se pierde el propósito: aprenderías a *aceptar* código, no a *escribirlo y juzgarlo*. Usa agentes en los **ejercicios con agente** al final de cada módulo. Ahí practicas la habilidad que se paga: dirigir un agente con precisión y revisar lo que produce (el Módulo 11 la evalúa).

**Ejercicio con agente 00:** pídele a tu agente: *"Read AGENTS.md and CAPSTONE.md. In 5 bullet points, explain the request pipeline of the gateway, citing file paths."* (puedes pedirlo en español). Luego verifica que cada ruta que cita existe y que cada afirmación es cierta. Anota una cosa que dijo mal o de forma vaga: los agentes resumen con mucha seguridad.

## Práctica de recuperación

Responde de memoria y *después* abre las respuestas.

1. ¿Qué comando te dice si tu entorno funciona?
2. ¿Dónde vive el código de un paso de lab y cómo sabes que terminaste?
3. ¿Por qué el curso te pide no dejar que un agente escriba el código de los labs?

<details><summary>Respuestas</summary>

1. `dotnet run tools/lab.cs -- doctor`.
2. En el capstone, en los marcadores `// TODO LAB NN.N`; terminas cuando `dotnet run tools/lab.cs -- check NN.N` sale en verde.
3. Escribirlo tú es lo que construye la habilidad (recuperar y generar, no solo reconocer). Con los agentes practicas aparte, y lo que se evalúa es la revisión.
</details>
