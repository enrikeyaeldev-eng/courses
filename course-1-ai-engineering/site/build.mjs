// Builds the course reading material into a static site: dist/en/... and dist/es/...
// Only Markdown lessons, quizzes and flashcards go in. Never solutions, tests or code.
//   npm run build        → dist/   (deploy the folder anywhere: Vercel, Netlify, GitHub Pages)
import { marked } from "marked";
import { codeBlock, enhance, esc, slugify, navHtml, pager, hero, moduleGrid, tocHtml, page, splitTitle } from "./kit/kit.mjs";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const SITE = path.dirname(fileURLToPath(import.meta.url));
const ROOT = path.resolve(SITE, "..");
const DIST = path.join(SITE, "dist");
const REPO_BLOB = process.env.REPO_BLOB_URL ?? "https://github.com/enrikeyaeldev-eng/courses/blob/main/course-1-ai-engineering";
const LANGS = ["en", "es"];

const UI = {
  en: {
    home: "Home", plan: "Study plan", diagnostic: "Diagnostic", flashcards: "Flashcards", review: "Mixed review", capstone: "Capstone",
    quiz: "Retrieval quiz", modules: "Modules", brand: "AI Gateway · Course 1", other: "Español", otherShort: "ES", untranslated: "This page has not been translated to English yet.",
    englishOnly: "Esta página solo está en inglés por ahora.", quizIntro: "Answer from memory first — then check. Wrong answers now mean better memory later.",
    lab: "The lab is done on your computer: see the module's Lab section.", skip: "Skip to content",
    series: "AI Gateway series", name: "Build the gateway", start: "Start here", practice: "Practice", extensions: "Extensions",
    menu: "Open the course menu", contents: "Contents", prev: "Previous", next: "Next", pagerLabel: "Lessons", onPage: "On this page",
    startCta: "Start Module 00", planCta: "See the study plan", map: "The course, module by module", module: "Module", of: "of", quizCta: "Test yourself: retrieval quiz",
    stats: [["Modules", "12 + 3"], ["Minimum path", "~53 h"], ["Cost", "Free"]],
    howto: [["Read on any device", "Lessons work on your phone. Read on the train, practise at your desk."], ["Do the labs at a computer", "Each module has a hands-on lab you run with .NET on your laptop."], ["Practise to remember", "Short quizzes and flashcards bring it back over the following days."]],
    extension: "Extension", optional: "optional", mixedIntro: "10 random questions from the modules you pick. Mixing topics trains you to choose the right technique.",
    cardsIntro: "Cards you mark Good come back after 1, 3, 7, 16 and 35 days. Again = later in this session.",
  },
  es: {
    home: "Inicio", plan: "Plan de estudio", diagnostic: "Diagnóstico", flashcards: "Tarjetas", review: "Repaso mixto", capstone: "Proyecto final",
    quiz: "Práctica de recuperación", modules: "Módulos", brand: "AI Gateway · Curso 1", other: "English", otherShort: "EN", untranslated: "Esta página aún no está traducida al español. Se muestra la versión en inglés.",
    englishOnly: "This page is only available in English for now.", quizIntro: "Responde primero de memoria y después comprueba. Equivocarte ahora significa recordar mejor después.",
    lab: "El laboratorio se hace en tu computadora: ve la sección Lab del módulo.", skip: "Saltar al contenido",
    series: "Serie AI Gateway", name: "Construye el gateway", start: "Empieza aquí", practice: "Practica", extensions: "Extensiones",
    menu: "Abrir el menú del curso", contents: "Contenido", prev: "Anterior", next: "Siguiente", pagerLabel: "Lecciones", onPage: "En esta página",
    startCta: "Empezar el Módulo 00", planCta: "Ver el plan de estudio", map: "El curso, módulo por módulo", module: "Módulo", of: "de", quizCta: "Ponte a prueba: práctica de recuperación",
    stats: [["Módulos", "12 + 3"], ["Ruta mínima", "~53 h"], ["Costo", "Gratis"]],
    howto: [["Lee en cualquier dispositivo", "Las lecciones funcionan en el celular. Lee en el camino y practica en tu escritorio."], ["Haz los labs en una computadora", "Cada módulo tiene un laboratorio práctico que corres con .NET en tu laptop."], ["Practica para recordar", "Quizzes cortos y tarjetas te lo traen de vuelta en los días siguientes."]],
    extension: "Extensión", optional: "opcional", mixedIntro: "10 preguntas al azar de los módulos que elijas. Mezclar temas te entrena a elegir la técnica correcta.",
    cardsIntro: "Las tarjetas que marcas Bien regresan después de 1, 3, 7, 16 y 35 días. Otra vez = más tarde en esta sesión.",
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
  renderer.code = ({ text, lang: codeLang }) => codeBlock(text, codeLang);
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
    const external = /^https?:/.test(r.href);
    const cls = !external ? "" : r.href.startsWith("https://github.com/") ? ' class="gh"' : ' class="ext"';
    const ext = external ? ' target="_blank" rel="noopener"' : "";
    return `<a href="${esc(r.href)}"${cls}${title ? ` title="${esc(title)}"` : ""}${ext}>${text}</a>`;
  };
  renderer.image = ({ href, text }) => `<img src="${esc(href)}" alt="${esc(text)}" loading="lazy">`;
  return marked.parse(md, { renderer, gfm: true });
}

