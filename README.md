# Courses: AI Engineering in .NET series

**English** · [Español](README.es.md)

Three self-paced courses that share one capstone project: an **AI gateway** built in .NET.
Course 1 builds it, Course 2 deploys and operates it, Course 3 attacks and secures it.

## Read online

All three courses are one site, in English and Spanish, built to be read on a phone:

**→ [https://ai-gateway-courses.vercel.app](https://ai-gateway-courses.vercel.app)** — all three courses, English and Spanish, built for a phone.

It redeploys on every push to `main`. The source is in [`site/`](site/); build it yourself with `cd site && npm ci && npm test`.

Lessons, quizzes, flashcards, the glossary and lab hints are all there. The labs themselves run
on your own machine.

## The three courses

| Course | Folder | State | Minimum path |
|---|---|---|---|
| 1 — AI engineering in .NET: build the gateway | [`course-1-ai-engineering/`](course-1-ai-engineering/README.md) | Ready: 12 modules + 3 extensions, graded labs, CI | ≈ 53 h · about 4 weeks at 12–18 h/week |
| 2 — Platform engineering: deploy and run it | [`course-2-platform/`](course-2-platform/README.md) | Content complete: 13 modules, 43 labs, bilingual lessons, quizzes and flashcards | ≈ 63 h · 3.5–5 weeks at 12–18 h/week |
| 3 — Securing AI systems: attack and secure it | [`course-3-security/`](course-3-security/README.md) | Ready: 13 modules, 12 labs, deterministic security tests, CI | ≈ 46 h · 3–4 weeks at 12–18 h/week |

An independent review of all three is in [`evaluation/`](evaluation/independent-review.md).

## Start with Course 1

```bash
git clone https://github.com/enrikeyaeldev-eng/courses.git
```

```bash
cd courses/course-1-ai-engineering
```

```bash
dotnet run tools/lab.cs -- doctor
```

Then follow [`course-1-ai-engineering/README.md`](course-1-ai-engineering/README.md).

## Cost

Free. Everything runs locally on free local models (Ollama). The only paid steps are optional,
clearly labelled, and carry a cost estimate: Course 1's extension E3 (AWS Bedrock, ≈ US$0.05–0.50)
and Course 2's module M9 (AWS, ≈ US$1–2), which is not built yet.

> Stay on the `main` branch. The `claude/...` branches are work in progress and contain different files.
