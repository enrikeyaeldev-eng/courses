// Builds ONE static reading site for all three AI-gateway courses.
//
//   npm run build   → dist/   (deploy the folder: Vercel, Netlify, GitHub Pages, anything)
//   npm test        → build, then check the result (links, mobile widths, leaks)
//
// What goes in: lesson Markdown, quizzes, flashcards, glossary, lab hints, design and research docs.
// What never goes in: lab solutions, answer keys, tests, gateway source, flags, secrets.
// The build fails if anything secret- or solution-shaped reaches dist/ (see lib/leaks.mjs).
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { marked } from "marked";
import { LANGS, loadCourses, frontMatter, stripLangSwitch } from "./lib/sources.mjs";
import { UI } from "./lib/ui.mjs";
import { scanForLeaks } from "./lib/leaks.mjs";

const SITE = path.dirname(fileURLToPath(import.meta.url));
const REPO = path.resolve(SITE, "..");
const DIST = path.join(SITE, "dist");
const REPO_BLOB =
  process.env.REPO_BLOB_URL ?? "https://github.com/enrikeyaeldev-eng/courses/blob/main";
const MERMAID = "https://cdn.jsdelivr.net/npm/mermaid@12.2.0/dist/mermaid.esm.min.mjs";

const courses = loadCourses(REPO);
const byId = new Map(courses.map((c) => [c.id, c]));

// ---------------------------------------------------------------- text helpers
const esc = (s) => String(s).replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;").replace(/"/g, "&quot;");
const code = (s) => esc(s).replace(/`([^`]+)`/g, "<code>$1</code>");
const slugify = (t) =>
  t.toLowerCase().replace(/<[^>]+>/g, "").replace(/[^\p{L}\p{N}\s-]/gu, "").trim().replace(/\s+/g, "-");

/** Depth of a site path like "c1/m05-mcp/quiz" → 3, used to build relative URLs. */
const depth = (p) => (p === "" ? 0 : p.split("/").length);
/** Relative URL from (lang, from) to (toLang, to). Relative so the site works under any base path. */
const rel = (lang, from, toLang, to) => "../".repeat(depth(from) + 1) + `${toLang}/` + (to ? `${to}/` : "");
const assetUrl = (from, file) => "../".repeat(depth(from) + 1) + "assets/" + file;
const dataUrl = (from, file) => "../".repeat(depth(from) + 1) + "data/" + file;

// ---------------------------------------------------------------- the page table
// Every page on the site, keyed by its site path (lang-independent).
const pages = [];
pages.push({ site: "", kind: "serieshome" });
pages.push({ site: "glossary", kind: "glossary" });
pages.push({ site: "cards", kind: "cards" });
pages.push({ site: "review", kind: "review" });

for (const c of courses) {
  for (const p of c.pages) {
    pages.push({
      ...p,
      course: c.id,
      site: p.slug ? `${c.id}/${p.slug}` : c.id,
      kind: p.kind ?? "markdown",
    });
  }
  if (c.quiz.length) {
    pages.push({ course: c.id, site: `${c.id}/review`, kind: "review", scope: c.id });
    for (const m of [...new Set(c.quiz.map((q) => q.module))]) {
      const lesson = c.pages.find((p) => p.quizModule === m);
      if (lesson) pages.push({ course: c.id, site: `${c.id}/${lesson.slug}/quiz`, kind: "quiz", module: m, lesson: lesson.slug });
    }
  }
  if (c.cards.length) pages.push({ course: c.id, site: `${c.id}/cards`, kind: "cards", scope: c.id });
  if (c.glossary.length) pages.push({ course: c.id, site: `${c.id}/glossary`, kind: "glossary", scope: c.id });
}

// Drop pages whose source file does not exist, and say which. A course that promises a
// document it never wrote should not break the build, but it must not be silent either.
const absent = [];
for (let i = pages.length - 1; i >= 0; i--) {
  const p = pages[i];
  const c = p.course && byId.get(p.course);
  if (!c || !p.en) continue;
  if (!fs.existsSync(path.join(c.root, p.en))) {
    absent.push(`${c.repoDir}/${p.en} (planned page "${p.site}")`);
    pages.splice(i, 1);
    const j = c.pages.findIndex((x) => x.slug === p.slug);
    if (j >= 0) c.pages.splice(j, 1);
  }
}

const pageBySite = new Map(pages.map((p) => [p.site, p]));
// repo-relative source file (either language) → site path, so in-course links keep working
const srcToSite = new Map();
for (const p of pages) {
  const c = p.course && byId.get(p.course);
  if (!c || !p.en) continue;
  srcToSite.set(path.posix.join(c.repoDir, p.en), p.site);
  srcToSite.set(path.posix.join(c.repoDir, p.es ?? p.en.replace(/\.md$/, ".es.md")), p.site);
}

// ---------------------------------------------------------------- markdown → html
const NEVER_LINK = /^(solutions|work|capstone\/.*solution|labs\/[^/]+\/solution|tools\/grading)/;

function rewriteHref(href, fromSrcRepoRel, lang, site) {
  if (/^(https?:|mailto:|tel:|data:|#)/.test(href)) return { href };
  const [p0, anchor] = href.split("#");
  if (!p0) return { href };
  // Course 3 writes its in-site links as *.html; treat them as page names.
  const p = p0.replace(/\.html$/, ".md");
  const target = path.posix.normalize(path.posix.join(path.posix.dirname(fromSrcRepoRel), p)).replace(/\/$/, "");
  const inCourse = target.replace(/^[^/]+\//, "");
  if (NEVER_LINK.test(inCourse)) return { href: null };
  const site2 =
    srcToSite.get(target) ??
    srcToSite.get(`${target}/README.md`) ??
    srcToSite.get(target.replace(/\/(en|es)\//, "/en/"));
  if (site2 !== undefined) return { href: rel(lang, site, lang, site2) + (anchor ? `#${anchor}` : "") };
  return { href: `${REPO_BLOB}/${target}${anchor ? `#${anchor}` : ""}`, external: true };
}

