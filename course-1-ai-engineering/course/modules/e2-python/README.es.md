# Extensión E2 — Labs de transferencia a Python (llamada al modelo, RAG, evals)

[English](README.md) · **Español**

**Tiempo:** ~4 h · **Requisito:** Módulo 09 · **Necesitas:** Python 3.11+

## Por qué

La mayoría de las ofertas de AI engineer piden Python (~60% en la muestra más grande de 2026; [investigación §4](../../../research/report.md#4-what-employers-ask-for)). Los conceptos que aprendiste son los mismos en Python; solo cambian las librerías. Estos tres labs reconstruyen las ideas centrales en Python simple, para que puedas hablar de ellas con soltura en una entrevista o en un código base de Python.

| Lab | Módulo de .NET equivalente | Implementas |
|---|---|---|
| `p1_model_call` | 01–02 | una llamada de chat con la API compatible con OpenAI (funciona con Ollama), más el cálculo de costo |
| `p2_rag` | 08 | chunking, similitud coseno, top-k, un prompt con fuentes numeradas, verificación de citas |
| `p3_evals` | 09 | evaluadores contains/JSON, un runner con tasa de aprobación, un juez con falla cerrada |

## Preparación

```bash
cd python
python -m venv .venv
# Linux/macOS: source .venv/bin/activate     Windows: .venv\Scripts\activate
pip install -r requirements.txt
python -m pytest                      # pruebas calificadas: sin conexión, clientes falsos; todas fallan hasta que implementes
LAB_TARGET=solution python -m pytest  # demuestra que las soluciones de referencia pasan
```

Cada lab tiene `starter.py` (el tuyo), `solution.py` y `test_*.py`. Las pruebas importan el archivo que diga `LAB_TARGET` (por defecto `starter`). En Windows PowerShell: `$env:LAB_TARGET="solution"; python -m pytest`.

En vivo (opcional): `python -m p1_model_call.live` habla con Ollama a través de su endpoint compatible con OpenAI, `http://localhost:11434/v1`. El mismo paquete `openai` funciona con cualquier proveedor compatible con OpenAI.

## Equivalencias

| .NET | Python |
|---|---|
| `IChatClient` (MEAI) | cliente `openai.OpenAI(base_url=...)`, o LiteLLM / abstracciones de frameworks |
| `ChatOptions.Temperature` | `temperature=` |
| `GetResponseAsync<T>` | `response_format={"type":"json_schema", ...}` o Pydantic + `client.beta.chat.completions.parse` |
| `IEmbeddingGenerator` | `client.embeddings.create(...)` |
| xUnit | pytest |
