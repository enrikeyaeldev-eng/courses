# Site kit: the series' shared design system

One look for every course's reading site: layout, typography, colours, lesson panels, code blocks, quiz,
flashcards and progress. Each course only supplies its content and its accent colour (`data-course` 1 blue-violet,
2 green, 3 red).

| File | What it is |
|---|---|
| `kit.css` | All styles. Phone first; the sidebar appears from 1000px, the "On this page" list from 1240px. Light and dark. |
| `kit.js` | Browser behaviour: menu drawer, copy buttons, reading progress, "On this page" highlight, progress (stored only in the browser), quiz runner, flashcards. |
| `kit.mjs` | Build helpers: code highlighting (Shiki), lesson panels from known headings ("Why it matters", "Predict first", "Lab"…), page shell, navigation, home hero, module map. |

**Fonts:** Newsreader (headings), IBM Plex Sans (text) and JetBrains Mono (code), loaded from Google Fonts.

## Changing it

Edit the files here, then copy them into every course site and rebuild:

```bash
node shared/site-kit/sync.mjs
```

Each site keeps its own copy in `site/kit/`, because Vercel builds a course's `site/` folder on its own. CI runs
`sync.mjs --check` and fails if a copy is out of date.