function renderMarkdown(md, fromSrcRepoRel, lang, site) {
  const seen = new Map();
  const r = new marked.Renderer();
  r.code = ({ text, lang: cl }) =>
    cl === "mermaid"
      ? `<pre class="mermaid">${esc(text)}</pre>`
      : `<pre><code${cl ? ` class="language-${esc(cl)}"` : ""}>${esc(text)}</code></pre>`;
  r.heading = function ({ tokens, depth: d }) {
    const inner = this.parser.parseInline(tokens);
    let id = slugify(inner);
    const n = seen.get(id) ?? 0;
    seen.set(id, n + 1);
    if (n) id = `${id}-${n}`;
    return `<h${d} id="${id}">${inner}</h${d}>`;
  };
  r.link = function ({ href, title, tokens }) {
    const text = this.parser.parseInline(tokens);
    const o = rewriteHref(href, fromSrcRepoRel, lang, site);
    if (o.href === null) return `<span class="nolink" title="not published on the reading site">${text}</span>`;
    const ext = o.external || /^https?:/.test(o.href) ? ' target="_blank" rel="noopener"' : "";
    return `<a href="${esc(o.href)}"${title ? ` title="${esc(title)}"` : ""}${ext}>${text}</a>`;
  };
  r.image = ({ href, text }) => `<img src="${esc(href)}" alt="${esc(text)}" loading="lazy">`;
  return marked
    .parse(md, { renderer: r, gfm: true })
    .replace(/<table>/g, '<div class="table-wrap"><table>')
    .replace(/<\/table>/g, "</table></div>");
}

