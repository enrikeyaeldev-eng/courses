// Builds the course reading material into a static site: dist/en/... and dist/es/...
// Only Markdown lessons, quizzes and flashcards go in. Never solutions, tests or code.
//   npm run build        → dist/   (deploy the folder anywhere: Vercel, Netlify, GitHub Pages)
import { marked } from "marked";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const SITE = path.dirname(fileURLToPath(import.meta.url));
const ROOT = path.resolve(SITE, "..");
const DIST = path.join(SITE, "dist");
const REPO_BLOB = process.env.REPO_BLOB_URL ?? "https://github.com/enrikeyaeldev-eng/courses/blob/main/course-1-ai-engineering";
const MERMAID = "https://cdn.jsdelivr.net/npm/mermaid@12.2.0/dist/mermaid.esm.min.mjs";
const LANGS = ["en", "es"];

const UI = {
  en: {
    home: "Home", plan: "Study plan", diagnostic: "Diagnostic", flashcards: "Flashcards", review: "Mixed review", capstone: "Capstone",
    quiz: "Retrieval quiz", modules: "Modules", brand: "AI Gateway · Course 1", other: "Español", otherShort: "ES", untranslated: "This page has not been translated to English yet.",
    englishOnly: "Esta página solo está en inglés por ahora.", quizIntro: "Answer from memory first — then check. Wrong answers now mean better memory later.",
    lab: "The lab is done on your computer: see the module's Lab section.", skip: "Skip to content",
  },
  es: {
    home: "Inicio", plan: "Plan de estudio", diagnostic: "Diagnóstico", flashcards: "Tarjetas", review: "Repaso mixto", capstone: "Proyecto final",
    quiz: "Práctica de recuperación", modules: "Módulos", brand: "AI Gateway · Curso 1", other: "English", otherShort: "EN", untranslated: "Esta página aún no está traducida al español. Se muestra la versión en inglés.",
    englishOnly: "This page is only available in English for now.", quizIntro: "Responde primero de memoria y después comprueba. Equivocarte ahora significa recordar mejor después.",
    lab: "El laboratorio se hace en tu computadora: ve la sección Lab del módulo.", skip: "Saltar al contenido",
  },
};

// ---------------------------------------------------------------- pages
const modulesDir = path.join(ROOT, "course", "modules");
const moduleDirs = fs.readdirSync(modulesDir).filter((d) => fs.statSync(path.join(modulesDir, d)).isDirectory()).sort((a, b) => {
  const ext = (x) => (x.startsWith("e") ? 1 : 0);
  return ext(a) - ext(b) || a.localeCompare(b);
});

const pages = [
  { slug: "", src: "README.md" },
  { slug: "study-plan", src: "course/study-plan.md" },
  { slug: "diagnostic", src: "course/diagnostic.md" },
  { slug: "capstone", src: "CAPSTONE.md" },
  { slug: "design", src: "design.md" },
  { slug: "research", src: "research/report.md" },
  ...moduleDirs.map((d) => ({ slug: `modules/${d}`, src: `course/modules/${d}/README.md`, module: d.split("-")[0].toUpperCase().replace(/^E/, "E") })),
];
const quizData = JSON.parse(fs.readFileSync(path.join(ROOT, "course/data/quiz.json"), "utf8"));
const cardData = JSON.parse(fs.readFileSync(path.join(ROOT, "course/data/flashcards.json"), "utf8"));

// source file (repo-relative, en or es variant) -> slug
const srcToSlug = new Map();
for (const p of pages) {
  srcToSlug.set(p.src, p.slug);
  srcToSlug.set(p.src.replace(/\.md$/, ".es.md"), p.slug);
}
for (const d of moduleDirs) {
  srcToSlug.set(`course/modules/${d}/quiz.md`, `modules/${d}/quiz`);
  srcToSlug.set(`course/modules/${d}/quiz.es.md`, `modules/${d}/quiz`);
}

// ---------------------------------------------------------------- helpers
const esc = (s) => s.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;").replace(/"/g, "&quot;");
const slugify = (text) => text.toLowerCase().replace(/<[^>]+>/g, "").replace(/[^\p{L}\p{N}\s-]/gu, "").trim().replace(/\s/g, "-");
const depth = (slug) => (slug === "" ? 0 : slug.split("/").length);
// URL from page (lang, slug) to page (toLang, toSlug), relative so the site works under any base path.
const rel = (lang, slug, toLang, toSlug) => "../".repeat(depth(slug) + 1) + `${toLang}/` + (toSlug ? `${toSlug}/` : "");
const assets = (slug) => "../".repeat(depth(slug) + 1) + "assets/";

