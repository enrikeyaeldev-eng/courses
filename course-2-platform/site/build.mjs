// Builds the Course 2 reading material into a static site: dist/en/... and dist/es/...
// Only the Markdown lessons, the quizzes and the flashcards go in. Never lab solutions, hidden tests or code.
//   npm run build        → dist/   (deploy the folder anywhere: Vercel, Netlify, GitHub Pages)
import { marked } from "marked";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const SITE = path.dirname(fileURLToPath(import.meta.url));
const ROOT = path.resolve(SITE, "..");
const DIST = path.join(SITE, "dist");
const REPO_BLOB = process.env.REPO_BLOB_URL ?? "https://github.com/enrikeyaeldev-eng/courses/blob/main/course-2-platform";
const MERMAID = "https://cdn.jsdelivr.net/npm/mermaid@12.2.0/dist/mermaid.esm.min.mjs";
const LANGS = ["en", "es"];

const UI = {
  en: {
    home: "Home", flashcards: "Flashcards", review: "Mixed review", capstone: "Capstone contract", design: "Design & evidence",
    quiz: "Retrieval quiz", warmup: "Warm-up (earlier modules)", check: "Retrieval check (this module)", modules: "Modules", brand: "Platform Engineering · Course 2",
    other: "Español", otherShort: "ES", untranslated: "Esta página solo está en inglés. This page is only available in English.",
    quizIntro: "Answer from memory first, then reveal the answer and grade yourself honestly. A wrong answer now means better memory later.",
    skip: "Skip to content", labsLocal: "Labs run on your computer with the course CLI (course start / check / hint). This site is for reading and review.",
  },
  es: {
    home: "Inicio", flashcards: "Tarjetas", review: "Repaso mixto", capstone: "Contrato del proyecto final", design: "Diseño y evidencia",
    quiz: "Práctica de recuperación", warmup: "Calentamiento (módulos anteriores)", check: "Preguntas de repaso (este módulo)", modules: "Módulos", brand: "Ingeniería de plataformas · Curso 2",
    other: "English", otherShort: "EN", untranslated: "Esta página aún no está traducida al español. Se muestra la versión en inglés.",
    quizIntro: "Responde primero de memoria, luego abre la respuesta y califícate con honestidad. Equivocarte ahora significa recordar mejor después.",
    skip: "Saltar al contenido", labsLocal: "Los labs se hacen en tu computadora con el CLI del curso (course start / check / hint). Este sitio es para leer y repasar.",
  },
};

// ---------------------------------------------------------------- pages
const lessons = fs.readdirSync(path.join(ROOT, "content/en")).filter((f) => f.endsWith(".md")).sort().map((f) => f.replace(/\.md$/, ""));
const quizData = JSON.parse(fs.readFileSync(path.join(ROOT, "content/data/quizzes.json"), "utf8"));
const cardData = JSON.parse(fs.readFileSync(path.join(ROOT, "content/data/flashcards.json"), "utf8")).cards;
const quizFor = (lesson) => quizData.pages.find((p) => p.page === lesson);

// Each page: slug, English source and Spanish source (null = English only, shown with a banner).
const pages = [
  { slug: "", en: "README.md", es: "README.es.md" },
  { slug: "capstone", en: "CAPSTONE.md", es: "CAPSTONE.es.md" },
  { slug: "design", en: "design.md", es: null },
  { slug: "research", en: "research/report.md", es: null },
  ...lessons.map((l) => ({ slug: `modules/${l}`, en: `content/en/${l}.md`, es: `content/es/${l}.md`, lesson: l })),
];

// source file (repo-relative) -> slug
const srcToSlug = new Map();
for (const p of pages) {
  srcToSlug.set(p.en, p.slug);
  if (p.es) srcToSlug.set(p.es, p.slug);
}

