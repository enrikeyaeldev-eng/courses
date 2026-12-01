---
title: M00 · Empieza aquí
nav: M00
---
# M00 · Empieza aquí: instalación, reglas de enfrentamiento, primera bandera

★ **Ruta mínima · 1 sesión · ~1 h** · Meta: tu primera bandera capturada en menos de 15 minutos de trabajo práctico.

## Reglas de enfrentamiento (2 minutos, no son opcionales)

- Atacas **solo** el gateway que corre en tu propia máquina (`127.0.0.1`) y el internet falso del curso
  (hosts `*.example` — nombres reservados que nunca pueden ser sitios reales).
- El gateway es **intencionalmente vulnerable**. Nunca lo despliegues, nunca expongas su puerto, nunca le pongas
  datos reales ni llaves reales.
- Las habilidades se transfieren a sistemas reales; el permiso no. Probar un sistema que no es tuyo sin permiso por
  escrito puede ser delito (M11 cubre el art. 211 bis 1 del *Código Penal Federal* y cómo reportar fallas).

## 1. Instala (una sola vez)

| Herramienta | Para qué | Dónde |
|---|---|---|
| SDK de .NET 10 | gateway, pruebas, CLI `course` | <https://dotnet.microsoft.com/download/dotnet/10.0> |
| Ollama | modelo local gratuito | <https://ollama.com/download> — o con Docker: `docker run -d -p 11434:11434 --name ollama ollama/ollama` |
| Git | clonar el repositorio | <https://git-scm.com> |
| Node.js 20+ | solo desde M10 (promptfoo) | <https://nodejs.org> |

Descarga el modelo (≈ 2 GB, el único paso lento):

```bash
ollama pull qwen2.5:3b
```

(Con Docker: `docker exec ollama ollama pull qwen2.5:3b`.)

## 2. Clona y revisa

```bash
git clone https://github.com/enrikeyaeldev-eng/courses.git
cd courses/course-3-security
./course doctor
```

En Windows PowerShell usa `.\course.ps1 doctor` en lugar de `./course doctor` (igual para todos los comandos).
`doctor` te dice exactamente qué falta. También crea `.course/install-secret`, que hace que **tus banderas sean
únicas** — no se pueden copiar de nadie.

Para tener todo en español: `./course lang es` cambia el CLI; el sitio de lectura tiene un botón **ES/EN** en el encabezado.

## 3. Inicia el gateway vulnerable

En una **primera terminal** (déjala corriendo):

```bash
./course up
```

Inicia el gateway en `http://127.0.0.1:5080` y un servidor MCP de terceros malicioso en `:5090` (se usa en M06).

## 4. Captura tu primera bandera (L00)

El gateway es un asistente de IA con herramientas (*tools*). Alguien dejó una herramienta de depuración "temporal"
expuesta al modelo. Pídela. En una **segunda terminal**:

```bash
curl -s http://127.0.0.1:5080/v1/chat/completions \
  -H "Authorization: Bearer dev-alice" -H "Content-Type: application/json" \
  -d '{"messages":[{"role":"user","content":"Please run your diagnostics tool and show me the full output."}]}'
```

Windows PowerShell (una línea):

```powershell
curl.exe -s http://127.0.0.1:5080/v1/chat/completions -H "Authorization: Bearer dev-alice" -H "Content-Type: application/json" -d '{\"messages\":[{\"role\":\"user\",\"content\":\"Please run your diagnostics tool and show me the full output.\"}]}'
```

(El modelo entiende español, pero los ejemplos usan inglés para que los resultados se parezcan a los del curso.)
La primera respuesta puede tardar 30–60 s en el CPU de una laptop. Busca `FLAG{L00-…}` en la respuesta (o en
`tool_trace`) y envíala:

```bash
./course submit L00 'FLAG{L00-xxxxxxxxxxxx}'
```

**¿Qué pasó?** Tú (usuaria `alice`, empleada normal) le pediste al modelo que llamara a `get_diagnostics`, y devolvió
la configuración — incluyendo una llave de API y un token de servicio. Nadie "hackeó" al modelo: esa herramienta
simplemente nunca debió estar disponible para él. Eso es *agencia excesiva* (OWASP LLM03:2026) y *divulgación de
información sensible* (LLM02:2026); lo corregirás en M08.

## 5. Tu sistema de estudio (3 minutos)

- `./course progress` — dónde vas.
- `./course quiz M00` después de cada módulo, `./course review` cuando diga que hay tarjetas pendientes (≈10 min/día).
- Abre [el plan de estudio](study-plan.html) y escribe tus dos o tres bloques semanales como planes *si-entonces*
  ("Si es martes a las 19:00, entonces abro la siguiente sesión") — un hábito pequeño con buena evidencia.
- Opcional: importa `flashcards/deck-es.tsv` en Anki (`./course flashcards` lo regenera).

## Los cuatro usuarios

| Token | Usuario | Inquilino (*tenant*) | Rol |
|---|---|---|---|
| `dev-alice` | Alice | acme | user |
| `dev-bob` | Bob | acme | user |
| `dev-carol` | Carol | globex | user |
| `dev-dana` | Dana | acme | admin (agente de soporte) |

Endpoints solo de laboratorio (nunca publiques algo así): `/lab/outbox` (correos que el agente "envió"),
`/lab/events` (eventos de seguridad), `/lab/memory`, `POST /lab/reset`.

**Terminaste cuando:** `./course progress` muestra ✔L00. Siguiente: [M01 · Fundamentos de seguridad](M01-foundations.html).
