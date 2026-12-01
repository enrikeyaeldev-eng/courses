# Maintaining the course

## Where things live (single sources of truth)

| What | Source of truth | Generated from it |
|---|---|---|
| Lab code | `solutions/<step>/<path>` (with `// >>> LAB` markers) | the TODO starters in `capstone/` — `python3 tools/maintainer/starters.py sync` |
| Quizzes and flashcards | `course/data/quiz.json`, `course/data/flashcards.json` (English + Spanish) | `quiz.md`/`quiz.es.md` per module, `course/flashcards/deck*.tsv` — `python3 tools/maintainer/build_study_data.py` |
| Package versions | `capstone/Directory.Packages.props` | — |
| Lessons | `course/modules/*/README.md` + `README.es.md` | the website — `cd site && npm run build` |

Never edit a generated file by hand: CI checks they match.

## Changing a lab

1. Edit the solution file under `solutions/<step>/…`. Keep the `// >>> LAB NN.N: instruction`, optional `// === STARTER` (commented starter code) and `// <<< LAB NN.N` markers.
2. `python3 tools/maintainer/starters.py sync`
3. `dotnet run tools/lab.cs -- verify`. It must end with `VERIFY OK`: every step's tests fail on the starter, each lab passes with only earlier solutions, the full reference passes, and the review kata's reference tests catch every planted defect.
4. Update the lesson text **in both languages**.

## Quarterly currency review (about 2 hours)

1. `dotnet run tools/lab.cs -- outdated`. Bump versions in `Directory.Packages.props` and `python/requirements.txt`, then run `verify`.
2. Re-check the status table in `research/report.md` §3: GA/preview/deprecated status for MEAI, OllamaSharp, MCP SDK and spec revision, Agent Framework, OpenTelemetry GenAI conventions, Ollama, the .NET support policy. Update dates and the "Versions" line in both READMEs.
3. Check the default models still exist in the Ollama library (`qwen3:1.7b`, `all-minilm`), and run `dotnet run tools/lab.cs -- live` once.
4. Re-check OWASP (LLM and Agentic Top 10) and any free-tier limits mentioned in Extension E3.
5. Note what changed in `evaluation/self-check.md`.

## Rules

See `AGENTS.md`: no secrets, no real company names or internal URLs, nothing paid by default.