// ---------------------------------------------------------------- navigation
function navHtml(lang, site) {
  const t = UI[lang];
  const cur = pageBySite.get(site);
  const c = cur?.course ? byId.get(cur.course) : null;
  const link = (to, label, extra = "") => {
    const here = to === site;
    return `<a href="${rel(lang, site, lang, to)}"${here ? ' aria-current="page"' : ""}${extra}>${label}</a>`;
  };

  let out = `<nav class="side" aria-label="${t.courses}"><ul class="nav-top">`;
  out += `<li>${link("", "← " + t.home)}</li></ul>`;

  // the three courses, current one expanded
  out += `<p class="nav-h">${t.courses}</p><ul class="nav-courses">`;
  for (const k of courses) {
    const on = k.id === c?.id;
    out += `<li class="${on ? "on" : ""}">${link(k.id, `<b>${k.order}.</b> ${esc(k.title[lang])}`)}</li>`;
  }
  out += `</ul>`;

  if (c) {
    const grp = (name, label) => {
      const items = c.pages.filter((p) => p.group === name && !p.hidden);
      if (!items.length) return "";
      let s = `<p class="nav-h">${label}</p><ul>`;
      for (const p of items) {
        const site2 = p.slug ? `${c.id}/${p.slug}` : c.id;
        const label2 = p.nav ? code(p.nav[lang]) : code(navTitle(c, p, lang));
        s += `<li>${link(site2, label2, p.module ? ` data-module="${c.id}:${p.module}"` : "")}</li>`;
      }
      return s + `</ul>`;
    };
    out += grp("start", t.thisCourse);
    out += grp("modules", t.modules);
    out += grp("extensions", t.extensions);
    // per-course practice
    let prac = "";
    if (c.quiz.length) prac += `<li>${link(`${c.id}/review`, t.review)}</li>`;
    if (c.cards.length) prac += `<li>${link(`${c.id}/cards`, t.cards)}</li>`;
    if (c.glossary.length) prac += `<li>${link(`${c.id}/glossary`, t.glossary)}</li>`;
    if (prac) out += `<p class="nav-h">${t.quiz}</p><ul>${prac}</ul>`;
    out += grp("about", t.about);
  }

  out += `<p class="nav-h">${t.everywhere}</p><ul>
    <li>${link("review", t.review)}</li><li>${link("cards", t.cards)}</li><li>${link("glossary", t.glossary)}</li></ul>`;
  return out + `</nav>`;
}

const titleCache = new Map();
function navTitle(c, p, lang) {
  const key = `${c.id}:${p.slug}:${lang}`;
  if (titleCache.has(key)) return titleCache.get(key);
  let v = p.titleOverride?.[lang] ?? null;
  if (!v && p.en) {
    const { file } = c.pick(p.en, lang);
    const md = frontMatter(fs.readFileSync(path.join(c.root, file), "utf8")).body;
    v = md.match(/^#\s+(.+?)\s*$/m)?.[1] ?? p.slug;
  }
  v = (v ?? p.slug).replace(/^(Module|Módulo|Extension|Extensión)\s+/, "");
  titleCache.set(key, v);
  return v;
}

// ---------------------------------------------------------------- page shell
function layout({ lang, site, title, body, courseId = null, jsonLd = "" }) {
  const t = UI[lang];
  const other = lang === "en" ? "es" : "en";
  const c = courseId ? byId.get(courseId) : null;
  const brand = c ? `${t.brand} · ${c.order}` : t.brand;
  return `<!doctype html>
<html lang="${lang}">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>${esc(String(title).replace(/`/g, ""))} · ${esc(t.brand)}</title>
<meta name="description" content="${esc(t.tagline)}">
<meta name="color-scheme" content="light dark">
<link rel="stylesheet" href="${assetUrl(site, "style.css")}">
<link rel="alternate" hreflang="${other}" href="${rel(lang, site, other, site)}">
<script>try{localStorage.setItem("courses.lang","${lang}")}catch(e){}</script>
${jsonLd}
</head>
<body data-course="${courseId ?? ""}" data-site="${esc(site)}">
<a class="skip" href="#main">${t.skip}</a>
<header class="top">
  <button class="menu" aria-expanded="false" aria-controls="side" type="button" aria-label="${t.modules}">☰</button>
  <a class="brand" href="${rel(lang, site, lang, "")}">${esc(brand)}</a>
  <a class="lang" href="${rel(lang, site, other, site)}" hreflang="${other}" data-lang="${other}" aria-label="${t.other}">${t.otherShort}</a>
</header>
<div class="wrap">
<div id="side">${navHtml(lang, site)}</div>
<main id="main">${body}</main>
</div>
<script src="${assetUrl(site, "app.js")}" defer></script>
<script type="module">
if (document.querySelector("pre.mermaid")) {
  const { default: mermaid } = await import("${MERMAID}");
  mermaid.initialize({ startOnLoad: false, theme: matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "default" });
  try { await mermaid.run({ querySelector: "pre.mermaid" }); } catch (e) {}
}
</script>
</body>
</html>`;
}

function write(lang, site, html) {
  const dir = path.join(DIST, lang, site);
  fs.mkdirSync(dir, { recursive: true });
  fs.writeFileSync(path.join(dir, "index.html"), html);
}

// ---------------------------------------------------------------- body builders
function seriesHome(lang) {
  const t = UI[lang];
  let b = `<h1>${esc(t.brand)}</h1><p class="lede">${esc(t.tagline)}</p>
