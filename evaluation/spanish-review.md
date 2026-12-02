# Spanish review — all three courses and the site

**Date:** 2026-12-02 · **Reviewer:** third (final) review pass, not a builder · **Reader assumed:** a working
developer in Mexico who also reads English.

Nobody had judged the Spanish before this pass. This file records what was read, what was measured, what was fixed,
and what is left as a proposal for the maintainer.

## Verdict

**The Spanish is good: natural, Mexican, technically precise.** It does not read like translated English. It uses the
register a Mexican developer writes in (*laptop, celular, correr, checar, costo, "vas a ver", "a las 3 a. m."*,
comma as the thousands separator), with no Spain-Spanish forms anywhere (*ordenador, fichero, vosotros, móvil, vale*
as filler: 0 hits across ≈ 57,000 words). Technical English terms are kept on purpose and glossed on first use, as
Course 1's README promises.

It had **one real false friend repeated in six places** (fixed), **content silently missing from one README** (fixed),
**an English banner on Spanish pages** (fixed), and a handful of **cross-course term inconsistencies** (proposed below,
not changed, because each one is a style decision for the series).

## How it was checked

| Check | Method | Scope |
|---|---|---|
| Read closely for idiom, calques and false friends | read by a reviewer | 17 pages and data files (list below) |
| Spain-Spanish forms | regex scan | every Spanish file in the three courses and `site/lib` |
| Calques and false friends | regex scan for 28 known patterns (*hace sentido, aplicar para, remover, soportar, eventualmente, asumir, redactar…*), each hit read in context | same |
| Lost content | for 118 EN/ES file pairs: word ratio, headings, code blocks, list items, table rows | every lesson, README, CAPSTONE and hints pair |
| Quiz grading in Spanish | Course 1: the shared answer index was applied to the Spanish options and all 34 multiple-choice answers compared by meaning with the English ones. Course 2: all 109 questions checked for identical keys and option counts. Course 3: every `{en, es}` pair checked for the same shape | all quiz data |
| Term consistency across courses | counted English vs Spanish variants of 40 terms per course (code removed first) | all Spanish text + Spanish quiz/flashcard fields |

**Pages read closely (17):** C1 `README.es.md`, `CAPSTONE.es.md`, `course/modules/08-rag/README.es.md`, `course/data/quiz.json`
(Spanish fields) · C2 `README.es.md`, `CAPSTONE.es.md`, `content/es/03-kubernetes.md`, `content/data/quizzes.json` (structure) ·
C3 `README.es.md`, `content/es/index.md`, `M01-foundations.md`, `M04-indirect-injection.md`, `study-plan.md`, `own-gateway.md`,
`content/quizzes/M07.json`, `labs/L07-data-protection/hints.es.md` · `site/lib/ui.mjs` (every Spanish UI string).

## Fixed in this pass

| Where | Problem | Fix |
|---|---|---|
| C3 `content/es/M04-indirect-injection.md:13`, `:79`; `own-gateway.md` (L07 row); `content/quizzes/M07.json:31`; `flashcards/deck-es.tsv:39`; `labs/L07-data-protection/hints.es.md:5`, `:11` | **False friend.** *redactar / redacción* means *to write / wording* in Spanish, not *to redact*. "la redacción de enlaces" read as "the writing of links"; "Redacta valores, no líneas" as "write values, not lines". | *ocultar / ocultamiento*, which is what Course 1 already uses (`PiiRedactor` → "ocultar datos personales"). The one correct use, "cambia la redacción de la página" (= rewording), was kept. The Anki deck was regenerated with `./course flashcards` and matches. |
| C3 `README.es.md` | **Lost content.** The 13-row module table ("Vas a…"), the CLI summary and the licence were missing, with no pointer to them. (A pointer to the English repository map existed and is kept.) | Translated and added. |
| `site/lib/ui.mjs:24`, `:81` | **English on Spanish pages.** The "not translated yet" strings were swapped, so the 8 Spanish pages that fall back to English (design, research, verification pages) showed *"This page is only available in English for now."* | Swapped back; the Spanish pages now say *"Esta página aún no está traducida al español…"*. |
| C1 and C3 READMEs (both languages) | Pointed Spanish readers to the superseded per-course sites. | Now point to `https://ai-gateway-courses.vercel.app/es/c1/` and `/es/c3/`. |

## Checked and fine

- **Spanish quizzes grade correctly.** Course 1's 34 multiple-choice answers: the Spanish option at the shared answer index
  says the same thing as the English one in every case. Course 2 (109 questions) and Course 3 (13 files): identical keys,
  option counts and answer positions in both languages. Short-answer model answers match in meaning in every sampled item.
- **No other lost content.** Of 118 EN/ES pairs, only 5 differ structurally. Course 1 `CAPSTONE.es.md` and Course 2
  `CAPSTONE.es.md` condense the long configuration and endpoint tables *on purpose* and link to the English table
  with a working anchor. Course 2 `README.es.md` omits only the maintainer section. Course 2 `labs/9.2-aws-eks/hints.es.md`
  (0.93 word ratio) has the same three hints, just tighter. Course 3's README was the one real gap (fixed above).
