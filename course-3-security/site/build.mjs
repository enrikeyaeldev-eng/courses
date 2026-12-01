// Builds the reading site into site/dist from ../content (EN + ES). No .NET, Docker, Ollama or secrets needed.
// Publishes ONLY: content/{en,es}/*.md, content/quizzes/*.json, content/glossary.json, content/diagnostic.json,
// and labs/*/hints.{en,es}.md. Lab solutions, answer keys and the gateway are never copied.
import { readFileSync, writeFileSync, mkdirSync, readdirSync, rmSync, existsSync } from "node:fs";
import { join, dirname, basename } from "node:path";
import { fileURLToPath } from "node:url";
import { marked } from "marked";

const here = dirname(fileURLToPath(import.meta.url));
const root = join(here, "..");
const content = join(root, "content");
const dist = join(here, "dist");
const LANGS = ["en", "es"];
const UI = {
  en: { lang: "English", other: "Español", quiz: "Quiz", flashcards: "Flashcards", hints: "Hints", glossary: "Glossary", plan: "Study plan",
        home: "Home", check: "Check", next: "Next", show: "Show answer", knew: "I knew it", again: "Again", score: "Score",
        quizIntro: "Answer from memory first, then check. Retrieval is what makes it stick.", flip: "Tap the card to flip it.",
        hintsIntro: "Open one hint at a time — try for a few more minutes before opening the next.", modules: "Modules", correct: "Correct", wrong: "Not quite", model: "Model answer", yours: "Your answer" },
  es: { lang: "Español", other: "English", quiz: "Quiz", flashcards: "Tarjetas", hints: "Pistas", glossary: "Glosario", plan: "Plan de estudio",
        home: "Inicio", check: "Revisar", next: "Siguiente", show: "Ver respuesta", knew: "Lo sabía", again: "Repasar", score: "Puntaje",
        quizIntro: "Responde primero de memoria y luego revisa. Recordar es lo que fija el aprendizaje.", flip: "Toca la tarjeta para voltearla.",
        hintsIntro: "Abre una pista a la vez — intenta unos minutos más antes de abrir la siguiente.", modules: "Módulos", correct: "Correcto", wrong: "No exactamente", model: "Respuesta modelo", yours: "Tu respuesta" },
};

function frontMatter(src) {
  const m = src.match(/^---\n([\s\S]*?)\n---\n/);
  if (!m) return { meta: {}, body: src };
  const meta = Object.fromEntries(m[1].split("\n").map(l => l.split(/:\s(.*)/s)).filter(p => p.length >= 2).map(([k, v]) => [k.trim(), v.trim()]));
  return { meta, body: src.slice(m[0].length) };
}
const esc = s => s.replace(/[&<>"]/g, c => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;" })[c]);

