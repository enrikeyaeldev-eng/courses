# The reading site

**Live: https://ai-gateway-courses.vercel.app** — redeploys on every push to `main`.

One static site for **all three courses**, in English and Spanish, built to be read on a phone.
It replaces the two separate per-course sites: one build command, one deployment, one set of
navigation, quizzes, flashcards and glossary across the whole series.

```bash
cd site && npm ci && npm test
```

`npm test` builds into `site/dist/` and then checks the result. Open `site/dist/index.html`, or:

```bash
npm run serve
```

## Deploying to Vercel

Already deployed as the Vercel project **`ai-gateway-courses`** (Root Directory `site`,
production branch `main`). To set it up again elsewhere: import the repository and set
**Root Directory** to `site`. `vercel.json` already sets the install command, build command and
output directory, so there is nothing else to configure.
No environment variables, no secrets, no paid services. Every push to `main` redeploys.

## What goes in, and what never does

**In:** lesson Markdown, study plans, diagnostics, the capstone contract, quizzes, flashcards,
the glossary, lab hints, and each course's design and research documents.

**Never in:** lab solutions, answer keys, the gateway source, the test suites, flags or secrets.
Two things enforce this rather than good intentions:

- `lib/leaks.mjs` scans everything in `dist/` for flag-, key- and solution-shaped content and
  **fails the build** if it finds any.
- The Markdown link rewriter refuses to link to `solutions/`, `labs/*/solution/` or `work/`;
  those references render as plain text.

Anything in the repository that is code rather than reading (a `.cs` file, a manifest, a script)
is linked out to GitHub instead of being copied in.

## What the site checks before it ships

`npm run check` (part of `npm test`) fails on any of these:

| Check | Why |
|---|---|
| Every internal link resolves to a real file | a dead link on a phone is a dead end |
| `en/` and `es/` have the same page set | neither language quietly loses a page |
| No secret- or solution-shaped content in `dist/` | see above |
| No unbreakable word wide enough to overflow a 360px screen | the reason phones zoom out |
| Every page has a `<title>`, a viewport meta and an `html lang` | basic accessibility and SEO |
| `data/*.json` parse and are non-empty | the structured exports stay usable |

The browser checks (no JS errors, no horizontal overflow at iPhone-13 and 1366×900 sizes,
quiz/flashcards/glossary/progress all working) were run with Playwright during the rebuild;
`site-ci.yml` runs the static checks on every push.

## Figures

Seven hand-drawn SVG figures live in `lib/figures.mjs`, attached to pages by `PLACEMENTS` in the
same file rather than written into the course Markdown — so the courses stay readable as plain
Markdown on GitHub and keep working with their own builders.

Each one exists because the mechanism is **spatial, proportional or set-shaped**, which is exactly
what a flowchart cannot draw. The course's own Mermaid sequence diagrams (the tool-calling loop, the
structured-output repair round trip, the MCP exchange) and its architecture and module maps are good
at their job and were left alone.

| Figure | Where | What a flowchart could not show |
|---|---|---|
| `context-budget` | C1 M01 *(replaces a Mermaid flowchart)* | that the window is **one fixed width** input and output share, drawn to scale |
| `lethal-trifecta` | C1 M10 *(replaces a Mermaid flowchart)*, C3 M04 | that **any two are safe** — a Venn claim, so a Venn |
| `chunk-overlap` | C1 M08 | the shared tail, to scale, with a sentence surviving the cut |
| `pipeline-order` | C1 M07 | the cache's **U-turn**: a hit never reaches cost tracking |
| `one-channel` | C3 M03 | what you picture vs. the single token stream the model gets |
| `indirect-injection` | C3 M04 | that attacker and victim are separated **in time** |
| `probe-timeline` | C2 M4 | that the three probes watch **different windows** |

Mechanics: no `<script>`, `<style>` or `<foreignObject>` inside the SVG; strokes and text inherit the
page colour through CSS classes, so light and dark both work from one drawing; marker ids are
namespaced per figure so two figures on a page cannot collide; every figure is a `<figure>` with a
`<figcaption>` and an `aria-label` carrying the same claim. Below 560px the widest figures scroll
rather than shrink below legible type.

**The build fails if a figure finds no anchor**, in either language — so renaming a heading cannot
silently drop a diagram.

## Structured data for other uses

The build also writes machine-readable copies, both languages in one file, for anything else
you want to do with the material — an audio review app, an Anki import, a phone widget:

| File | Contents |
|---|---|
| `dist/data/quiz.json` | every retrieval question, with `course`, `module`, `type`, options and answers |
| `dist/data/flashcards.json` | every flashcard front/back |
| `dist/data/glossary.json` | every glossary term |
| `dist/data/courses.json` | the course, module and lab index with hour estimates |

## How it is put together

```text
site/
  build.mjs          renders every page
  check.mjs          checks the built site
  lib/sources.mjs    reads the three courses, normalises them into one model
  lib/ui.mjs         every string the shell shows, in both languages
  lib/leaks.mjs      the "never publish this" scanner
  kit/               the shared design kit (copied from shared/site-kit — do not edit here)
    kit.mjs            page shell, sidebar, lesson panels, code blocks (Shiki, at build time)
    kit.css            the design system: type, colour, light and dark, phone first
    kit.js             menu, progress, copy buttons, quiz and flashcard engines
  assets/site.css    the few styles only this site needs (course cards, glossary, figures)
  assets/app.js      wires the kit's quiz, flashcards and mixed review to this site's data
```

The look is shared by every reading site in the repository. Change it in `shared/site-kit/`,
then run `node shared/site-kit/sync.mjs` from the repository root to copy it here; CI fails if
the copy is stale. Fonts (Newsreader, IBM Plex Sans, JetBrains Mono) load from Google Fonts.

All three courses ship their own lesson Markdown and are published as written. Each one keeps
its own layout, and `lib/sources.mjs` has one loader per course that maps it onto the shared page
model — Course 1's `course/modules/*/README{,.es}.md`, Course 2's `content/{en,es}/*.md`, and
Course 3's front-matter'd `content/{en,es}/*.md`. Quizzes and flashcards arrive in three different
JSON shapes and are normalised in the same place, which is why one mixed review can interleave all
three.

Progress — modules marked done, quiz scores, flashcard schedule, where you left off — is kept
in `localStorage` in the reader's own browser. Nothing is sent anywhere, there are no cookies
and no analytics. The home page offers a progress code to carry it to another device.