function rewriteHref(href, fromSrc, lang, slug) {
  if (/^(https?:|mailto:|#)/.test(href)) return { href };
  const [p, anchor] = href.split("#");
  const target = path.posix.normalize(path.posix.join(path.posix.dirname(fromSrc), p)).replace(/\/$/, "");
  if (target.startsWith("solutions") || target.startsWith("tools/grading")) return { href: null }; // never link to solutions from the site
  const known = srcToSlug.get(target) ?? srcToSlug.get(`${target}/README.md`);
  if (known !== undefined) return { href: rel(lang, slug, lang, known) + (anchor ? `#${anchor}` : "") };
  return { href: `${REPO_BLOB}/${target}${anchor ? `#${anchor}` : ""}` }; // code, data files: open on GitHub
}

function renderMarkdown(md, fromSrc, lang, slug) {
  const seen = new Map();
  const renderer = new marked.Renderer();
  renderer.code = ({ text, lang: codeLang }) =>
    codeLang === "mermaid" ? `<pre class="mermaid">${esc(text)}</pre>` : `<pre><code${codeLang ? ` class="language-${esc(codeLang)}"` : ""}>${esc(text)}</code></pre>`;
  renderer.heading = function ({ tokens, depth: d }) {
    const inner = this.parser.parseInline(tokens);
    let id = slugify(inner);
    const n = seen.get(id) ?? 0;
    seen.set(id, n + 1);
    if (n) id = `${id}-${n}`;
    return `<h${d} id="${id}">${inner}</h${d}>`;
  };
  renderer.link = function ({ href, title, tokens }) {
    const text = this.parser.parseInline(tokens);
    const r = rewriteHref(href, fromSrc, lang, slug);
    if (r.href === null) return `<span class="nolink">${text}</span>`;
    const ext = /^https?:/.test(r.href) ? ' target="_blank" rel="noopener"' : "";
    return `<a href="${esc(r.href)}"${title ? ` title="${esc(title)}"` : ""}${ext}>${text}</a>`;
  };
  renderer.image = ({ href, text }) => `<img src="${esc(href)}" alt="${esc(text)}" loading="lazy">`;
  const html = marked.parse(md, { renderer, gfm: true });
  return html.replace(/<table>/g, '<div class="table-wrap"><table>').replace(/<\/table>/g, "</table></div>");
}

function stripLangSwitch(md) {
  // The header has the toggle; drop the "**English** · [Español](…)" line written for GitHub readers.
  return md.replace(/^\s*(\*\*English\*\*|\[English\]\([^)]*\)) · (\*\*Español\*\*|\[Español\]\([^)]*\))\s*$/m, "");
}

function nav(lang, slug) {
  const t = UI[lang];
  const link = (s, label) => `<a href="${rel(lang, slug, lang, s)}"${s === slug ? ' aria-current="page"' : ""}>${label}</a>`;
  const mods = moduleDirs
    .map((d) => {
      const title = moduleTitle(d, lang);
      return `<li>${link(`modules/${d}`, esc(title).replace(/`([^`]+)`/g, "<code>$1</code>"))}</li>`;
    })
    .join("");
  return `<nav class="side" aria-label="${t.modules}"><ul>
    <li>${link("", t.home)}</li><li>${link("study-plan", t.plan)}</li><li>${link("diagnostic", t.diagnostic)}</li>
    <li>${link("flashcards", t.flashcards)}</li><li>${link("review", t.review)}</li><li>${link("capstone", t.capstone)}</li></ul>
    <p class="nav-h">${t.modules}</p><ul>${mods}</ul></nav>`;
}

const titleCache = new Map();
function moduleTitle(d, lang) {
  const key = `${d}:${lang}`;
  if (titleCache.has(key)) return titleCache.get(key);
  const file = sourceFor(`course/modules/${d}/README.md`, lang).file;
  const h1 = fs.readFileSync(path.join(ROOT, file), "utf8").match(/^# (.+)$/m)?.[1] ?? d;
  const short = h1.replace(/^(Module|Módulo|Extension|Extensión)\s+/, "");
  titleCache.set(key, short);
  return short;
}

function sourceFor(src, lang) {
  if (lang === "es") {
    const es = src.replace(/\.md$/, ".es.md");
    if (fs.existsSync(path.join(ROOT, es))) return { file: es, fallback: false };
    return { file: src, fallback: true };
  }
  return { file: src, fallback: false };
}

function layout({ lang, slug, title, body, extraHead = "" }) {
  const t = UI[lang];
  const other = lang === "en" ? "es" : "en";
  return `<!doctype html>
<html lang="${lang}">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>${esc(title.replace(/`/g, ""))} · ${UI[lang].brand}</title>
<link rel="stylesheet" href="${assets(slug)}style.css">
<script>try{localStorage.setItem("course.lang","${lang}")}catch(e){}</script>
${extraHead}
</head>
<body>
<a class="skip" href="#main">${t.skip}</a>
<header class="top">
  <button class="menu" aria-expanded="false" aria-controls="side" type="button">☰</button>
  <a class="brand" href="${rel(lang, slug, lang, "")}">${UI[lang].brand}</a>
  <a class="lang" href="${rel(lang, slug, other, slug)}" hreflang="${other}" data-lang="${other}" aria-label="${t.other}">${t.otherShort}</a>
</header>
<div class="wrap">
<div id="side">${nav(lang, slug)}</div>
<main id="main">${body}</main>
</div>
<script src="${assets(slug)}app.js" defer></script>
<script type="module">
if (document.querySelector("pre.mermaid")) {
  const { default: mermaid } = await import("${MERMAID}");
  mermaid.initialize({ startOnLoad: false, theme: matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "default" });
  await mermaid.run({ querySelector: "pre.mermaid" });
}
</script>
</body>
</html>`;
}

function write(lang, slug, html) {
  const dir = path.join(DIST, lang, slug);
  fs.mkdirSync(dir, { recursive: true });
  fs.writeFileSync(path.join(dir, "index.html"), html);
}

// ---------------------------------------------------------------- build
fs.rmSync(DIST, { recursive: true, force: true });
fs.mkdirSync(path.join(DIST, "assets"), { recursive: true });
fs.mkdirSync(path.join(DIST, "data"), { recursive: true });
for (const f of fs.readdirSync(path.join(SITE, "assets"))) fs.copyFileSync(path.join(SITE, "assets", f), path.join(DIST, "assets", f));
// Structured data for other uses (e.g. audio review): questions and cards in both languages.
fs.copyFileSync(path.join(ROOT, "course/data/quiz.json"), path.join(DIST, "data/quiz.json"));
fs.copyFileSync(path.join(ROOT, "course/data/flashcards.json"), path.join(DIST, "data/flashcards.json"));

let count = 0;
for (const lang of LANGS) {
  const t = UI[lang];
  for (const p of pages) {
    const { file, fallback } = sourceFor(p.src, lang);
    let md = stripLangSwitch(fs.readFileSync(path.join(ROOT, file), "utf8"));
    const title = md.match(/^# (.+)$/m)?.[1] ?? "Course";
    let body = "";
    if (fallback) body += `<p class="banner">${t.untranslated}</p>`;
    body += renderMarkdown(md, file, lang, p.slug);
    if (p.module && quizData.some((q) => q.module === p.module)) {
      body += `<p class="cta"><a class="button" href="${rel(lang, p.slug, lang, `${p.slug}/quiz`)}">${t.quiz} →</a></p>`;
    }
    write(lang, p.slug, layout({ lang, slug: p.slug, title, body }));
    count++;

    if (p.module && quizData.some((q) => q.module === p.module)) {
      const qslug = `${p.slug}/quiz`;
      const items = quizData.filter((q) => q.module === p.module).map((q) => ({ id: q.id, type: q.type, answer: q.answer, ...q[lang] }));
      const qbody = `<h1>${t.quiz}: ${esc(moduleTitle(p.slug.split("/")[1], lang))}</h1><p>${t.quizIntro}</p>
<div class="quiz" data-lang="${lang}"></div>
<script type="application/json" id="quiz-data">${JSON.stringify(items).replace(/</g, "\\u003c")}</script>
<p><a href="${rel(lang, qslug, lang, p.slug)}">← ${esc(moduleTitle(p.slug.split("/")[1], lang))}</a></p>`;
      write(lang, qslug, layout({ lang, slug: qslug, title: t.quiz, body: qbody }));
      count++;
    }
  }

  // Flashcards (spaced review in the browser; progress stored locally on the device).
  const cards = cardData.map((c) => ({ id: c.id, module: c.module, ...c[lang] }));
  write(lang, "flashcards", layout({
    lang, slug: "flashcards", title: t.flashcards,
    body: `<h1>${t.flashcards}</h1><div class="cards" data-lang="${lang}"></div>
<script type="application/json" id="card-data">${JSON.stringify(cards).replace(/</g, "\\u003c")}</script>`,
  }));
  // Mixed (interleaved) review across modules.
  const all = quizData.map((q) => ({ id: q.id, module: q.module, type: q.type, answer: q.answer, ...q[lang] }));
  write(lang, "review", layout({
    lang, slug: "review", title: t.review,
    body: `<h1>${t.review}</h1><div class="mixed" data-lang="${lang}"></div>
<script type="application/json" id="quiz-data">${JSON.stringify(all).replace(/</g, "\\u003c")}</script>`,
  }));
  count += 2;
}

// Root: send the visitor to their language (saved choice → browser language → English).
fs.writeFileSync(path.join(DIST, "index.html"), `<!doctype html><html><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1"><title>AI Gateway Course</title>
<script>var l;try{l=localStorage.getItem("course.lang")}catch(e){}if(!l){l=(navigator.language||"en").toLowerCase().startsWith("es")?"es":"en"}location.replace(l+"/")</script>
</head><body><p><a href="en/">English</a> · <a href="es/">Español</a></p></body></html>`);

console.log(`Built ${count} pages in ${path.relative(process.cwd(), DIST) || "dist"}/ (languages: ${LANGS.join(", ")})`);
