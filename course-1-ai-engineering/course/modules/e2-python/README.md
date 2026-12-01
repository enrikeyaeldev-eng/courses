# Extension E2 — Python transfer labs (model call, RAG, evals)

**English** · [Español](README.es.md)

**English** · [Español](README.es.md)

**Time:** ~4 h · **Prerequisite:** Module 09 · **Needs:** Python 3.11+

## Why

Most AI-engineer job postings list Python (~60% in the largest 2026 sample; [research §4](../../../research/report.md#4-what-employers-ask-for)). The concepts you learned are the same in Python; only the libraries change. These three labs rebuild the core ideas in plain Python, so you can talk about them fluently in an interview or a Python codebase.

| Lab | .NET module it mirrors | You implement |
|---|---|---|
| `p1_model_call` | 01–02 | a chat call via the OpenAI-compatible API (works with Ollama), plus cost calculation |
| `p2_rag` | 08 | chunking, cosine similarity, top-k, a prompt with numbered sources, citation checking |
| `p3_evals` | 09 | contains/JSON evaluators, a runner with pass rate, a judge that fails closed |

## Setup

```bash
cd python
python -m venv .venv
# Linux/macOS: source .venv/bin/activate     Windows: .venv\Scripts\activate
pip install -r requirements.txt
python -m pytest                      # graded tests: offline, fake clients, all fail until you implement
LAB_TARGET=solution python -m pytest  # proves the reference solutions pass
```

Each lab has `starter.py` (yours to fill in), `solution.py` and `test_*.py`. The tests import whichever file `LAB_TARGET` names (default `starter`).

Live (optional): `python -m p1_model_call.live` talks to Ollama through its OpenAI-compatible endpoint `http://localhost:11434/v1`. The same `openai` package works with any OpenAI-compatible provider.

## Mapping cheat-sheet

| .NET | Python |
|---|---|
| `IChatClient` (MEAI) | `openai.OpenAI(base_url=...)` client, or LiteLLM / framework abstractions |
| `ChatOptions.Temperature` | `temperature=` |
| `GetResponseAsync<T>` | `response_format={"type":"json_schema", ...}` or Pydantic + `client.beta.chat.completions.parse` |
| `IEmbeddingGenerator` | `client.embeddings.create(...)` |
| xUnit | pytest |