<div class="home-progress" data-total="${courses.reduce((n, c) => n + c.pages.filter((p) => p.group === "modules").length, 0)}"></div>
<p>${esc(t.seriesOrder)}</p><div class="cards-grid">`;
  for (const c of courses) {
    const mods = c.pages.filter((p) => p.group === "modules").length;
    const labs = c.labs?.length ?? null;
    const badge = c.status === "ready" ? `<span class="badge ok">${t.statusReady}</span>` : `<span class="badge warn">${t.statusPartial}</span>`;
    b += `<a class="course-card" href="${rel(lang, "", lang, c.id)}">
      <span class="num">${c.order}</span>
      <h2>${esc(c.title[lang])} ${badge}</h2>
      <p>${esc(c.subtitle[lang])}</p>
      <p class="meta">${mods} ${t.moduleCount}${labs ? ` · ${labs} ${t.labCount}` : ""} · ${t.minPath} ≈ ${c.hours.min} ${t.hours} · ${esc(c.weeks[lang])} ${t.atPace}</p>
      <span class="course-prog" data-course="${c.id}" data-modules="${mods}"></span>
    </a>`;
  }
  b += `</div>
<h2>${esc(t.everywhere)}</h2>
<div class="row">
  <a class="btn" href="${rel(lang, "", lang, "review")}">${t.review} →</a>
  <a class="btn secondary" href="${rel(lang, "", lang, "cards")}">${t.cards} →</a>
  <a class="btn secondary" href="${rel(lang, "", lang, "glossary")}">${t.glossary} →</a>
</div>
<p class="muted">${esc(t.readingOnly)} <a href="https://github.com/enrikeyaeldev-eng/courses" target="_blank" rel="noopener">${t.repo} →</a></p>`;
  return b;
}

function quizBody(lang, site, page) {
  const t = UI[lang];
  const c = byId.get(page.course);
  const items = c.quiz
    .filter((q) => q.module === page.module)
    .map((q) => ({ id: q.id, type: q.type, answer: q.answer, module: q.module, ...q[lang] }));
  const lessonSite = page.lesson ? `${c.id}/${page.lesson}` : c.id;
  const lessonPage = c.pages.find((p) => p.slug === page.lesson);
  const name = lessonPage ? navTitle(c, lessonPage, lang) : page.module;
  return `<h1>${t.quizFor}: ${code(name)}</h1><p class="muted">${esc(t.quizIntro)}</p>
<div class="quiz" data-lang="${lang}" data-course="${c.id}" data-module="${page.module}"></div>
<script type="application/json" id="quiz-data">${JSON.stringify(items).replace(/</g, "\\u003c")}</script>
<p class="back"><a href="${rel(lang, site, lang, lessonSite)}">← ${t.back} ${code(name)}</a></p>`;
}

function reviewBody(lang, site, page) {
  const t = UI[lang];
  const pool = (page.scope ? [byId.get(page.scope)] : courses).flatMap((c) =>
    c.quiz.map((q) => ({ id: q.id, course: c.id, module: q.module, type: q.type, answer: q.answer, ...q[lang] })),
  );
  const title = page.scope ? `${t.review} · ${esc(byId.get(page.scope).title[lang])}` : t.review;
  if (!pool.length) return `<h1>${title}</h1><p class="banner">${esc(t.noQuizYet)}</p>`;
  return `<h1>${title}</h1><p class="muted">${esc(t.reviewIntro)}</p>
<div class="mixed" data-lang="${lang}"></div>
<script type="application/json" id="quiz-data">${JSON.stringify(pool).replace(/</g, "\\u003c")}</script>`;
}

function cardsBody(lang, site, page) {
  const t = UI[lang];
  const pool = (page.scope ? [byId.get(page.scope)] : courses).flatMap((c) =>
    c.cards.map((x) => ({ id: x.id, course: c.id, module: x.module, ...x[lang] })),
  );
  const title = page.scope ? `${t.cards} · ${esc(byId.get(page.scope).title[lang])}` : t.cards;
  if (!pool.length) return `<h1>${title}</h1><p class="banner">${esc(t.noCardsYet)}</p>`;
  return `<h1>${title}</h1><p class="muted">${esc(t.cardsIntro)}</p>
