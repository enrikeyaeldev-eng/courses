# Self-check (builder's own verification)

This is the builder's check, not the independent evaluation. An independent evaluator runs later, across all three courses. All commands run from `course-1-ai-engineering/`. Environment: Linux container, .NET SDK 10.0.404, Ollama 0.40.19 with `qwen3:1.7b`, `qwen3:0.6b` and `all-minilm`, Python 3.13, Node 22. Date: 2026-12-01.

## 1. Lab integrity (`dotnet run tools/lab.cs -- verify`)

Result: **VERIFY OK**. It was run again after Course 1 moved into `course-1-ai-engineering/`.

| Check | Result |
|---|---|
| Every lab step fails on its starter (the TODOs are real) | ✓ all steps |
| Each lab passes using only the earlier labs' solutions (no hidden dependency on later labs) | ✓ labs 01–11, E1 |
| Full reference solution | ✓ 183 passed, 0 failed |
| Review kata (11.2): reference tests catch planted defects | ✓ 4/4 caught; the starter test alone catches 0/4 |

## 2. Clean clone to first lab

| Step | Time (warm NuGet cache) |
|---|---|
| `git clone` + `cd courses/course-1-ai-engineering` | seconds |
| `dotnet run tools/lab.cs -- doctor` | ~19 s |
| First `dotnet run tools/lab.cs -- check 01.1` (fails on the starter, as expected) | ~28 s |

On a cold cache, add the NuGet restore time, which depends on your connection. The README target is under 15 minutes, including installing .NET and Ollama and pulling the model.

## 3. Other runnable parts

| Part | Result |
|---|---|
| Python labs (p1 model call, p2 RAG, p3 evals) | 20 starter tests fail and 20 solution tests pass, as designed |
| Live tests against Ollama (`lab.cs live`) | 3/3 pass |
| Live evals, run 1 | triage 88%, RAG 100% |
| Live evals, run 2 | triage 75%, RAG 88% (run-to-run variance from a small local model; this is taught in Module 09) |
| Study data (`build_study_data.py --check`) | quiz and flashcard files in sync with `course/data/*.json` |
| Site build and `npm test` | 70 pages (35 EN + 35 ES), site check OK |
| Site on a phone (Playwright, iPhone 13, all 70 pages) | no horizontal overflow (see fix 3 below), toggle keeps the page, quiz feedback, flashcards, Mermaid render, no JS errors |
| Site on a desktop (1366×900) | sidebar, quiz and flashcards checked by screenshot |
| Internal links on all 70 pages | 0 broken |
| Progress tracking (mark done, sidebar ✓, continue link, quiz score, export/import code) | tested on phone and desktop sizes, no JS errors |
| Production site https://ai-gateway-course-1.vercel.app | deployed from `main` with root `course-1-ai-engineering/site`, READY |

## 4. Fact checks (versions pinned in `capstone/Directory.Packages.props`)

.NET 10 LTS · Microsoft.Extensions.AI 11.0.1 · OllamaSharp 5.5.2 (Microsoft.Extensions.AI.Ollama is deprecated) · Microsoft.Extensions.AI.OpenAI 11.0.1 · ModelContextProtocol 2.4.0 · Microsoft.Agents.AI 1.28.0 · OpenTelemetry 1.21.0 · xunit 2.9.3. These were checked against the package feeds while building; `lab.cs outdated` reports drift later. The MCP spec version is 2026-07-28. Security content uses the OWASP LLM Top 10, 2026 edition, and the OWASP Agentic Top 10.

## 5. Problems found and fixed while building

1. **File-based apps failed** with "Reflection-based serialization has been disabled". Fix: added `#:property PublishAot=false` to the Module 00 and 01 snippets (EN and ES), plus a troubleshooting row.
2. **Prices keyed by model id** (`qwen3:1.7b`): the `:` is the .NET config separator, so `costUsd` came back null. Fix: prices became a list of `{ Model, ... }` entries.
3. **Mobile overflow hidden by the check itself.** Long bare URLs (Module 01) and long code words in quiz options (Module 02) made pages wider than the phone, so the browser zoomed out. The old check compared `scrollWidth` with `innerWidth`, which grows with the zoom. Fix: wrap long words; the check now compares with the device width.
4. **`verify` tested stale builds** because copied files kept their old timestamps. Fix: touch files after copying.
5. **Cross-lab dependency:** `UntrustedContent.Wrap` was a Lab 10 TODO but Lab 08 needed it. Fix: it is now provided code.
6. **Folder collision between courses:** Course 1 lived at the repo root, and Course 3's branch also uses `tools/` at the root, so `dotnet run tools/lab.cs` failed on the wrong branch. Fix: Course 1 moved to `course-1-ai-engineering/`, and the README tells learners to stay on `main`.
7. **Spanish site details:** the header said "Course 1" on Spanish pages, and sidebar titles showed literal backticks. Both fixed.
8. **Build artifacts committed** (`.whl` files): removed and ignored.
9. **Broken link in design.md** to `capstone/CAPSTONE.md` (the file is `CAPSTONE.md`). Fixed.
10. **`/no_think` stopped working.** Re-running the Module 01 experiment showed that current Ollama ignores the `/no_think` prompt switch: qwen3:1.7b used 188 output tokens without it and 267 with it, and still thought both times. The request flag works: 10 tokens with MEAI's `ChatOptions.Reasoning = new() { Effort = ReasoningEffort.None }` (OllamaSharp maps it) and 69 with `reasoning_effort: "none"` on the OpenAI-compatible endpoint. Fix: Module 01 (EN/ES) teaches `Reasoning`; the gateway's provided pipeline turns thinking off by default for Ollama providers (new `Thinking` provider setting, documented in CAPSTONE.md); `/no_think` was removed from the curl examples, `requests.http`, the live test and the Python live script.

## 6. Known gaps and risks

- The Module 01 `experiment.cs` snippet makes 15 live calls and takes a few minutes on a CPU. On a slow laptop the thinking calls can hit OllamaSharp's 100 s timeout; troubleshooting covers this.
- A harmless VSTest warning appears in some test runs.
- The LLM judge in the evals is lenient with a 1.7B model; Module 09 discusses this and asks the learner to calibrate it.
- `research/report.md` and `design.md` are English only (the lessons, quizzes, flashcards and capstone summary are bilingual).
- Site progress lives in browser storage only; clearing site data erases it (the home page offers a progress code as a backup).
- Not checked here: Windows and macOS paths (CI and this check ran on Linux), and the optional paid cloud steps.