const css = `
:root{--bg:#fbfbf8;--fg:#1d2126;--muted:#5d6670;--accent:#0b6bcb;--card:#fff;--border:#dde1e6;--code:#f2f4f7;--ok:#1a7f37;--bad:#c4321f}
@media (prefers-color-scheme:dark){:root{--bg:#14171a;--fg:#e6e9ec;--muted:#9aa4ae;--accent:#5aa9ff;--card:#1c2024;--border:#2d333a;--code:#22272d;--ok:#4cc26b;--bad:#ff7b67}}
*{box-sizing:border-box}html{-webkit-text-size-adjust:100%}
body{margin:0;background:var(--bg);color:var(--fg);font:17px/1.6 system-ui,-apple-system,"Segoe UI",Roboto,sans-serif}
header{position:sticky;top:0;z-index:5;background:var(--card);border-bottom:1px solid var(--border)}
.bar{max-width:820px;margin:0 auto;padding:10px 16px;display:flex;gap:10px;align-items:center;flex-wrap:wrap}
.bar a{color:var(--fg);text-decoration:none;font-weight:600}.bar .sp{flex:1}
.langbtn{border:1px solid var(--accent);color:var(--accent)!important;border-radius:999px;padding:6px 14px;min-height:40px;display:inline-flex;align-items:center}
nav.mods{max-width:820px;margin:0 auto;padding:6px 16px 10px;display:flex;gap:6px;overflow-x:auto;-webkit-overflow-scrolling:touch}
nav.mods a{flex:0 0 auto;font-size:14px;padding:6px 10px;border-radius:8px;border:1px solid var(--border);color:var(--fg);text-decoration:none}
nav.mods a.cur{background:var(--accent);color:#fff;border-color:var(--accent)}
main{max-width:820px;margin:0 auto;padding:16px 16px 64px;overflow-wrap:anywhere}
h1{font-size:1.6em;line-height:1.25}h2{margin-top:1.8em}a{color:var(--accent)}
pre{background:var(--code);padding:12px;border-radius:8px;overflow-x:auto;font-size:14px;max-width:100%}
code{background:var(--code);padding:1px 5px;border-radius:4px;font-size:.9em;overflow-wrap:anywhere}pre code{padding:0;overflow-wrap:normal}
.tbl{overflow-x:auto;-webkit-overflow-scrolling:touch;margin:1em 0}table{border-collapse:collapse;min-width:100%;font-size:15px}
th,td{border:1px solid var(--border);padding:6px 8px;text-align:left;vertical-align:top}
blockquote{margin:1em 0;padding:8px 14px;border-left:4px solid var(--accent);background:var(--card);border-radius:0 8px 8px 0}
.foot{margin-top:3em;padding-top:1em;border-top:1px solid var(--border);display:flex;gap:12px;flex-wrap:wrap}
.card{background:var(--card);border:1px solid var(--border);border-radius:12px;padding:16px;margin:12px 0}
button{font:inherit;min-height:44px;padding:8px 16px;border-radius:10px;border:1px solid var(--accent);background:var(--accent);color:#fff;cursor:pointer}
button.sec{background:transparent;color:var(--accent)}.opt{display:block;width:100%;text-align:left;margin:6px 0;background:var(--card);color:var(--fg);border-color:var(--border)}
.opt.ok{border-color:var(--ok);outline:2px solid var(--ok)}.opt.bad{border-color:var(--bad);outline:2px solid var(--bad)}
textarea{width:100%;min-height:90px;font:inherit;padding:8px;border-radius:8px;border:1px solid var(--border);background:var(--bg);color:var(--fg)}
.fc{min-height:180px;display:flex;align-items:center;justify-content:center;text-align:center;font-size:1.1em;cursor:pointer;user-select:none}
details{background:var(--card);border:1px solid var(--border);border-radius:10px;padding:10px 14px;margin:8px 0}summary{cursor:pointer;font-weight:600;min-height:32px}
.muted{color:var(--muted)}
@media (max-width:640px){header{position:static}body{font-size:16px}}`;

const pages = {}; // lang -> [{slug,title,nav}]
function layout(lang, slug, title, body, extraScript = "") {
  const t = UI[lang], other = lang === "en" ? "es" : "en";
  const mods = pages[lang].filter(p => /^M\d\d/.test(p.slug))
    .map(p => `<a href="${p.slug}.html"${p.slug === slug ? ' class="cur"' : ""}>${esc(p.nav)}</a>`).join("");
  return `<!doctype html><html lang="${lang}"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>${esc(title)}</title><meta name="description" content="Securing AI Systems — Course 3"><style>${css}</style></head><body>
<header><div class="bar"><a href="index.html">🛡️ ${t.home}</a><a href="quiz.html">${t.quiz}</a><a href="flashcards.html">${t.flashcards}</a><a href="hints.html">${t.hints}</a><a href="glossary.html">${t.glossary}</a><span class="sp"></span>
<a class="langbtn" href="../${other}/${slug}.html" onclick="try{localStorage.setItem('lang','${other}')}catch(e){}" aria-label="${UI[other].lang}">${lang === "en" ? "ES" : "EN"} · ${UI[other].lang}</a></div>
<nav class="mods" aria-label="${t.modules}">${mods}</nav></header><main>${body}</main>
<script>try{localStorage.setItem('lang','${lang}')}catch(e){}</script>${extraScript}</body></html>`;
}

function renderMd(md) {
  let html = marked.parse(md, { gfm: true });
  html = html.replace(/<table>/g, '<div class="tbl"><table>').replace(/<\/table>/g, "</table></div>");
  html = html.replace(/href="([A-Za-z0-9\-]+)\.md"/g, 'href="$1.html"');
  return html;
}

rmSync(dist, { recursive: true, force: true });
for (const lang of LANGS) {
  mkdirSync(join(dist, lang), { recursive: true });
  pages[lang] = readdirSync(join(content, lang)).filter(f => f.endsWith(".md")).sort().map(f => {
    const { meta } = frontMatter(readFileSync(join(content, lang, f), "utf8"));
    return { slug: basename(f, ".md"), title: meta.title ?? f, nav: meta.nav ?? f };
  });
}

