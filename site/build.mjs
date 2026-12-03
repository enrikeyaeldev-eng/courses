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
import { codeBlock, enhance, navHtml as kitNav, pager, hero, moduleGrid, tocHtml, page as kitPage, splitTitle } from "./kit/kit.mjs";

const SITE = path.dirname(fileURLToPath(import.meta.url));
const REPO = path.resolve(SITE, "..");
const DIST = path.join(SITE, "dist");
const REPO_BLOB =
  process.env.REPO_BLOB_URL ?? "https://github.com/enrikeyaeldev-eng/courses/blob/main";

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
  r.code = ({ text, lang: cl }) => codeBlock(text, cl);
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
    const external = o.external || /^https?:/.test(o.href);
    const cls = !external ? "" : o.href.startsWith("https://github.com/") ? ' class="gh"' : ' class="ext"';
    const ext = external ? ' target="_blank" rel="noopener"' : "";
    return `<a href="${esc(o.href)}"${cls}${title ? ` title="${esc(title)}"` : ""}${ext}>${text}</a>`;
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
      html = html.replace(/<figure class="diagram"><pre class="mermaid">[\s\S]*?<\/pre><\/figure>/g, (m) => {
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
const stripQ = (s) => String(s).replace(/^"(.*)"$/, "$1").replace(/^"|"$/g, "");
/** Module number and name for the sidebar and cards: "01" + "How LLMs behave in practice". */
function modParts(c, p, lang) {
  const { eyebrow, title } = splitTitle(stripQ(navTitle(c, p, lang)));
  const nav = p.nav ? stripQ(p.nav[lang]) : "";
  const fromNav = /^(\d+|E\d)\s*·\s*(.+)$/.exec(nav);
  let num = (eyebrow || String(p.module ?? "")).replace(/^M(?=\d)/, "");
  if (fromNav) num = fromNav[1];
  return { num: num.length > 3 ? "" : num, title };
}
const moduleSite = (c, p) => (p.slug ? `${c.id}/${p.slug}` : c.id);
const lessonSeq = (c) => c.pages.filter((p) => (p.group === "modules" || p.group === "extensions") && !p.hidden);

function navHtml(lang, site) {
  const t = UI[lang];
  const cur = pageBySite.get(site);
  const c = cur?.course ? byId.get(cur.course) : null;
  const href = (to) => rel(lang, site, lang, to);
  const item = (to, label, icon) => ({ href: href(to), label, icon, current: to === site });
  const groups = [{ label: "", items: [item("", t.home, "compass")] }];
  groups.push({ label: t.courses, items: courses.map((k) => ({ href: href(k.id), label: esc(k.title[lang]), num: String(k.order), current: k.id === site })) });
  if (c) {
    const plain = (name) => c.pages.filter((p) => p.group === name && !p.hidden && !p.module).map((p) => item(moduleSite(c, p), p.nav ? code(stripQ(p.nav[lang])) : code(navTitle(c, p, lang))));
    const mods = (name) => c.pages.filter((p) => p.group === name && !p.hidden && p.module).map((p) => {
      const { num, title } = modParts(c, p, lang);
      const to = moduleSite(c, p);
      return { href: href(to), label: code(title), num, current: to === site || site === `${to}/quiz`, module: to, core: name === "modules" };
    });
    const start = [...plain("start"), ...mods("start")];
    const practice = [];
    if (c.quiz.length) practice.push(item(`${c.id}/review`, t.review, "layers"));
    if (c.cards.length) practice.push(item(`${c.id}/cards`, t.cards, "cards"));
    if (c.glossary.length) practice.push(item(`${c.id}/glossary`, t.glossary, "book"));
    groups.push({ label: `${t.thisCourse} · ${esc(c.title[lang])}`, items: start });
    groups.push({ label: t.modules, items: mods("modules") });
    if (mods("extensions").length) groups.push({ label: t.extensions, items: mods("extensions") });
    if (practice.length) groups.push({ label: t.practice, items: practice });
    if (plain("about").length) groups.push({ label: t.about, items: plain("about") });
  }
  groups.push({ label: t.everywhere, items: [item("review", t.review, "layers"), item("cards", t.cards, "cards"), item("glossary", t.glossary, "book")] });
  return kitNav(groups.filter((g) => g.items.length), t.courses);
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
function layout({ lang, site, title, body, courseId = null, toc = [], data = {}, bottom }) {
  const t = UI[lang];
  const other = lang === "en" ? "es" : "en";
  const c = courseId ? byId.get(courseId) : null;
  const plain = String(title).replace(/`/g, "").replace(/<[^>]+>/g, "");
  return kitPage({
    lang, course: c ? c.order : 0, mark: c ? String(c.order) : "AI", progressKey: "courses.progress",
    title: plain === t.brand ? t.brand : `${plain} · ${t.brand}`, description: t.tagline,
    assets: assetUrl(site, ""), skip: t.skip, menuLabel: t.menu, t,
    head: `<link rel="stylesheet" href="${assetUrl(site, "site.css")}">
<script>try{localStorage.setItem("courses.lang","${lang}")}catch(e){}</script>`,
    alternate: `<link rel="alternate" hreflang="${other}" href="${rel(lang, site, other, site)}">`,
    brand: { href: rel(lang, site, lang, c ? c.id : ""), series: c ? `${t.series} · ${t.courseN} ${c.order}` : t.series, name: c ? c.title[lang] : t.seriesName },
    langSwitch: [{ code: lang, current: true }, { code: other, href: rel(lang, site, other, site) }].sort((a, b) => a.code.localeCompare(b.code)),
    nav: navHtml(lang, site), main: body, toc: tocHtml(toc, t.onPage), data: { site, ...data },
    bottom: bottom ?? { home: rel(lang, site, lang, c ? c.id : ""), practice: rel(lang, site, lang, c && c.cards.length ? `${c.id}/cards` : "cards") },
    scripts: `<script src="${assetUrl(site, "app.js")}" defer></script>`,
  });
}

function write(lang, site, html) {
  const dir = path.join(DIST, lang, site);
  fs.mkdirSync(dir, { recursive: true });
  fs.writeFileSync(path.join(dir, "index.html"), html);
}

// ---------------------------------------------------------------- body builders
const head = (eyebrow, title, lede = "") =>
  `<header class="page-head">${eyebrow ? `<p class="eyebrow">${eyebrow}</p>` : ""}<h1>${title}</h1>${lede ? `<p class="lede">${lede}</p>` : ""}</header>`;
const coreIds = (c) => c.pages.filter((p) => p.group === "modules" && !p.hidden).map((p) => moduleSite(c, p));
const howto = (t) => `<ol class="howto">${t.howto.map(([b, s]) => `<li><span><b>${esc(b)}</b>${esc(s)}</span></li>`).join("")}</ol>`;

function seriesHome(lang) {
  const t = UI[lang];
  const all = courses.flatMap(coreIds);
  const first = courses[0];
  let b = hero({
    eyebrow: esc(t.series), title: esc(t.seriesName), lede: `<p>${esc(t.tagline)}</p>`,
    actions: [{ href: rel(lang, "", lang, first.id), label: t.startSeries }, { href: rel(lang, "", lang, "glossary"), label: t.glossary }],
    stats: [[t.stats[0][0], String(courses.length)], [t.stats[1][0], String(all.length)], [t.stats[2][0], t.stats[2][1]]].map(([label, value]) => ({ label, value })),
  }).replace("data-progress-home hidden", `data-progress-home data-modules="${esc(all.join(","))}" hidden`);
  b += howto(t);
  b += `<section class="course-map"><h2>${esc(t.seriesOrder)}</h2><ol class="courses-list">`;
  for (const c of courses) {
    const ids = coreIds(c);
    const labs = c.labs?.length ?? null;
    const badge = c.status === "ready" ? "" : `<span class="badge warn">${t.statusPartial}</span>`;
    b += `<li><a class="course-card" data-c="${c.order}" href="${rel(lang, "", lang, c.id)}">
      <span class="cc-num" aria-hidden="true">${c.order}</span>
      <span class="cc-body"><span class="cc-eyebrow">${t.courseN} ${c.order}</span>
      <span class="cc-title">${esc(c.title[lang])} ${badge}</span>
      <span class="cc-sub">${esc(c.subtitle[lang])}</span>
      <span class="cc-meta">${ids.length} ${t.moduleCount}${labs ? ` · ${labs} ${t.labCount}` : ""} · ${t.minPath} ≈ ${c.hours.min} ${t.hours}</span>
      <span class="cc-prog" data-course-progress data-modules="${esc(ids.join(","))}"></span></span></a></li>`;
  }
  b += `</ol></section>
<h2>${esc(t.everywhere)}</h2>
<div class="row">
  <a class="btn" href="${rel(lang, "", lang, "review")}">${t.review}</a>
  <a class="btn btn--ghost" href="${rel(lang, "", lang, "cards")}">${t.cards}</a>
  <a class="btn btn--ghost" href="${rel(lang, "", lang, "glossary")}">${t.glossary}</a>
</div>
<p class="muted small">${esc(t.readingOnly)} <a class="gh" href="https://github.com/enrikeyaeldev-eng/courses" target="_blank" rel="noopener">${t.repo}</a></p>`;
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
  const name = lessonPage ? modParts(c, lessonPage, lang).title : page.module;
  return `${head(`${esc(c.title[lang])} · ${esc(page.module)}`, t.quizFor, code(name))}<p class="muted">${esc(t.quizIntro)}</p>
<div class="quiz" data-course="${c.id}" data-module="${page.module}"></div>
<script type="application/json" id="quiz-data">${JSON.stringify(items).replace(/</g, "\\u003c")}</script>
<div class="lesson-end">${pager({ href: rel(lang, site, lang, lessonSite), label: code(name) }, null, t)}</div>`;
}

function reviewBody(lang, site, page) {
  const t = UI[lang];
  const pool = (page.scope ? [byId.get(page.scope)] : courses).flatMap((c) =>
    c.quiz.map((q) => ({ id: q.id, course: c.id, module: q.module, type: q.type, answer: q.answer, ...q[lang] })),
  );
  const eb = page.scope ? esc(byId.get(page.scope).title[lang]) : esc(t.everywhere);
  if (!pool.length) return `${head(eb, t.review)}<p class="callout callout--note"><span>${esc(t.noQuizYet)}</span></p>`;
  return `${head(eb, t.review, esc(t.reviewIntro))}
<div class="mixed"></div>
<script type="application/json" id="quiz-data">${JSON.stringify(pool).replace(/</g, "\\u003c")}</script>`;
}

function cardsBody(lang, site, page) {
  const t = UI[lang];
  const pool = (page.scope ? [byId.get(page.scope)] : courses).flatMap((c) =>
    c.cards.map((x) => ({ id: x.id, course: c.id, module: x.module, ...x[lang] })),
  );
  const eb = page.scope ? esc(byId.get(page.scope).title[lang]) : esc(t.everywhere);
  if (!pool.length) return `${head(eb, t.cards)}<p class="callout callout--note"><span>${esc(t.noCardsYet)}</span></p>`;
  return `${head(eb, t.cards, esc(t.cardsIntro))}<div class="cards"></div>
<script type="application/json" id="card-data">${JSON.stringify(pool).replace(/</g, "\\u003c")}</script>`;
}

function glossaryBody(lang, site, page) {
  const t = UI[lang];
  const pool = (page.scope ? [byId.get(page.scope)] : courses).flatMap((c) =>
    c.glossary.map((g) => ({ course: c.id, order: c.order, ...g[lang] })),
  );
  const eb = page.scope ? esc(byId.get(page.scope).title[lang]) : esc(t.everywhere);
  if (!pool.length) return `${head(eb, t.glossary)}<p class="callout callout--note"><span>${esc(t.noCardsYet)}</span></p>`;
  pool.sort((a, b) => a.term.localeCompare(b.term, lang));
  let b = `${head(eb, t.glossary, esc(t.glossaryIntro))}
<input class="filter-box" type="search" placeholder="${lang === "es" ? "Buscar un término…" : "Search a term…"}" aria-label="${lang === "es" ? "Buscar" : "Search"}">
<dl class="glossary">`;
  for (const g of pool) {
    b += `<div class="gterm"><dt>${esc(g.term)} <span class="tag" data-c="${g.order}">${t.courseN} ${g.order}</span></dt><dd>${esc(g.definition)}</dd></div>`;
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
  let b = `${head(esc(byId.get("c2").title[lang]), esc(t.labs), esc(t.labsNote))}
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
    if (lang === "es" && !l.hints.es) b += `<p class="callout callout--warn"><span>${esc(t.untranslated)}</span></p>`;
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
  let b = `${head(esc(c.title[lang]), esc(t.hints), esc(t.hintsIntro))}`;
  for (const h of c.hints) {
    const body = h[lang] ?? h.en;
    if (!body) continue;
    b += `<h2 id="${esc(h.dir)}">${esc(h.dir)}</h2>`;
    if (lang === "es" && !h.es) b += `<p class="callout callout--warn"><span>${esc(t.untranslated)}</span></p>`;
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
  const seq = lessonSeq(c);
  const idx = seq.indexOf(page);
  const isLesson = idx >= 0;
  const isHome = page.slug === "";
  const cores = seq.filter((p) => p.group === "modules");
  let eyebrow;
  if (isHome) eyebrow = `${t.courseN} ${c.order} ${t.of2} ${courses.length}`;
  else if (isLesson) {
    const { num } = modParts(c, page, lang);
    eyebrow = page.group === "extensions"
      ? `${esc(c.title[lang])} · ${num} · ${t.optionalShort}`
      : `${esc(c.title[lang])} · ${t.module} ${num} ${t.of2} ${modParts(c, cores.at(-1), lang).num}`;
  } else eyebrow = esc(c.title[lang]);

  let rendered = applyFigures(renderMarkdown(clean, path.posix.join(c.repoDir, file), lang, site), site, lang);
  let { html, toc } = enhance(rendered, { eyebrow });
  // notices go right under the page header
  let notes = "";
  if (fallback) notes += `<p class="callout callout--warn"><span>${esc(t.untranslated)}</span></p>`;
  if (c.status === "partial" && page.group === "about") notes += `<p class="callout callout--warn"><span>${esc(t.partialShort)}</span></p>`;
  html = html.replace("</header>", `</header>${notes}`);

  if (isHome) {
    // course home: progress, how to use it, and the module map before the course's own sections
    const ids = coreIds(c);
    const firstMod = cores[0];
    const map = moduleGrid(seq.map((p) => {
      const { num, title: mt } = modParts(c, p, lang);
      return { href: rel(lang, site, lang, moduleSite(c, p)), num, label: code(mt), module: moduleSite(c, p), core: p.group === "modules", meta: p.group === "extensions" ? t.optionalShort : "" };
    }), t.courseMap);
    const top = `<div class="row hero-actions">${firstMod ? `<a class="btn" href="${rel(lang, site, lang, moduleSite(c, firstMod))}">${t.startCourse}</a>` : ""}</div>
<div class="hero-progress" data-progress-home data-modules="${esc(ids.join(","))}" hidden></div>${howto(t)}${map}`;
    const cut = html.indexOf("<h2", html.indexOf("</header>"));
    html = cut > 0 ? html.slice(0, cut) + top + "<hr>" + html.slice(cut) : html + top;
    toc = [];
  }

  let bottom;
  if (isLesson) {
    const prev = seq[idx - 1], next = seq[idx + 1];
    const lnk = (p) => p && { href: rel(lang, site, lang, moduleSite(c, p)), label: (() => { const m = modParts(c, p, lang); return `${m.num ? m.num + " · " : ""}${code(m.title)}`; })() };
    const hasQuiz = page.quizModule && c.quiz.some((q) => q.module === page.quizModule);
    html += `<div class="lesson-end">${hasQuiz ? `<p class="cta"><a class="btn" href="${rel(lang, site, lang, `${site}/quiz`)}">${t.quizCta}</a></p>` : ""}${pager(lnk(prev), lnk(next), t)}</div>`;
    bottom = { prev: prev ? rel(lang, site, lang, moduleSite(c, prev)) : null, next: next ? rel(lang, site, lang, moduleSite(c, next)) : null };
  }
  const data = isLesson && page.group === "modules" || isLesson ? { module: site, lesson: "" } : isHome ? { home: "" } : {};
  return { body: html, title: splitTitle(title.replace(/<[^>]+>/g, "")).title, toc, data, bottom };
}

// ---------------------------------------------------------------- build
fs.rmSync(DIST, { recursive: true, force: true });
fs.mkdirSync(path.join(DIST, "assets"), { recursive: true });
fs.mkdirSync(path.join(DIST, "data"), { recursive: true });
for (const f of fs.readdirSync(path.join(SITE, "assets"))) {
  fs.copyFileSync(path.join(SITE, "assets", f), path.join(DIST, "assets", f));
}
for (const f of ["kit.css", "kit.js"]) fs.copyFileSync(path.join(SITE, "kit", f), path.join(DIST, "assets", f));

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
    let body, title, toc = [], data = {}, bottom;
    switch (p.kind) {
      case "serieshome": body = seriesHome(lang); title = UI[lang].brand; data = { home: "" }; break;
      case "quiz": body = quizBody(lang, p.site, p); title = UI[lang].quiz; break;
      case "review": body = reviewBody(lang, p.site, p); title = UI[lang].review; break;
      case "cards": body = cardsBody(lang, p.site, p); title = UI[lang].cards; break;
      case "glossary": body = glossaryBody(lang, p.site, p); title = UI[lang].glossary; break;
      case "c2labs": body = c2Labs(lang, p.site); title = UI[lang].labs; break;
      case "c3hints": body = c3Hints(lang, p.site); title = UI[lang].hints; break;
      default: ({ body, title, toc, data, bottom } = markdownBody(lang, p.site, p));
    }
    if (p.kind === "c3hints") toc = byId.get("c3").hints.map((h) => ({ id: h.dir, text: h.dir }));
    write(lang, p.site, layout({ lang, site: p.site, title, body, courseId: p.course ?? null, toc, data, bottom }));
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