function stripLangSwitch(md) {
  // The header has the toggle; drop the "**English** · [Español](…)" line written for GitHub readers.
  return md.replace(/^\s*(\*\*English\*\*|\[English\]\([^)]*\)) · (\*\*Español\*\*|\[Español\]\([^)]*\))\s*$/gm, "");
}


// ---------------------------------------------------------------- navigation & layout
const isCore = (d) => /^\d/.test(d);
const modNum = (d) => (isCore(d) ? d.split("-")[0] : d.split("-")[0].toUpperCase());
const inlineCode = (s) => esc(s).replace(/`([^`]+)`/g, "<code>$1</code>");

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
// "01 — How LLMs behave in practice" → "How LLMs behave in practice"
const moduleName = (d, lang) => splitTitle(moduleTitle(d, lang)).title;
const moduleHours = (d, lang) => {
  const md = fs.readFileSync(path.join(ROOT, sourceFor(`course/modules/${d}/README.md`, lang).file), "utf8");
  return md.match(/\*\*(?:Time|Tiempo):\*\*\s*([^·\n(]+)/)?.[1]?.trim() ?? "";
};

function sourceFor(src, lang) {
  if (lang === "es") {
    const es = src.replace(/\.md$/, ".es.md");
    if (fs.existsSync(path.join(ROOT, es))) return { file: es, fallback: false };
    return { file: src, fallback: true };
  }
  return { file: src, fallback: false };
}

function nav(lang, slug) {
  const t = UI[lang];
  const href = (s) => rel(lang, slug, lang, s);
  const cur = (s) => s === slug || slug === `${s}/quiz`;
  const item = (s, label, icon) => ({ href: href(s), label, icon, current: s === slug });
  const mod = (d) => ({ href: href(`modules/${d}`), label: inlineCode(moduleName(d, lang)), num: modNum(d), current: cur(`modules/${d}`), module: d, core: isCore(d) });
  return navHtml([
    { label: t.start, items: [item("", t.home, "compass"), item("study-plan", t.plan, "clock"), item("diagnostic", t.diagnostic, "target"), item("capstone", t.capstone, "flask")] },
    { label: t.practice, items: [item("flashcards", t.flashcards, "cards"), item("review", t.review, "layers")] },
    { label: t.modules, items: moduleDirs.filter(isCore).map(mod) },
    { label: t.extensions, items: moduleDirs.filter((d) => !isCore(d)).map(mod) },
  ], t.modules);
}

function layout({ lang, slug, title, body, toc = [], data = {}, bottom, scripts = "" }) {
  const t = UI[lang];
  const other = lang === "en" ? "es" : "en";
  return page({
    lang, course: 1, title: `${title.replace(/`/g, "")} · ${t.brand}`, description: t.series,
    assets: assets(slug), skip: t.skip, menuLabel: t.menu, t,
    head: `<script>try{localStorage.setItem("course.lang","${lang}")}catch(e){}</script>`,
    brand: { href: rel(lang, slug, lang, ""), series: t.series, name: t.name },
    langSwitch: [{ code: lang, current: true }, { code: other, href: rel(lang, slug, other, slug) }].sort((a, b) => a.code.localeCompare(b.code)),
    nav: nav(lang, slug), main: body, toc: tocHtml(toc, t.onPage), data,
    bottom: bottom ?? { home: rel(lang, slug, lang, ""), practice: rel(lang, slug, lang, "flashcards") },
    scripts: `<script src="${assets(slug)}app.js" defer></script>${scripts}`,
  });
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
for (const f of ["kit.css", "kit.js"]) fs.copyFileSync(path.join(SITE, "kit", f), path.join(DIST, "assets", f));
// Structured data for other uses (e.g. audio review): questions and cards in both languages.
fs.copyFileSync(path.join(ROOT, "course/data/quiz.json"), path.join(DIST, "data/quiz.json"));
fs.copyFileSync(path.join(ROOT, "course/data/flashcards.json"), path.join(DIST, "data/flashcards.json"));