<div class="cards" data-lang="${lang}"></div>
<script type="application/json" id="card-data">${JSON.stringify(pool).replace(/</g, "\\u003c")}</script>`;
}

function glossaryBody(lang, site, page) {
  const t = UI[lang];
  const pool = (page.scope ? [byId.get(page.scope)] : courses).flatMap((c) =>
    c.glossary.map((g) => ({ course: c.id, order: c.order, ...g[lang] })),
  );
  const title = page.scope ? `${t.glossary} · ${esc(byId.get(page.scope).title[lang])}` : t.glossary;
  if (!pool.length) return `<h1>${title}</h1><p class="banner">${esc(t.noCardsYet)}</p>`;
  pool.sort((a, b) => a.term.localeCompare(b.term, lang));
  let b = `<h1>${title}</h1><p class="muted">${esc(t.glossaryIntro)}</p>
<input class="filter-box" type="search" placeholder="${lang === "es" ? "Filtrar…" : "Filter…"}" aria-label="${lang === "es" ? "Filtrar" : "Filter"}">
<dl class="glossary">`;
  for (const g of pool) {
    b += `<div class="gterm"><dt>${esc(g.term)} <span class="tag">${g.order}</span></dt><dd>${esc(g.definition)}</dd></div>`;
  }
  return b + `</dl>`;
}

function c2Home(lang, site) {
  const t = UI[lang];
  const c = byId.get("c2");
  const total = c.labs.reduce((n, l) => n + l.hours, 0);
  const min = c.labs.filter((l) => l.minimumPath).reduce((n, l) => n + l.hours, 0);
  let b = `<h1>${esc(c.title[lang])} — ${lang === "es" ? "Curso 2" : "Course 2"}</h1>
<p class="lede">${esc(c.subtitle[lang])}</p>
<p class="banner warn">⚠️ ${esc(t.partialWarning)}</p>
<h2>${t.modules}</h2><div class="table-wrap"><table><thead><tr>
<th>${lang === "es" ? "Módulo" : "Module"}</th><th>${t.labCount}</th><th>${t.hours}</th></tr></thead><tbody>`;
  for (const m of c.modules) {
    const h = m.labs.reduce((n, l) => n + l.hours, 0);
    b += `<tr><td><a href="${rel(lang, site, lang, `c2/${m.slug}`)}">${m.id} · ${esc(m.title[lang])}</a></td><td>${m.labs.length}</td><td>${h}</td></tr>`;
  }
  b += `</tbody></table></div>
<p class="muted">${c.labs.length} ${t.labCount} · ${min} ${t.hours} ${t.minPath.toLowerCase()} · ${total} ${t.hours} ${lang === "es" ? "en total construido" : "built in total"}</p>
<h2>${t.about}</h2><ul>
<li><a href="${rel(lang, site, lang, "c2/design")}">${t.about === "About this course" ? "Course design" : "Diseño del curso"}</a> — ${lang === "es" ? "objetivos, mapa de módulos, evaluación, decisiones" : "objectives, module map, assessment, decisions"}</li>
<li><a href="${rel(lang, site, lang, "c2/research")}">${lang === "es" ? "Investigación y fuentes" : "Research & sources"}</a> — ${lang === "es" ? "versiones verificadas de cada herramienta" : "verified current version of every tool"}</li>
<li><a href="${rel(lang, site, lang, "c2/labs")}">${esc(t.labs)}</a></li></ul>
<p class="muted">${esc(t.labsNote)}</p>`;
  return b;
}

function c2Module(lang, site, page) {
  const t = UI[lang];
  const m = page.data;
  let b = `<h1>${m.id} · ${esc(m.title[lang])}</h1>
<p class="banner warn">${esc(t.partialShort)}</p>
<p class="muted">${m.labs.length} ${t.labCount} · ${m.labs.reduce((n, l) => n + l.hours, 0)} ${t.hours}</p>`;
  for (const l of m.labs) {
    b += `<section class="lab"><h2 id="lab-${l.id.replace(".", "")}">${esc(l.id)} — ${esc(l.title ?? "")}</h2>
