# Module 09 — Evals: measuring whether outputs are good

**English** · [Español](README.es.md)

**Time:** ~5 h (two sessions) · **Steps:** 09.1 code-based evaluators (≈1.5 h) · 09.2 LLM-as-judge (≈1.5 h) · 09.3 runner and regression gate (≈1 h) · live run (≈1 h)

## Warm-up

1. Why does the RAG service skip the model call when nothing is retrieved? 2. What does a citation `[7]` with 4 sources mean? 3. *Interleaved:* which pipeline stage would you check first if the gateway's bill doubled? (Module 07.)

## Why it matters

You changed a prompt. Is the system better or worse? Without evals you are guessing, and with non-deterministic models you can't eyeball it. Evals are the most requested "new" skill in AI-engineer job posts (≈56% in one 2026 sample; [research §4](../../../research/report.md#4-what-employers-ask-for)). They turn prompt work into engineering: change, measure, keep or revert.

## Predict first

Your judge model grades two answers, A and B. It picks A. You swap the order and ask again. How often do you think a small judge model changes its mind?

## Concepts

### Start from real failures (error analysis)

Practitioners' consistent advice (Husain & Shankar's evals work; [research C5](../../../research/report.md#existing-courses)): **look at your data first.** Read 20–50 real outputs, write down what goes wrong in plain words, and group the problems. Each group becomes a check. Don't start from generic metrics like "helpfulness 1–10".

### Three kinds of checks, cheapest first

| Kind | Examples | Cost | Use for |
|---|---|---|---|
| **Code-based** | valid JSON, required fields, contains "429", no email in summary, citations exist | Free, instant, deterministic | Everything they can express. Most checks should be these |
| **LLM-as-judge** | "Does the answer say the budget resets on the 1st (UTC)?" | A model call per case | Meaning that code can't check: faithfulness, tone, completeness |
| **Human review** | You read and label | Your time | Building the dataset, and calibrating the judge |

### LLM-as-judge and its limits

Zheng et al. (2023) found strong judges agree with humans about as often as humans agree with each other (>80%). They also measured **position bias** (preferring the first or second answer), **verbosity bias** (preferring longer answers) and **self-preference** (a model favouring its own style). Mitigations:

- **Binary, specific rubrics** ("passes only if it mentions the Retry-After header"), not 1–10 scores. Easier for models *and* humans to agree on.
- **Swap the order** in pairwise comparisons, and count disagreement as a tie (step 09.2).
- **Fail closed**: an unparseable judge reply is a fail, never a pass.
- **Check the judge**: label ~50 outputs yourself and measure agreement before you trust it. Use a judge from a *different* model family when you can.
- Small local judges (like our 1.7B model) are noisy. They're fine for learning the mechanics, not for decisions that matter.

### Regression gates

Run the eval suite on every prompt or model change, in CI, and fail the build when the pass rate drops below a threshold. Keep the threshold realistic: chasing 100% on a non-deterministic system leads to overfitting the dataset. Track the trend instead.

```mermaid
flowchart LR
  PR[Prompt or model change] --> Run[EvalRunner over datasets]
  Run --> Code[Code checks] --> Score
  Run --> Judge[LLM judge] --> Score
  Score[Pass rate] --> Gate{>= threshold?}
  Gate -- yes --> Merge
  Gate -- no --> Fix[Look at failing cases]
```

**Production library:** `Microsoft.Extensions.AI.Evaluation` (+ `.Quality`, `.Reporting`) gives you ready-made evaluators (relevance, groundedness, completeness…), response caching for cheap re-runs, and HTML reports. After this lab you'll understand what it does under the hood.

## Lab

- **09.1** `evals/AiGateway.Evals/Evaluators.cs` — contains / JSON / citations.
- **09.2** `evals/AiGateway.Evals/LlmJudge.cs` — judge with a binary verdict, and pairwise with order swapping.
- **09.3** `evals/AiGateway.Evals/EvalRunner.cs` — run, score, aggregate. A case that checks nothing fails (that's a dataset bug).

```bash
dotnet run tools/lab.cs -- check 09
```

### The live eval (≈ 5–15 min on a laptop, free)

```bash
dotnet run --project capstone/evals/AiGateway.Evals -- all --threshold 0.6
```

Read every FAIL. Is it the model, your prompt, your retrieval, or a bad test case? Fix **one** thing (for example the triage prompt's summary-language rule from Module 03), re-run, and compare. That's the whole loop. Save each run's output (`… > evals-YYYY-MM-DD.txt`) so you can compare runs over time.

## Agent drill 09

Go back to Module 03's drill: give your agent the triage prompt to "improve". Now *measure* both prompts with the triage suite (run each twice: results vary). Keep the better one only if the difference is bigger than the run-to-run noise.

## Retrieval check and flashcards

- Answer the questions in [quiz.md](quiz.md) from memory before opening the answers (or use the quiz on the course website).
- Add this module's flashcards: in Anki, search `tag:m09` in the imported deck and unsuspend, or review them on the website.
- Next session, start with the warm-up questions of the next module: they revisit this one.

## Going further

- Husain, *Your AI product needs evals*: https://hamel.dev/blog/posts/evals/ and the *Evals FAQ*: https://hamel.dev/blog/posts/evals-faq/
- Microsoft.Extensions.AI.Evaluation: https://learn.microsoft.com/dotnet/ai/evaluation/libraries
- Zheng et al. (2023), *Judging LLM-as-a-Judge*: https://arxiv.org/abs/2306.05685