const json = (x) => JSON.stringify(x).replace(/</g, "\\u003c");
let count = 0;
for (const lang of LANGS) {
  const t = UI[lang];
  const modLinks = moduleDirs.map((d) => `modules/${d}`);
  for (const p of pages) {
    const { file, fallback } = sourceFor(p.src, lang);
    let md = stripLangSwitch(fs.readFileSync(path.join(ROOT, file), "utf8"));
    const title = md.match(/^# (.+)$/m)?.[1] ?? "Course";
    const banner = fallback ? `<p class="callout callout--warn"><span>${t.untranslated}</span></p>` : "";

    if (p.slug === "") {
      write(lang, "", layout({ lang, slug: "", title: splitTitle(title).title, body: homePage(lang, md, file), data: { home: "" } }));
      count++;
      continue;
    }

    const hasQuiz = p.module && quizData.some((q) => q.module === p.module);
    const d = p.module ? p.slug.split("/")[1] : null;
    let eyebrow;
    if (d) eyebrow = isCore(d) ? `${t.module} ${modNum(d)} ${t.of} ${modNum(moduleDirs.filter(isCore).at(-1))}` : `${t.extension} ${modNum(d)} · ${t.optional}`;
    const { html, toc } = enhance(renderMarkdown(md, file, lang, p.slug), { eyebrow });
    let body = banner + html;
    let bottom;
    if (d) {
      const i = modLinks.indexOf(p.slug);
      const prevS = modLinks[i - 1], nextS = modLinks[i + 1];
      const lbl = (s) => `${modNum(s.split("/")[1])} · ${inlineCode(moduleName(s.split("/")[1], lang))}`;
      body += `<div class="lesson-end">${hasQuiz ? `<p class="cta"><a class="btn" href="${rel(lang, p.slug, lang, `${p.slug}/quiz`)}">${t.quizCta}</a></p>` : ""}
${pager(prevS && { href: rel(lang, p.slug, lang, prevS), label: lbl(prevS) }, nextS && { href: rel(lang, p.slug, lang, nextS), label: lbl(nextS) }, t)}</div>`;
      bottom = { prev: prevS ? rel(lang, p.slug, lang, prevS) : null, next: nextS ? rel(lang, p.slug, lang, nextS) : null };
    }
    write(lang, p.slug, layout({ lang, slug: p.slug, title, body, toc, data: d ? { module: d, lesson: "" } : {}, bottom }));
    count++;

    if (hasQuiz) {
      const qslug = `${p.slug}/quiz`;
      const items = quizData.filter((q) => q.module === p.module).map((q) => ({ id: q.id, type: q.type, answer: q.answer, ...q[lang] }));
      const qbody = `<header class="page-head"><p class="eyebrow">${t.module} ${modNum(d)}</p><h1>${t.quiz}</h1><p class="lede">${inlineCode(moduleName(d, lang))}</p></header>
<p class="muted">${t.quizIntro}</p>
<div class="quiz" data-module="${d}"></div>
<script type="application/json" id="quiz-data">${json(items)}</script>
<div class="lesson-end">${pager({ href: rel(lang, qslug, lang, p.slug), label: inlineCode(moduleName(d, lang)) }, null, t)}</div>`;
      write(lang, qslug, layout({ lang, slug: qslug, title: `${t.quiz}: ${moduleName(d, lang)}`, body: qbody, data: { module: d } }));
      count++;
    }
  }

  // Flashcards (spaced review in the browser; progress stored locally on the device).
  const cards = cardData.map((c) => ({ id: c.id, module: c.module, ...c[lang] }));
  write(lang, "flashcards", layout({
    lang, slug: "flashcards", title: t.flashcards,
    body: `<header class="page-head"><p class="eyebrow">${t.practice}</p><h1>${t.flashcards}</h1><p class="lede">${t.cardsIntro}</p></header><div class="cards"></div>
<script type="application/json" id="card-data">${json(cards)}</script>`,
  }));
  // Mixed (interleaved) review across modules.
  const all = quizData.map((q) => ({ id: q.id, module: q.module, type: q.type, answer: q.answer, ...q[lang] }));
  write(lang, "review", layout({
    lang, slug: "review", title: t.review,
    body: `<header class="page-head"><p class="eyebrow">${t.practice}</p><h1>${t.review}</h1><p class="lede">${t.mixedIntro}</p></header><div class="mixed"></div>
<script type="application/json" id="quiz-data">${json(all)}</script>`,
  }));
  count += 2;
}

// Home: hero (title, promise, actions, stats, your progress), how-to strip, module map, then the README's own sections.
function homePage(lang, md, file) {
  const t = UI[lang];
  const [intro, ...restParts] = md.split(/^---$/m);
  const rest = restParts.join("---");
  const h1 = intro.match(/^# (.+)$/m)?.[1] ?? "";
  const paras = intro.replace(/^# .+$/m, "").split(/\n\s*\n/).map((x) => x.trim()).filter(Boolean)
    // the site itself is what this paragraph describes, and the language note is about GitHub
    .filter((x) => !/^\*\*(Read it online|Léelo en línea)/.test(x) && !/^> \*\*(About the language|Sobre el idioma)/.test(x));
  const [lede, ...more] = paras;
  const { title, eyebrow } = splitTitle(h1);
  const map = moduleGrid(moduleDirs.map((d) => ({
    href: rel(lang, "", lang, `modules/${d}`), num: modNum(d), label: inlineCode(moduleName(d, lang)), module: d, core: isCore(d),
    meta: [moduleHours(d, lang), isCore(d) ? "" : t.optional].filter(Boolean).join(" · "),
  })), t.map);
  const howto = `<ol class="howto">${t.howto.map(([b, s]) => `<li><span><b>${b}</b>${s}</span></li>`).join("")}</ol>`;
  const restHtml = enhance(renderMarkdown(rest, file, lang, "")).html;
  return hero({
    eyebrow, title: esc(title), lede: renderMarkdown(lede, file, lang, ""),
    actions: [{ href: rel(lang, "", lang, `modules/${moduleDirs[0]}`), label: t.startCta }, { href: rel(lang, "", lang, "study-plan"), label: t.planCta }],
    stats: t.stats.map(([label, value]) => ({ label, value })),
  }) + howto + renderMarkdown(more.join("\n\n"), file, lang, "") + map + `<hr>` + restHtml;
}

// Root: send the visitor to their language (saved choice → browser language → English).
fs.writeFileSync(path.join(DIST, "index.html"), `<!doctype html><html><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1"><title>AI Gateway Course</title>
<script>var l;try{l=localStorage.getItem("course.lang")}catch(e){}if(!l){l=(navigator.language||"en").toLowerCase().startsWith("es")?"es":"en"}location.replace(l+"/")</script>
</head><body><p><a href="en/">English</a> · <a href="es/">Español</a></p></body></html>`);

console.log(`Built ${count} pages in ${path.relative(process.cwd(), DIST) || "dist"}/ (languages: ${LANGS.join(", ")})`);