// ---------------------------------------------------------------- helpers
const esc = (s) => s.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;").replace(/"/g, "&quot;");
const slugify = (text) => text.toLowerCase().replace(/<[^>]+>/g, "").replace(/&[a-z#0-9]+;/g, "").replace(/[^\p{L}\p{N}\s-]/gu, "").trim().replace(/\s/g, "-");
const depth = (slug) => (slug === "" ? 0 : slug.split("/").length);
// URL from page (lang, slug) to page (toLang, toSlug), relative so the site works under any base path.
const rel = (lang, slug, toLang, toSlug) => "../".repeat(depth(slug) + 1) + `${toLang}/` + (toSlug ? `${toSlug}/` : "");
const assets = (slug) => "../".repeat(depth(slug) + 1) + "assets/";
// Lab solutions, hidden tests and checkers stay in the repo: the site never links to them.
const isPrivate = (target) => /(^|\/)(solution|hidden)(\/|$)/.test(target) || /(^|\/)check\.sh$/.test(target);
const inline = (md) => marked.parseInline(md ?? "", { gfm: true });

function rewriteHref(href, fromSrc, lang, slug) {
  if (/^(https?:|mailto:|#)/.test(href)) return { href };
  const [p, anchor] = href.split("#");
  const target = path.posix.normalize(path.posix.join(path.posix.dirname(fromSrc), p)).replace(/\/$/, "");
  if (isPrivate(target)) return { href: null };
  const known = srcToSlug.get(target) ?? srcToSlug.get(`${target}/README.md`);
  if (known !== undefined) return { href: rel(lang, slug, lang, known) + (anchor ? `#${anchor}` : "") };
  return { href: `${REPO_BLOB}/${target}${anchor ? `#${anchor}` : ""}` }; // code, labs, data files: open on GitHub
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

function stripFrontMatter(md) {
  return md.replace(/^---\n[\s\S]*?\n---\n/, "");
}
function stripLangSwitch(md) {
  // The header has the toggle; drop the "**English** · [Español](…)" line written for GitHub readers.
  return md.replace(/^\s*(\*\*English\*\*|\[English\]\([^)]*\)) · (\*\*Español\*\*|\[Español\]\([^)]*\))\s*$/m, "");
}

function pageTitle(lesson, lang) {
  const md = fs.readFileSync(path.join(ROOT, `content/${lang}/${lesson}.md`), "utf8");
  return md.match(/^title:\s*"?(.+?)"?\s*$/m)?.[1] ?? md.match(/^# (.+)$/m)?.[1] ?? lesson;
}

function nav(lang, slug) {
  const t = UI[lang];
  const link = (s, label) => `<a href="${rel(lang, slug, lang, s)}"${s === slug ? ' aria-current="page"' : ""}>${label}</a>`;
  const mods = lessons.map((l) => `<li>${link(`modules/${l}`, esc(pageTitle(l, lang)))}</li>`).join("");
  return `<nav class="side" aria-label="${t.modules}"><ul>
    <li>${link("", t.home)}</li><li>${link("flashcards", t.flashcards)}</li><li>${link("review", t.review)}</li>
    <li>${link("capstone", t.capstone)}</li><li>${link("design", t.design)}</li></ul>
    <p class="nav-h">${t.modules}</p><ul>${mods}</ul></nav>`;
}

function layout({ lang, slug, title, body }) {
  const t = UI[lang];
  const other = lang === "en" ? "es" : "en";
  return `<!doctype html>
<html lang="${lang}">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>${esc(title.replace(/`/g, ""))} · ${t.brand}</title>
<link rel="stylesheet" href="${assets(slug)}style.css">
<script>try{localStorage.setItem("course.lang","${lang}")}catch(e){}</script>
</head>
<body>
<a class="skip" href="#main">${t.skip}</a>
<header class="top">
  <button class="menu" aria-expanded="false" aria-controls="side" type="button" aria-label="${t.modules}">☰</button>
  <a class="brand" href="${rel(lang, slug, lang, "")}">${t.brand}</a>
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
const json = (v) => JSON.stringify(v).replace(/</g, "\\u003c");
// Questions and cards keep Markdown (inline code); the build renders it to HTML once.
const qItem = (q, lang, extra = {}) => ({ id: q.id, qh: inline(q[lang].q), ah: inline(q[lang].a), ...extra });

// ---------------------------------------------------------------- build
fs.rmSync(DIST, { recursive: true, force: true });
fs.mkdirSync(path.join(DIST, "assets"), { recursive: true });
fs.mkdirSync(path.join(DIST, "data"), { recursive: true });
for (const f of fs.readdirSync(path.join(SITE, "assets"))) fs.copyFileSync(path.join(SITE, "assets", f), path.join(DIST, "assets", f));
// Structured data for other uses (e.g. Anki, audio review): questions and cards in both languages.
fs.copyFileSync(path.join(ROOT, "content/data/quizzes.json"), path.join(DIST, "data/quizzes.json"));
fs.copyFileSync(path.join(ROOT, "content/data/flashcards.json"), path.join(DIST, "data/flashcards.json"));

let count = 0;
for (const lang of LANGS) {
  const t = UI[lang];
  for (const p of pages) {
    const fallback = lang === "es" && !p.es;
    const file = lang === "es" && p.es ? p.es : p.en;
    const md = stripLangSwitch(stripFrontMatter(fs.readFileSync(path.join(ROOT, file), "utf8")));
    const title = md.match(/^# (.+)$/m)?.[1] ?? "Course 2";
    let body = "";
    if (fallback) body += `<p class="banner">${t.untranslated}</p>`;
    if (p.lesson) body += `<p class="banner">${t.labsLocal}</p>`;
    body += renderMarkdown(md, file, lang, p.slug);
    const qz = p.lesson && quizFor(p.lesson);
    const hasQuiz = qz && qz.warmup.length + qz.check.length > 0;
    if (hasQuiz) body += `<p class="cta"><a class="button" href="${rel(lang, p.slug, lang, `${p.slug}/quiz`)}">${t.quiz} →</a></p>`;
    write(lang, p.slug, layout({ lang, slug: p.slug, title, body }));
    count++;

    if (hasQuiz) {
      const qslug = `${p.slug}/quiz`;
      const name = pageTitle(p.lesson, lang);
      const groups = [
        { title: t.warmup, items: qz.warmup.map((q) => qItem(q, lang)) },
        { title: t.check, items: qz.check.map((q) => qItem(q, lang)) },
      ].filter((g) => g.items.length);
      const qbody = `<h1>${t.quiz}: ${esc(name)}</h1><p>${t.quizIntro}</p>
<div class="quiz" data-lang="${lang}"></div>
<script type="application/json" id="quiz-data">${json(groups)}</script>
<p><a href="${rel(lang, qslug, lang, p.slug)}">← ${esc(name)}</a></p>`;
      write(lang, qslug, layout({ lang, slug: qslug, title: `${t.quiz}: ${name}`, body: qbody }));
      count++;
    }
  }

  // Flashcards (Leitner spaced review in the browser; progress stored locally on the device, shared across languages).
  const cards = cardData.map((c) => ({ id: c.id, module: c.module, fh: inline(c[lang].q), bh: inline(c[lang].a) }));
  write(lang, "flashcards", layout({
    lang, slug: "flashcards", title: t.flashcards,
    body: `<h1>${t.flashcards}</h1><div class="cards" data-lang="${lang}"></div>
<script type="application/json" id="card-data">${json(cards)}</script>`,
  }));
  // Mixed (interleaved) review across modules: every retrieval-check question.
  const all = quizData.pages.flatMap((pg) => pg.check.map((q) => qItem(q, lang, { module: pg.module })));
  write(lang, "review", layout({
    lang, slug: "review", title: t.review,
    body: `<h1>${t.review}</h1><div class="mixed" data-lang="${lang}"></div>
<script type="application/json" id="quiz-data">${json(all)}</script>`,
  }));
  count += 2;
}

// Root: send the visitor to their language (saved choice → browser language → English).
fs.writeFileSync(path.join(DIST, "index.html"), `<!doctype html><html><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1"><title>Platform Engineering Course</title>
<script>var l;try{l=localStorage.getItem("course.lang")}catch(e){}if(l!=="en"&&l!=="es"){l=(navigator.language||"en").toLowerCase().startsWith("es")?"es":"en"}location.replace(l+"/")</script>
</head><body><p><a href="en/">English</a> · <a href="es/">Español</a></p></body></html>`);

console.log(`Built ${count} pages in ${path.relative(process.cwd(), DIST) || "dist"}/ (languages: ${LANGS.join(", ")})`);
