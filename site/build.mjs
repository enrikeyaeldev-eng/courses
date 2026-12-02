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
import { FIGURES, PLACEMENTS } from "./lib/figures.mjs";

const SITE = path.dirname(fileURLToPath(import.meta.url));
const REPO = path.resolve(SITE, "..");
const DIST = path.join(SITE, "dist");
const REPO_BLOB =
  process.env.REPO_BLOB_URL ?? "https://github.com/enrikeyaeldev-eng/courses/blob/main";
// Absolute base for canonical/og:url/hreflang and sitemap.xml (relative links are used everywhere else).
const SITE_URL = (process.env.SITE_URL ?? "https://ai-gateway-courses.vercel.app").replace(/\/$/, "");
const absUrl = (lang, site) => `${SITE_URL}/${lang}/` + (site ? `${site}/` : "");
const written = []; // every page URL, for sitemap.xml
const MERMAID = "https://cdn.jsdelivr.net/npm/mermaid@12.4.1/dist/mermaid.esm.min.mjs";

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
      if (lesson) {
        const base = lesson.slug ? `${c.id}/${lesson.slug}` : c.id;
        pages.push({ course: c.id, site: `${base}/quiz`, kind: "quiz", module: m, lesson: lesson.slug });
      }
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
      : // tabindex: a wide code block scrolls sideways on a phone, and keyboard users must be able to scroll it too
        `<pre tabindex="0"><code${cl ? ` class="language-${esc(cl)}"` : ""}>${esc(text)}</code></pre>`;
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

// ---------------------------------------------------------------- figures
// Figures are attached to pages here rather than written into the course Markdown, so the
// courses stay readable as plain Markdown on GitHub and keep working with their own builders.
const figureUse = new Map(); // "site|figure" -> how many times it actually landed

