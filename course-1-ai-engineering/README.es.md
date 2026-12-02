# Curso 1 — Ingeniería de IA en .NET: construye un AI Gateway

[English](README.md) · **Español**

Un curso práctico y a tu ritmo para desarrolladores de C# en activo. Construyes un **AI gateway** con forma de producción: un servicio en .NET 10 que se sienta entre las aplicaciones y los proveedores de modelos, un componente probado a la vez. Todo corre **gratis en tu laptop** (Ollama + modelos locales). Los pasos en la nube que cuestan dinero son opcionales y llevan una estimación de costo.

> **Sobre el idioma.** Las lecciones, quizzes y tarjetas están en inglés y en español. Cambia de idioma con el enlace de arriba en GitHub o con el botón **EN/ES** del sitio web del curso. El código, los nombres de las pruebas y los mensajes del runner de labs están en inglés, como en la mayoría de los equipos de software. Los términos técnicos (token, prompt, streaming, embedding…) se dejan en inglés porque así los vas a encontrar en documentación y ofertas de trabajo, y se explican la primera vez que aparecen.

**Vas a poder:** llamar modelos detrás de una abstracción independiente del proveedor (`Microsoft.Extensions.AI`), obtener salida estructurada validada, hacer streaming, ejecutar llamadas a herramientas, construir y consumir un servidor MCP, agregar RAG con citas, medir calidad con evals, implementar ruteo, fallback, límites de peticiones, caché, seguimiento de costos y OpenTelemetry, aplicar lo esencial de seguridad en IA, y dirigir y revisar agentes de código con IA. ([Objetivos completos](design.md#2-learning-objectives), en inglés.)

**Ruta mínima:** ~53 h → **unas 4 semanas** a 2–3 h casi todos los días entre semana, o ~10 semanas a 5–8 h por semana. Termina con un gateway funcionando. [Plan de estudio](course/study-plan.es.md) · [Sáltate lo que ya sabes](course/diagnostic.es.md)

**Léelo en línea (optimizado para celular, botón English/Español):** https://ai-gateway-courses.vercel.app/es/c1/ — el sitio compartido de los tres cursos; se vuelve a publicar automáticamente con cada push a `main`. Tu progreso (módulos terminados, último puntaje de cada quiz y dónde te quedaste) se guarda en tu navegador; la página de inicio lo muestra y te deja copiar un código de progreso para pasarlo a otro dispositivo.

**Serie:** el Curso 1 (este) construye el gateway. Después eliges el **Curso 2** (desplegarlo y operarlo: Docker, Kubernetes, GitLab CI, Terraform en AWS) o el **Curso 3** (especialización en seguridad: atacarlo y asegurarlo). El contrato entre los cursos es [CAPSTONE.es.md](CAPSTONE.es.md).

---

## De clonar al primer lab en menos de 15 minutos

Necesitas el **SDK de .NET 10** ([descarga](https://dotnet.microsoft.com/download/dotnet/10.0)) y Git. Ollama solo se necesita para las partes en vivo; los labs calificados corren sin conexión.

```bash
git clone https://github.com/enrikeyaeldev-eng/courses.git
```

```bash
cd courses/course-1-ai-engineering
```

> **Rama:** el curso está en `main` (la rama por defecto, la que obtienes al clonar). Si antes cambiaste de rama, corre `git checkout main` y `git pull`. Las otras ramas `claude/...` son de otros cursos o trabajo en progreso.

```bash
dotnet run tools/lab.cs -- doctor
```

`doctor` revisa el SDK, Ollama y los modelos. Está bien si por ahora Ollama sale en FAIL. Compila y corre las pruebas del primer lab (la primera compilación descarga paquetes: 1–3 minutos):

```bash
dotnet run tools/lab.cs -- check 01.1
```

Vas a ver 5 pruebas fallando con `NotImplementedException: LAB 01.1 …`. Ese es el punto de partida. Abre `capstone/src/AiGateway/Llm/ContextBudget.cs`, lee el comentario de documentación (es la especificación) y empieza el [Módulo 01](course/modules/01-llm-behavior/README.es.md). Cuando `check 01.1` salga en verde, terminaste tu primer paso.

Después, cuando tengas 20 minutos para descargas, instala los modelos locales gratuitos para las partes en vivo ([Módulo 00](course/modules/00-setup/README.es.md)):

```bash
ollama pull qwen3:1.7b
```

```bash
ollama pull all-minilm
```

> Windows: todos los comandos funcionan en PowerShell. Usa `curl.exe` en lugar de `curl`, o las peticiones listas en `capstone/requests.http`.

## Cómo funciona

| Pieza | Dónde |
|---|---|
| Lecciones (concepto → ejemplo resuelto → lab → ejercicio con agente → práctica de recuperación) | [`course/modules/`](course/modules/) — empieza en [00 Preparación](course/modules/00-setup/README.es.md) |
| El gateway que construyes (TODOs marcados con `// TODO LAB NN.N`) | [`capstone/`](capstone/) |
| Calificadores: pruebas sin conexión con modelos falsos, retroalimentación inmediata | `capstone/tests/` · `dotnet run tools/lab.cs -- check NN` |
| Tu avance | `dotnet run tools/lab.cs -- progress` |
| Pruebas con el modelo real y evals (gratis, local, lento) | `dotnet run tools/lab.cs -- live` |
| Soluciones de referencia (míralas después de un intento real) | [`solutions/`](solutions/) · `dotnet run tools/lab.cs -- solution 06.2` |
| Tarjetas (Anki, inglés y español) y quizzes | [`course/flashcards/`](course/flashcards/), `quiz.es.md` en cada módulo |
| Versiones opcionales en Python de 3 labs | [`python/`](python/) |
| Para leer en el celular: sitio web estático del curso (botón EN/ES) | [`site/`](site/) — `cd site && npm install && npm run build` |
| Instrucciones para agentes de código con IA | [`AGENTS.md`](AGENTS.md) |

## Módulos

| # | Módulo | Horas |
|---|---|---|
| 00 | [Preparación, recorrido del repo, plan de estudio, configurar agentes de código](course/modules/00-setup/README.es.md) | 2 |
| 01 | [Cómo se comportan los LLMs: tokens, contexto, no determinismo, costo, latencia](course/modules/01-llm-behavior/README.es.md) | 3 |
| 02 | [Llamar modelos detrás de `IChatClient`](course/modules/02-ichatclient/README.es.md) | 5 |
| 03 | [Diseño de prompts, salida estructurada, streaming](course/modules/03-prompts-structured-streaming/README.es.md) | 6 |
| 04 | [Llamadas a herramientas y el bucle de agente](course/modules/04-tool-calling/README.es.md) | 4 |
| 05 | [MCP: construir y consumir un servidor](course/modules/05-mcp/README.es.md) | 4 |
| 06 | [Núcleo del gateway: ruteo, fallback, límites de peticiones, caché](course/modules/06-gateway-core/README.es.md) | 7 |
| 07 | [Observabilidad, costos y secretos](course/modules/07-observability-cost/README.es.md) | 4 |
| 08 | [RAG: chunking, embeddings, búsqueda vectorial, citas](course/modules/08-rag/README.es.md) | 7 |
| 09 | [Evals: datasets, verificaciones en código, LLM como juez, compuertas de regresión](course/modules/09-evals/README.es.md) | 5 |
| 10 | [Lo esencial de seguridad en IA](course/modules/10-security/README.es.md) | 3 |
| 11 | [Trabajar con agentes de código con IA](course/modules/11-ai-coding-agents/README.es.md) | 3 |
| E1 | *Extensión:* [Agentes con Microsoft Agent Framework](course/modules/e1-agents/README.es.md) | 6 |
| E2 | *Extensión:* [Labs de transferencia a Python](course/modules/e2-python/README.es.md) | 4 |
| E3 | *Extensión:* [Proveedores en la nube (Gemini gratis / Bedrock, de pago)](course/modules/e3-cloud-providers/README.es.md) | 2 |

## Solución de problemas

| Síntoma | Solución |
|---|---|
| `Reflection-based serialization has been disabled` al correr un solo archivo `.cs` | Agrega `#:property PublishAot=false` debajo de la línea `#:package` (las aplicaciones de un solo archivo usan por defecto la configuración de Native AOT). |
| Una llamada en vivo falla después de ~100 s con `TaskCanceledException` | La primera llamada carga el modelo en memoria; en CPUs lentas o con la máquina ocupada se puede pasar del timeout HTTP de 100 s de OllamaSharp. Cierra aplicaciones pesadas, reintenta (la segunda llamada es más rápida) o usa `qwen3:0.6b`. |
| Las respuestas son muy lentas o muy largas | qwen3 "piensa" por defecto. El gateway lo apaga para Ollama; en tu propio código usa `ChatOptions.Reasoning = new() { Effort = ReasoningEffort.None }` (el Módulo 01 explica por qué). Escribir `/no_think` en el prompt ya no funciona. |
| `check` dice `The code does not compile` | Corrige los errores del compilador que muestra. Cada `TODO LAB` debe seguir devolviendo el tipo declarado. |
| El puerto 5080 ya está en uso | `ASPNETCORE_URLS=http://localhost:5090 dotnet run --project capstone/src/AiGateway` |
| El gateway no arranca: "lethal trifecta" | Las `AllowedTools` de un cliente combinan datos privados, contenido no confiable y comunicación externa. Es a propósito: ver Módulo 10. |
| `401` del gateway | Envía `Authorization: Bearer dev-key-change-me` y arranca con el perfil `http` (Development) para que exista el cliente de demostración. |

## Costo

**Gratis por defecto.** Modelos locales con Ollama. Las pruebas calificadas usan modelos falsos y no necesitan red. El único paso de pago es la Opción B de la Extensión E3 (AWS Bedrock, estimado en **US$0.05–0.50** en total), y se indica donde aparece.

## Por qué el curso es así

Está basado en evidencia sobre cómo aprenden los adultos habilidades técnicas: práctica de recuperación, repaso espaciado, ejemplos resueltos que se van convirtiendo en problemas, retroalimentación inmediata, y hacer más que ver. La evidencia y las fuentes están en [research/report.md](research/report.md); el diseño y cada decisión, en [design.md](design.md); la verificación del autor, en [evaluation/self-check.md](evaluation/self-check.md) (los tres en inglés).

## Versiones (verificadas el 2026-12-01)

.NET 10 LTS (SDK 10.0.404) · Microsoft.Extensions.AI 11.0.1 · OllamaSharp 5.5.2 · ModelContextProtocol 2.4.0 · Microsoft.Agents.AI 1.28.0 · OpenTelemetry 1.21.0 · Ollama 0.40.19 · Python 3.13 + openai 3.61.0. Todas las versiones de paquetes .NET están en [`capstone/Directory.Packages.props`](capstone/Directory.Packages.props).

## Licencia

Contenido y código para estudio personal. Los documentos de `capstone/data/handbook/` y todos los escenarios de empresas son ficticios.