<p class="meta">${l.hours} ${t.labHours} · ${l.minimumPath ? `★ ${t.onMinPath}` : t.optional}${l.gateFor ? ` · ${t.gateLab} (${l.gateFor})` : ""}</p>
<p class="muted">${t.sourceNote} <a href="${REPO_BLOB}/course-2-platform/labs/${esc(l.dir)}/" target="_blank" rel="noopener"><code>labs/${esc(l.dir)}/</code></a></p>`;
    const hint = l.hints[lang] ?? l.hints.en;
    if (hint) {
      if (lang === "es" && !l.hints.es) b += `<p class="banner">${esc(t.untranslated)}</p>`;
      for (const sec of hint.split(/^##\s+/m).filter((s) => s.trim())) {
        const [head, ...rest] = sec.split("\n");
        b += `<details><summary>${esc(head.trim())}</summary>${renderMarkdown(rest.join("\n"), `course-2-platform/labs/${l.dir}/hints.md`, lang, site)}</details>`;
      }
    } else {
      b += `<p class="muted">${esc(t.noHints)}</p>`;
    }
    b += `</section>`;
  }
  b += `<p class="muted">${esc(t.hintsIntro)}</p>`;
  return b;
}

function c2Labs(lang, site) {
  const t = UI[lang];
  const c = byId.get("c2");
  const slugOf = (mid) => c.modules.find((m) => m.id === mid)?.slug ?? mid.toLowerCase();
  let b = `<h1>${esc(t.labs)}</h1><p class="muted">${esc(t.labsNote)}</p>
<div class="table-wrap"><table><thead><tr><th>Lab</th><th>${lang === "es" ? "Título" : "Title"}</th><th>${lang === "es" ? "Mód." : "Mod."}</th><th>${t.hours}</th><th>★</th></tr></thead><tbody>`;
  for (const l of c.labs) {
    b += `<tr><td><a href="${rel(lang, site, lang, `c2/${slugOf(l.module)}`)}#lab-${l.id.replace(".", "")}"><code>${esc(l.id)}</code></a></td><td>${esc(l.title ?? "")}</td><td>${esc(l.module)}</td><td>${l.hours}</td><td>${l.minimumPath ? "★" : ""}</td></tr>`;
  }
  return b + `</tbody></table></div>`;
}

function c3Hints(lang, site) {
  const t = UI[lang];
  const c = byId.get("c3");
  let b = `<h1>💡 ${esc(t.hints)}</h1><p class="muted">${esc(t.hintsIntro)}</p>`;
  for (const h of c.hints) {
    const body = h[lang] ?? h.en;
    if (!body) continue;
    b += `<h2>${esc(h.dir)}</h2>`;
    if (lang === "es" && !h.es) b += `<p class="banner">${esc(t.untranslated)}</p>`;
    for (const sec of body.split(/^##\s+/m).filter((s) => s.trim())) {
      const [head, ...rest] = sec.split("\n");
      b += `<details><summary>${esc(head.trim())}</summary>${renderMarkdown(rest.join("\n"), `course-3-security/labs/${h.dir}/hints.en.md`, lang, site)}</details>`;
    }
  }
  return b;
}

function markdownBody(lang, site, page) {
  const t = UI[lang];
  const c = byId.get(page.course);
  const { file, fallback } = c.pick(page.en, lang);
  const raw = fs.readFileSync(path.join(c.root, file), "utf8");
  const { body: md } = frontMatter(raw);
  const clean = stripLangSwitch(md);
  const title = page.titleOverride?.[lang] ?? clean.match(/^#\s+(.+?)\s*$/m)?.[1] ?? page.slug;
  let b = "";
  if (page.slug === "" ) b += `<p class="crumb">${lang === "es" ? "Curso" : "Course"} ${c.order} ${lang === "es" ? "de" : "of"} 3</p>`;
  if (fallback) b += `<p class="banner">${esc(t.untranslated)}</p>`;
  if (c.status === "partial" && page.group === "about") b += `<p class="banner warn">${esc(t.partialShort)}</p>`;
  b += renderMarkdown(clean, path.posix.join(c.repoDir, file), lang, site);
  // link to the module's quiz when one exists
  if (page.quizModule && c.quiz.some((q) => q.module === page.quizModule)) {
    b += `<p class="cta"><a class="button" href="${rel(lang, site, lang, `${site}/quiz`)}">${t.quiz} →</a></p>`;
  }
  return { body: b, title };
}

// ---------------------------------------------------------------- build
fs.rmSync(DIST, { recursive: true, force: true });
fs.mkdirSync(path.join(DIST, "assets"), { recursive: true });
fs.mkdirSync(path.join(DIST, "data"), { recursive: true });
for (const f of fs.readdirSync(path.join(SITE, "assets"))) {
  fs.copyFileSync(path.join(SITE, "assets", f), path.join(DIST, "assets", f));
}

// Structured data, both languages, for anything else that wants it (audio review, Anki, an app).
const allQuiz = courses.flatMap((c) => c.quiz);
const allCards = courses.flatMap((c) => c.cards);
const allGloss = courses.flatMap((c) => c.glossary.map((g) => ({ ...g, course: c.id })));
const fileJson = (name, v) => fs.writeFileSync(path.join(DIST, "data", name), JSON.stringify(v, null, 1));
fileJson("quiz.json", allQuiz);
fileJson("flashcards.json", allCards);
fileJson("glossary.json", allGloss);
fileJson(
  "courses.json",
  courses.map((c) => ({
    id: c.id, order: c.order, title: c.title, subtitle: c.subtitle, hours: c.hours, status: c.status,
    modules: c.pages.filter((p) => p.group === "modules").map((p) => ({ slug: p.slug, module: p.module ?? null })),
    labs: c.labs?.map((l) => ({ id: l.id, title: l.title, module: l.module, hours: l.hours, minimumPath: l.minimumPath })) ?? [],
  })),
);

let count = 0;
for (const lang of LANGS) {
  for (const p of pages) {
    if (p.hidden) continue;
    let body, title;
    switch (p.kind) {
      case "serieshome": body = seriesHome(lang); title = UI[lang].brand; break;
      case "quiz": body = quizBody(lang, p.site, p); title = UI[lang].quiz; break;
      case "review": body = reviewBody(lang, p.site, p); title = UI[lang].review; break;
      case "cards": body = cardsBody(lang, p.site, p); title = UI[lang].cards; break;
      case "glossary": body = glossaryBody(lang, p.site, p); title = UI[lang].glossary; break;
      case "c2home": body = c2Home(lang, p.site); title = byId.get("c2").title[lang]; break;
      case "c2module": body = c2Module(lang, p.site, p); title = `${p.data.id} · ${p.data.title[lang]}`; break;
      case "c2labs": body = c2Labs(lang, p.site); title = UI[lang].labs; break;
      case "c3hints": body = c3Hints(lang, p.site); title = UI[lang].hints; break;
      default: ({ body, title } = markdownBody(lang, p.site, p));
    }
    write(lang, p.site, layout({ lang, site: p.site, title, body, courseId: p.course ?? null }));
    count++;
  }
}

// Root: saved choice → browser language → English.
fs.writeFileSync(
  path.join(DIST, "index.html"),
  `<!doctype html><html lang="en"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1"><title>${esc(UI.en.brand)}</title>