function applyFigures(html, site, lang) {
  for (const pl of PLACEMENTS.filter((x) => x.site === site)) {
    const draw = FIGURES[pl.figure];
    if (!draw) continue;
    const svg = draw(lang);
    const key = `${site}|${pl.figure}`;
    let placed = false;

    if (typeof pl.replaceMermaid === "number") {
      let n = -1;
      html = html.replace(/<pre class="mermaid">[\s\S]*?<\/pre>/g, (m) => {
        n++;
        if (n !== pl.replaceMermaid) return m;
        placed = true;
        return svg;
      });
    } else if (pl.afterHeading) {
      html = html.replace(/<(h[2-4])\b[^>]*>([\s\S]*?)<\/\1>/g, (m, tag, inner) => {
        if (placed) return m;
        const text = inner.replace(/<[^>]+>/g, "").trim();
        if (!pl.afterHeading.test(text)) return m;
        placed = true;
        return m + svg;
      });
    }
    figureUse.set(`${key}|${lang}`, placed ? 1 : 0);
  }
  return html;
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
<title>${esc(String(title).replace(/`/g, "")) === esc(t.brand) ? esc(t.brand) : `${esc(String(title).replace(/`/g, ""))} · ${esc(t.brand)}`}</title>
<meta name="description" content="${esc(t.tagline)}">
<meta name="color-scheme" content="light dark">
<link rel="icon" href="${"../".repeat(depth(site) + 1)}favicon.svg" type="image/svg+xml">
<link rel="canonical" href="${absUrl(lang, site)}">
<link rel="alternate" hreflang="${lang}" href="${absUrl(lang, site)}">
<link rel="alternate" hreflang="${other}" href="${absUrl(other, site)}">
<meta property="og:type" content="website">
<meta property="og:site_name" content="${esc(t.brand)}">
<meta property="og:title" content="${esc(String(title).replace(/`/g, ""))}">
<meta property="og:description" content="${esc(t.tagline)}">
<meta property="og:url" content="${absUrl(lang, site)}">
<meta property="og:locale" content="${lang === "es" ? "es_MX" : "en_US"}">
<meta name="twitter:card" content="summary">
<link rel="stylesheet" href="${assetUrl(site, "style.css")}">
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
  const dark = matchMedia("(prefers-color-scheme: dark)").matches;
  // Mermaid's dark theme puts #ccc edge labels on a mid-grey box (4.4:1, under WCAG AA); a darker box fixes it.
  mermaid.initialize({ startOnLoad: false, theme: dark ? "dark" : "default", ...(dark ? { themeVariables: { edgeLabelBackground: "#1e1e1e" } } : {}) });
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
  written.push(absUrl(lang, site));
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
<noscript><p class="banner">${esc(t.needsJs)}</p></noscript>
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
<noscript><p class="banner">${esc(t.needsJs)}</p></noscript>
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
<noscript><p class="banner">${esc(t.needsJs)}</p></noscript>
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

function c2Labs(lang, site) {
  const t = UI[lang];
  const c = byId.get("c2");
  // lab.yaml's `page` is "content/en/01-containers.md#lab-11" → the lesson page + anchor
  const lessonHref = (l) => {
    const m = /content\/en\/([^.]+)\.md(#.*)?$/.exec(l.page ?? "");
    if (!m) return null;
    const slug = m[1] === "00-start-here" ? "" : m[1];
    return rel(lang, site, lang, slug ? `c2/${slug}` : "c2") + (m[2] ?? "");
  };
  let b = `<h1>${esc(t.labs)}</h1><p class="muted">${esc(t.labsNote)}</p>
<div class="table-wrap"><table><thead><tr><th>Lab</th><th>${lang === "es" ? "Título" : "Title"}</th><th>${lang === "es" ? "Mód." : "Mod."}</th><th>${t.hours}</th><th>★</th></tr></thead><tbody>`;
  for (const l of c.labs) {
    const href = lessonHref(l);
    const cell = href ? `<a href="${esc(href)}"><code>${esc(l.id)}</code></a>` : `<code>${esc(l.id)}</code>`;
    b += `<tr><td>${cell}</td><td>${esc(l.title ?? "")}</td><td>${esc(l.module ?? "")}</td><td>${l.hours}</td><td>${l.minimumPath ? "★" : ""}</td></tr>`;
  }
  b += `</tbody></table></div><h2>${esc(t.hints)}</h2><p class="muted">${esc(t.hintsIntro)}</p>`;
  for (const l of c.labs) {
    const hint = l.hints[lang] ?? l.hints.en;
    if (!hint) continue;
    b += `<h3>${esc(l.id)} — ${esc(l.title ?? "")}</h3>`;
    if (lang === "es" && !l.hints.es) b += `<p class="banner">${esc(t.untranslated)}</p>`;
    for (const sec of hint.split(/^##\s+/m).filter((x) => x.trim())) {
      const [head, ...rest] = sec.split("\n");
      b += `<details><summary>${esc(head.trim())}</summary>${renderMarkdown(rest.join("\n"), `course-2-platform/labs/${l.dir}/hints.md`, lang, site)}</details>`;
    }
  }
  return b;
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
  b += applyFigures(renderMarkdown(clean, path.posix.join(c.repoDir, file), lang, site), site, lang);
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
<link rel="icon" href="favicon.svg" type="image/svg+xml">
<meta name="color-scheme" content="light dark">
<script>var l;try{l=localStorage.getItem("courses.lang")}catch(e){}if(!l){l=(navigator.language||"en").toLowerCase().indexOf("es")===0?"es":"en"}location.replace(l+"/")</script>
</head><body style="font:17px/1.6 system-ui;margin:2rem"><p><a href="en/">English</a> · <a href="es/">Español</a></p></body></html>`,
);
fs.writeFileSync(path.join(DIST, "robots.txt"), `User-agent: *\nAllow: /\nSitemap: ${SITE_URL}/sitemap.xml\n`);
fs.writeFileSync(
  path.join(DIST, "sitemap.xml"),
  `<?xml version="1.0" encoding="UTF-8"?>\n<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">\n` +
    [...new Set(written)].sort().map((u) => `  <url><loc>${esc(u)}</loc></url>`).join("\n") +
    `\n</urlset>\n`,
);
// A small icon so a phone's tab and home-screen shortcut are recognisable: a slightly confused gateway robot
// (googly eyes looking two ways, lopsided grin, bent antenna). Bold shapes so it still reads at 16 px.
fs.writeFileSync(
  path.join(DIST, "favicon.svg"),
  `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">` +
    `<path d="M32 15 L36 6" stroke="#1f4e8c" stroke-width="4" stroke-linecap="round"/>` +
    `<circle cx="37" cy="5" r="4.5" fill="#ff5a5f"/>` +
    `<rect x="6" y="14" width="52" height="44" rx="14" fill="#1f4e8c"/>` +
    `<circle cx="22" cy="33" r="10" fill="#fff"/><circle cx="43" cy="31" r="12" fill="#fff"/>` +
    `<circle cx="18" cy="37" r="4.5" fill="#111"/><circle cx="49" cy="26" r="5" fill="#111"/>` +
    `<path d="M20 48 Q34 57 46 45" fill="none" stroke="#fff" stroke-width="4" stroke-linecap="round"/>` +
    `<rect x="37" y="47" width="6" height="6" rx="2" fill="#ff5a5f"/></svg>\n`,
);

// A placement that matched nothing is a silent loss of a figure, so say so.
const unplaced = [];
for (const pl of PLACEMENTS) {
  for (const lang of LANGS) {
    if (!(figureUse.get(`${pl.site}|${pl.figure}|${lang}`) > 0)) unplaced.push(`${pl.figure} → ${lang}/${pl.site} (${pl.afterHeading ?? `mermaid #${pl.replaceMermaid}`})`);
  }
}
if (unplaced.length) {
  console.error("\nFigures that found no anchor (check the heading text in BOTH languages, or the mermaid index):");
  for (const u of unplaced) console.error(`  ${u}`);
  process.exit(1);
}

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
    `  figures: ${[...figureUse.values()].reduce((a, b) => a + b, 0)} placed across ${new Set(PLACEMENTS.map((p) => p.site)).size} pages (${LANGS.length} languages)\n` +
    `  leak scan: clean`,
);
