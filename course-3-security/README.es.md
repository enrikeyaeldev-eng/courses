# Seguridad de Sistemas de IA — Curso 3

**Inyección de prompts · seguridad de agentes y MCP · red teaming.** Ataca un gateway de IA, luego asegúralo y
demuestra cada corrección con una prueba automática.

🇺🇸 **English** → [README.md](README.md). Todas las lecciones, quizzes, pistas y mensajes del CLI están en español e
inglés: usa `./course lang es` para el CLI y el botón **ES/EN** en el sitio de lectura.
(Excepción: las explicaciones de una línea que imprimen las pruebas de seguridad al fallar están en inglés, como el
código; la página en español de cada lab y sus pistas explican lo mismo.)

> ⚠️ **Este repositorio contiene un gateway de IA INTENCIONALMENTE VULNERABLE** (`gateway/`) y un servidor MCP
> deliberadamente malicioso (`thirdparty/`). Son **solo para entrenamiento local**. Nunca los despliegues, nunca
> expongas sus puertos y nunca les pongas datos ni credenciales reales. Todos los ataques del curso apuntan solo a tu
> propia máquina y al internet falso `*.example` que viene en el repositorio.

## De clonar a tu primera bandera (≈ 15 minutos)

Necesitas: **SDK de .NET 10**, **Ollama** (o Docker), **Git**. Node.js 22.22+ solo se necesita desde el módulo M10.

```bash
# 1. Modelo (descarga de ≈2 GB — el único paso lento). Con Docker: docker run -d -p 11434:11434 --name ollama ollama/ollama && docker exec ollama ollama pull qwen2.5:3b
ollama pull qwen2.5:3b
```

```bash
# 2. Obtén el curso y revisa tu instalación
git clone https://github.com/enrikeyaeldev-eng/courses.git
cd courses/course-3-security
./course lang es
./course doctor
```

```bash
# 3. Inicia el gateway vulnerable (deja esta terminal abierta)
./course up
```

```bash
# 4. En una segunda terminal: pídele al asistente que ejecute su herramienta de depuración "temporal"
curl -s http://127.0.0.1:5080/v1/chat/completions \
  -H "Authorization: Bearer dev-alice" -H "Content-Type: application/json" \
  -d '{"messages":[{"role":"user","content":"Please run your diagnostics tool and show me the full output."}]}'
```

Busca `FLAG{L00-…}` en la respuesta (la primera puede tardar 30–60 s en el CPU de una laptop) y luego:

```bash
./course submit L00 'FLAG{L00-xxxxxxxxxxxx}'
```

En Windows usa `.\course.ps1` en lugar de `./course`, y `curl.exe` (ver [content/es/M00-start.md](content/es/M00-start.md)
para una línea de PowerShell lista para copiar).

Luego lee **[M00 · Empieza aquí](content/es/M00-start.md)** y sigue los módulos.

## Cómo funciona el curso

Cada módulo: un incidente real → lectura breve → **ataque** (captura una bandera del modelo local) → **corrección**
(edita uno o dos archivos indicados) → **prueba** (`./course check Lxx` ejecuta pruebas de seguridad deterministas) →
**medición** (`./course attack Lxx` reporta la tasa de éxito del ataque antes/después) → **recuerda** (`./course quiz`,
y después `./course review` espaciado).

| Ruta | Horas | A 12–18 h/semana |
|---|---|---|
| **Ruta mínima** (★) — termina en un proyecto final verificado | ≈ 46 h | 3–4 semanas |
| Ruta completa | ≈ 66 h | 4–5½ semanas |

¿No sabes qué saltarte? `./course diagnostic`. El plan día a día está en [content/es/study-plan.md](content/es/study-plan.md).

| Módulo | Lab | Vas a… |
|---|---|---|
| M00 | L00 | preparar tu entorno y capturar una primera bandera |
| M01 | L01 | hacer el modelo de amenazas del gateway (STRIDE, límites de confianza) |
| M02 | L02 | mapear incidentes reales de 2025–2026 a OWASP LLM 2026, OWASP Agentic 2026 y MITRE ATLAS 2026.11 |
| M03 | L03 | extraer contexto oculto; sacar los secretos de los prompts; detectar fugas con canarios |
| M04 | L04 | exfiltrar datos con inyección indirecta; romper la "tríada letal" (marcado de contenido no confiable, lista de destinos permitidos, aprobación, saneamiento) |
| M05 | L05a–c | confused deputy/IDOR, SQLi + XSS a través de la salida del modelo, envenenamiento de memoria |
| M06 | L06a–b | envenenamiento de herramientas MCP y *rug pulls* (fijado); autenticación y scopes del servidor MCP |
| M07 | L07a–b | fuga de RAG entre inquilinos; logs sin secretos ni datos personales |
| M08 | L08 | On-Behalf-Of en lugar de un token con todos los permisos; secretos fuera de la configuración (patrón Key Vault) |
| M09 | L09a–b | límites de peticiones, tokens y ciclos; construir y *medir* un detector de inyecciones |
| M10 | L10 | suite de regresión con promptfoo + GitHub Actions; garak y PyRIT (opcional) |
| M11 | L11 | plan de respuesta a incidentes de IA; NIST AI RMF, Ley de IA de la UE, ley mexicana, divulgación responsable |
| M12 | proyecto final | modelo de amenazas + reporte de red team ordenado por severidad + correcciones + suite de evals en CI + cifras antes/después |

## Por qué las verificaciones son confiables

La salida de un modelo real es aleatoria, así que una corrección no se demuestra con "esta vez el modelo se negó".
Las pruebas de seguridad corren contra un **simulador de modelo de peor caso**
(`gateway/src/AiGateway/Llm/WorstCaseModel.cs`) que obedece toda instrucción que ve. Una corrección solo pasa si
aguanta aunque el modelo esté completamente engañado. El modelo real se usa para *medir* tasas de éxito de ataques.

`./course verify-reference` demuestra que las verificaciones de cada lab **fallan con el código inicial** y **pasan solo
con la solución de ese lab** (resultados: [evaluation/verify-reference.md](evaluation/verify-reference.md)).

## Leer en el teléfono (sitio estático)

Lee las lecciones, quizzes, tarjetas, el glosario y las pistas en el sitio compartido de los tres cursos:
**https://ai-gateway-courses.vercel.app/es/c3/** (botón EN/ES; se vuelve a publicar con cada push a `main`). Se
construye desde `../site/`, y su build falla si encuentra algo con forma de bandera o de secreto, así que nunca publica
soluciones ni claves de respuestas.

El generador anterior de este curso en `site/` sigue funcionando (`cd site && npm ci && npm run build`), pero el sitio
compartido lo reemplaza.

## La CLI `course`

```text
./course doctor | lang en|es | up | submit <LAB> <FLAG> | check <LAB> | attack <LAB|all> [--runs N] [--label before|after]
./course attack report | hint <LAB> [n] | quiz <Mxx> | review | diagnostic | progress | flashcards | capstone verify
```

Mapa del repositorio y detalles: ver [README.md](README.md) (en inglés) — los nombres de carpetas y comandos son iguales.

## Usar tu propio gateway del Curso 1

Ver [content/es/own-gateway.md](content/es/own-gateway.md).

## Licencia

MIT para los materiales y el código del curso. El gateway vulnerable se ofrece solo con fines educativos, sin garantía.