// Data for quizzes / flashcards (structured, reusable e.g. for audio review).
mkdirSync(join(dist, "data"), { recursive: true });
const quizzes = readdirSync(join(content, "quizzes")).filter(f => f.endsWith(".json")).sort()
  .map(f => JSON.parse(readFileSync(join(content, "quizzes", f), "utf8")));
writeFileSync(join(dist, "data", "quizzes.json"), JSON.stringify(quizzes));
writeFileSync(join(dist, "data", "glossary.json"), readFileSync(join(content, "glossary.json"), "utf8"));
writeFileSync(join(dist, "data", "diagnostic.json"), readFileSync(join(content, "diagnostic.json"), "utf8"));

for (const lang of LANGS) {
  const t = UI[lang];
  for (const p of pages[lang]) {
    const { body } = frontMatter(readFileSync(join(content, lang, p.slug + ".md"), "utf8"));
    let html = renderMd(body);
    if (/^M\d\d/.test(p.slug)) html += `<div class="foot"><a href="quiz.html#${p.slug.slice(0, 3)}">📝 ${t.quiz} ${p.slug.slice(0, 3)}</a><a href="hints.html">💡 ${t.hints}</a></div>`;
    writeFileSync(join(dist, lang, p.slug + ".html"), layout(lang, p.slug, p.title, html));
  }

  // Hints page (progressive <details>); solutions are never published.
  let hints = `<h1>💡 ${t.hints}</h1><p class="muted">${t.hintsIntro}</p>`;
  for (const dir of readdirSync(join(root, "labs")).sort()) {
    const f = join(root, "labs", dir, `hints.${lang}.md`);
    if (!existsSync(f)) continue;
    hints += `<h2>${esc(dir)}</h2>`;
    for (const sec of readFileSync(f, "utf8").split(/^## /m).filter(s => s.trim())) {
      const [head, ...rest] = sec.split("\n");
      hints += `<details><summary>${esc(head)}</summary>${renderMd(rest.join("\n"))}</details>`;
    }
  }
  writeFileSync(join(dist, lang, "hints.html"), layout(lang, "hints", t.hints, hints));

  const appData = `<script>const LANG=${JSON.stringify(lang)},UI=${JSON.stringify(t)};</script>`;
  writeFileSync(join(dist, lang, "quiz.html"), layout(lang, "quiz", t.quiz,
    `<h1>📝 ${t.quiz}</h1><p class="muted">${t.quizIntro}</p><div id="app"></div>`, appData + `<script src="../quiz.js"></script>`));
  writeFileSync(join(dist, lang, "flashcards.html"), layout(lang, "flashcards", t.flashcards,
    `<h1>🃏 ${t.flashcards}</h1><p class="muted">${t.flip}</p><div id="app"></div>`, appData + `<script src="../flashcards.js"></script>`));
}

writeFileSync(join(dist, "quiz.js"), readFileSync(join(here, "quiz.js"), "utf8"));
writeFileSync(join(dist, "flashcards.js"), readFileSync(join(here, "flashcards.js"), "utf8"));
writeFileSync(join(dist, "index.html"), `<!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Securing AI Systems</title>
<script>var l;try{l=localStorage.getItem('lang')}catch(e){}if(!l){l=(navigator.language||'en').toLowerCase().startsWith('es')?'es':'en'}location.replace(l+'/index.html');</script></head>
<body><p><a href="en/index.html">English</a> · <a href="es/index.html">Español</a></p></body></html>`);

// Safety net: refuse to publish anything that looks like a secret or a solution.
const leaks = [];
const walk = d => readdirSync(d, { withFileTypes: true }).forEach(e => {
  const p = join(d, e.name);
  if (e.isDirectory()) return walk(p);
  const s = readFileSync(p, "utf8");
  if (/FLAG\{L\d\d[a-z]?-[0-9a-f]{12}\}|REFERENCE SOLUTION|demo-bedrock-key|svc-directory-godmode|install-secret"?\s*:/.test(s)) leaks.push(p);
});
walk(dist);
if (leaks.length) { console.error("Refusing to publish — secret/solution-like content found in:", leaks); process.exit(1); }
console.log(`Built ${LANGS.map(l => pages[l].length).join(" + ")} pages (+ quiz, flashcards, hints per language) into site/dist`);