<meta name="color-scheme" content="light dark">
<script>var l;try{l=localStorage.getItem("courses.lang")}catch(e){}if(!l){l=(navigator.language||"en").toLowerCase().indexOf("es")===0?"es":"en"}location.replace(l+"/")</script>
</head><body style="font:17px/1.6 system-ui;margin:2rem"><p><a href="en/">English</a> · <a href="es/">Español</a></p></body></html>`,
);
fs.writeFileSync(path.join(DIST, "robots.txt"), "User-agent: *\nAllow: /\n");

// Refuse to publish anything secret- or solution-shaped.
const leaks = scanForLeaks(DIST);
if (leaks.length) {
  console.error("\nRefusing to publish. Secret/solution-shaped content reached dist/:");
  for (const l of leaks) console.error(`  ${l.file}: ${l.why} — ${l.sample}`);
  process.exit(1);
}

if (absent.length) {
  console.log("\nPlanned pages whose source file does not exist (skipped):");
  for (const a of absent) console.log(`  - ${a}`);
}

console.log(
  `\nBuilt ${count} pages (${count / LANGS.length} per language × ${LANGS.length}) into ${path.relative(process.cwd(), DIST) || "dist"}/\n` +
    `  courses: ${courses.map((c) => `${c.id}(${c.pages.filter((p) => !p.hidden).length} pages)`).join(", ")}\n` +
    `  data: ${allQuiz.length} questions, ${allCards.length} flashcards, ${allGloss.length} glossary terms\n` +
    `  leak scan: clean`,
);