- **Spanish is usually 5–15 % longer than the English**, as expected; no page is suspiciously short.

## Term list — where the courses disagree

Counts are occurrences in Spanish text (code blocks and inline code removed). "EN / ES" = the English term kept vs a
Spanish rendering.

| Concept | Course 1 | Course 2 | Course 3 | Proposal |
|---|---|---|---|---|
| tenant | "clientes" (`quiz.json:595`, q05-29) | — | "inquilino" ×23, "tenant" ×12 (`content/es/M07-data-protection.md:5`, `:9`) | **"tenant"** (glossed once as *"tenant (cliente u organización aislada)"*). *Inquilino* is a calque Mexican developers rarely use, and *cliente* collides with "API client" in Course 1. |
| lethal trifecta | "el lethal trifecta" (`modules/10-security/README.es.md:34`, `:36`; `CAPSTONE.es.md`) | — | "la tríada letal (*lethal trifecta*)" (`M04-indirect-injection.md:22`) | **"la tríada letal (*lethal trifecta*)"** in both. Course 1's masculine "el lethal trifecta" also reads oddly. |
| flashcards | "tarjetas" ×38 | "flashcards" ×10 | mixed (2 / 4) | **"tarjetas"**: the site's own UI says *Tarjetas*. |
| chunk | "chunk" ×12, "fragmento" ×6 (glossed on purpose) | — | "fragmento" ×1 | Keep Course 1's "chunk (fragmento)" convention; it is deliberate and glossed. |
| checker | — | "checker" ×23, "verificador" ×1 (`content/es/01-containers.md:74`) | "verificación" | **"verificador"** or "`course check`": *checker* is not a word a Spanish reader has met elsewhere. |
| feedback | "retroalimentación" ×2, "feedback" ×1 | "feedback" ×8 (`00-start-here.md:26`) | — | **"retroalimentación"**, or *"saber en segundos qué está mal"*. Minor. |
| guardrails | — | "guardrails" ×15 (`11-platform.md:7`) | "guardrails" ×9, "salvaguardas" ×2 | Keep "guardrails" (it is the industry term in Mexican job postings) but gloss it once per course: *"guardrails (barreras de protección)"*. |
| API key | "key" / "API key" | "API key" ×5 | "llave de API" ×9 | Either is fine in Mexico; pick one. **"API key"** matches the code and Courses 1–2. |
| logs | "logs" ×10, "registros" ×7 | "logs" ×17, "registros" ×4 | "logs" ×15, "registros" ×4 | Consistent enough: "logs" for the files, "registrar" for the verb. No change. |
| deployment / despliegue | — | "Deployment" (the K8s object) ×17, "despliegue" ×13 | "despliegue" | Correct as is: the capitalised object name stays English, the act is *despliegue*. |
| lab | "lab" ×43, "laboratorio" ×39 | "lab" ×129 | "lab" ×26 | **"lab"** everywhere; Course 1 alternates within the same page. |

## Stylistic proposals (not changed — the maintainer's call)

| Where | Current | Why | Suggested |
|---|---|---|---|
| C1 `README.es.md:5` | "un servicio en .NET 10 que **se sienta entre** las aplicaciones y los proveedores" | calque of *sits between* | "que **se ubica entre** las aplicaciones y los proveedores" |
| C1 `README.es.md:5` | "un AI gateway **con forma de producción**" | calque of *production-shaped* | "un AI gateway **como los de producción**" |
| C1 `README.es.md:5` | "**un componente probado a la vez**" | English word order (*one tested component at a time*) | "**componente por componente, cada uno con sus pruebas**" |
| C1 `course/data/quiz.json:1009` (q09-50) | "fallar (**falla cerrada**)" | literal *fail closed*; reads as "closed failure" | "fallar **de forma segura** (*fail closed*)" |
| C1 `course/data/quiz.json:498` (q04-24) | "predecible y **testeable**" | anglicism, though common in Mexican dev slang | "predecible y **fácil de probar**" |
| C1 `modules/03-prompts-structured-streaming/README.es.md:23` | "Usa una estructura **consistente**" | false friend: *consistente* = solid/thick | "Usa una estructura **coherente**" (or "siempre la misma estructura") |
| C2 `content/es/11-platform.md:71` | "Es el camino **soportado** más fácil" | *soportar* = to put up with | "Es el camino **con soporte oficial** más fácil" |
| C2 `content/es/00-start-here.md:26` | "Recibir **feedback** en segundos" | see term list | "Saber en segundos qué está mal" |

## What was not checked

- Spoken-language quality for audio review (the JSON exports are meant for it; no TTS run).
- Every Spanish page line by line: 17 were read closely; the rest were covered only by the automated scans above.
- The CLI's Spanish messages beyond the ones met while running `course doctor`, `submit`, `attack` and `flashcards`.
