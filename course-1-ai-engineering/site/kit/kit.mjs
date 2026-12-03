// Shared build-time helpers for the course reading sites (one design system for the whole series).
// Source of truth: shared/site-kit/. Each course site keeps a synced copy in site/kit/ so it builds on its own
// (Vercel builds a course's site/ folder in isolation). After editing, run: node shared/site-kit/sync.mjs
import { createHighlighter } from "shiki";

export const FONTS_HREF =
  "https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:ital,wght@0,400;0,500;0,600;0,700;1,400&family=JetBrains+Mono:wght@400;500;600&family=Newsreader:opsz,wght@6..72,500;6..72,600&display=swap";
const MERMAID = "https://cdn.jsdelivr.net/npm/mermaid@12.2.0/dist/mermaid.esm.min.mjs";

export const esc = (s) => String(s).replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;").replace(/"/g, "&quot;");
export const slugify = (text) => text.toLowerCase().replace(/<[^>]+>/g, "").replace(/&[a-z]+;/g, "").replace(/[^\p{L}\p{N}\s-]/gu, "").trim().replace(/\s/g, "-");
const stripTags = (s) => s.replace(/<[^>]+>/g, "").replace(/&amp;/g, "&").replace(/&quot;/g, '"').replace(/&#39;/g, "'").replace(/&lt;/g, "<").replace(/&gt;/g, ">");

// ------------------------------------------------------------------ icons (24px, stroke = currentColor)
const P = {
  clock: '<circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/>',
  spark: '<path d="M12 3v4M12 17v4M3 12h4M17 12h4M6 6l2.5 2.5M15.5 15.5 18 18M18 6l-2.5 2.5M8.5 15.5 6 18"/>',
  target: '<circle cx="12" cy="12" r="9"/><circle cx="12" cy="12" r="5"/><circle cx="12" cy="12" r="1"/>',
  flask: '<path d="M9 3h6M10 3v6L4.5 18.5A1.7 1.7 0 0 0 6 21h12a1.7 1.7 0 0 0 1.5-2.5L14 9V3"/><path d="M7 15h10"/>',
  layers: '<path d="m12 3 9 5-9 5-9-5 9-5Z"/><path d="m3 13 9 5 9-5"/>',
  compass: '<circle cx="12" cy="12" r="9"/><path d="m15.5 8.5-2 5-5 2 2-5 5-2Z"/>',
  alert: '<path d="M12 3 2.5 20h19L12 3Z"/><path d="M12 10v4M12 17.5v.01"/>',
  info: '<circle cx="12" cy="12" r="9"/><path d="M12 11v6M12 7.5v.01"/>',
  arrowL: '<path d="M19 12H5M11 6l-6 6 6 6"/>',
  arrowR: '<path d="M5 12h14M13 6l6 6-6 6"/>',
  menu: '<path d="M4 7h16M4 12h16M4 17h16"/>',
  close: '<path d="M6 6l12 12M18 6 6 18"/>',
  book: '<path d="M4 5a2 2 0 0 1 2-2h13v16H6a2 2 0 0 0-2 2V5Z"/><path d="M4 19a2 2 0 0 1 2-2h13"/>',
  cards: '<rect x="3" y="7" width="13" height="14" rx="2"/><path d="M8 3h11a2 2 0 0 1 2 2v12"/>',
  check: '<path d="m5 12 5 5 9-10"/>',
};
export const icon = (name, cls = "icon") =>
  `<svg class="${cls}" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.75" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">${P[name] ?? ""}</svg>`;

// ------------------------------------------------------------------ code highlighting (build time, no client JS)
const LANGS = ["bash", "shellscript", "powershell", "csharp", "json", "yaml", "python", "typescript", "javascript", "html", "xml", "dockerfile", "hcl", "markdown", "http", "sql"];
const ALIAS = { sh: "bash", shell: "bash", console: "bash", zsh: "bash", cs: "csharp", "c#": "csharp", yml: "yaml", py: "python", ts: "typescript", js: "javascript", ps1: "powershell", pwsh: "powershell", tf: "hcl", terraform: "hcl", md: "markdown" };
const LABEL = { bash: "Terminal", powershell: "PowerShell", csharp: "C#", json: "JSON", yaml: "YAML", python: "Python", typescript: "TypeScript", javascript: "JavaScript", html: "HTML", xml: "XML", dockerfile: "Dockerfile", hcl: "Terraform", markdown: "Markdown", http: "HTTP", sql: "SQL" };
const hl = await createHighlighter({ themes: ["vitesse-dark"], langs: LANGS });

/** Returns the HTML for a fenced code block: a dark "terminal" panel with a language label (copy button is added by kit.js). */
export function codeBlock(text, rawLang = "") {
  const want = (rawLang || "").trim().toLowerCase().split(/\s/)[0];
  if (want === "mermaid") return `<figure class="diagram"><pre class="mermaid">${esc(text)}</pre></figure>`;
  const lang = ALIAS[want] ?? want;
  const known = LANGS.includes(lang);
  const html = known
    ? hl.codeToHtml(text, { lang, theme: "vitesse-dark" }).replace(/ style="[^"]*"/, "").replace(/ tabindex="0"/, "")
    : `<pre class="shiki"><code>${esc(text)}</code></pre>`;
  let out = html;
  if (lang === "bash" || lang === "powershell") {
    // mark only real command lines (not continuations of a line ending in \ ` or ^, not blank lines) for the "$" prompt
    const lines = text.split("\n");
    let i = 0, cont = false;
    out = html.replace(/<span class="line">/g, () => {
      const l = lines[i++] ?? "";
      const cmd = !cont && l.trim() !== "" && !l.trim().startsWith("#");
      cont = /[\\`^]\s*$/.test(l);
      return cmd ? '<span class="line cmd">' : '<span class="line">';
    });
  }
  const label = LABEL[lang] ?? (want ? want.toUpperCase() : "");
  const prompt = lang === "bash" || lang === "powershell" ? " code--shell" : "";
  return `<figure class="code${prompt}"><figcaption><span class="code-dots" aria-hidden="true"><i></i><i></i><i></i></span><span class="code-lang">${esc(label)}</span></figcaption>${out}</figure>`;
}

// ------------------------------------------------------------------ lesson enhancement (pure HTML post-processing)
const KINDS = [
  ["why", /^(why it matters|why\b|por qué importa|por qué)/i, "alert"],
  ["predict", /^(predict first|predice primero)/i, "target"],
  ["warmup", /^(warm-up|calentamiento)/i, "spark"],
  ["lab", /^(lab\b|laboratorio)/i, "flask"],
  ["retrieval", /^(retrieval check|práctica de recuperación)/i, "layers"],
  ["further", /^(going further|para profundizar)/i, "compass"],
];

/** Split "Module 01 — How LLMs behave" or "M03 · Prompt injection" into an eyebrow and a title. */
export function splitTitle(text) {
  const m = /^(.{1,28}?)\s+(?:—|–|·|-)\s+(.+)$/.exec(text);
  return m ? { eyebrow: m[1], title: m[2] } : { eyebrow: "", title: text };
}

/**
 * Post-process rendered Markdown:
 *  - heading ids on h2/h3 (kept if already present), list of h2s for the "On this page" rail
 *  - the H1 becomes a page header (eyebrow + title), and a "Time:/★" line under it becomes the meta strip
 *  - known lesson sections (Why it matters, Predict first, Warm-up, Lab, ...) become labelled panels
 *  - blockquotes become callouts; tables get a scroll wrapper
 */
export function enhance(html, { eyebrow: forcedEyebrow } = {}) {
  const seen = new Map();
  const toc = [];
  html = html.replace(/<h([23])(?: id="([^"]*)")?>([\s\S]*?)<\/h\1>/g, (_, d, id, inner) => {
    let key = id || slugify(inner) || "section";
    const n = seen.get(key) ?? 0;
    seen.set(key, n + 1);
    if (n && !id) key = `${key}-${n}`;
    if (d === "2") toc.push({ id: key, text: stripTags(inner) });
    return `<h${d} id="${key}">${inner}</h${d}>`;
  });

  // Page header
  let header = "";
  html = html.replace(/^\s*<h1(?: id="[^"]*")?>([\s\S]*?)<\/h1>\s*(<p>[\s\S]*?<\/p>)?/, (_, inner, firstP) => {
    const { eyebrow, title } = splitTitle(inner);
    const eb = forcedEyebrow ?? eyebrow;
    let meta = "";
    let rest = firstP ?? "";
    if (firstP && /^<p>(\s*★|<strong>(Time|Tiempo|Duración|Duration)\b)/.test(firstP)) {
      meta = `<div class="page-meta">${icon("clock")}<div>${firstP.slice(3, -4)}</div></div>`;
      rest = "";
    } else if (firstP && /^<p><strong>[^<]{20,}<\/strong><\/p>$/.test(firstP)) {
      meta = `<p class="lede">${firstP.slice(11, -13)}</p>`; // a bold one-line promise under the title
      rest = "";
    }
    header = `<header class="page-head">${eb ? `<p class="eyebrow">${eb}</p>` : ""}<h1>${title}</h1>${meta}</header>`;
    return rest;
  });
  html = header + html;

  // Lesson sections → panels (an h2 section runs until the next h2/hr)
  html = html.replace(/<h2 id="([^"]*)">([\s\S]*?)<\/h2>([\s\S]*?)(?=<h2 |<hr>|$)/g, (all, id, inner, body) => {
    const text = stripTags(inner).trim();
    const kind = KINDS.find(([, rx]) => rx.test(text));
    if (!kind) return all;
    return `<section class="panel panel--${kind[0]}" aria-labelledby="${id}"><h2 id="${id}"><span class="panel-icon">${icon(kind[2])}</span><span>${inner}</span></h2>${body}</section>`;
  });

  // Blockquotes → callouts ("Why it matters." lead → warning style)
  html = html.replace(/<blockquote>\s*(<p>)?(<strong>([^<]*)<\/strong>)?/g, (all, p, strong, label) => {
    const why = label && /^(why it matters|por qué importa)/i.test(label);
    const warn = label && /^(warning|careful|cuidado|atención|costs money|cuesta)/i.test(label);
    const kind = why ? "why" : warn ? "warn" : "note";
    return `<blockquote class="callout callout--${kind}"><span class="callout-icon">${icon(why || warn ? "alert" : "info")}</span><div>${p ?? ""}${strong ?? ""}`;
  }).replace(/<\/blockquote>/g, "</div></blockquote>");

  // wrap tables for sideways scrolling, unless the renderer already did
  html = html.replace(/(<div class="table-wrap">)?<table>([\s\S]*?)<\/table>(<\/div>)?/g, (m, a, inner) => `<div class="table-wrap"><table>${inner}</table></div>`);
  return { html, toc };
}

// ------------------------------------------------------------------ page pieces
/** groups: [{ label, items: [{ href, label, num?, current?, module?, core? }] }] */
export function navHtml(groups, ariaLabel) {
  const item = (i) =>
    `<li><a class="nav-link${i.num ? " nav-link--mod" : ""}" href="${i.href}"${i.current ? ' aria-current="page"' : ""}${i.module ? ` data-module="${esc(i.module)}"` : ""}${i.core ? " data-core" : ""}>` +
    (i.num ? `<span class="nav-num">${esc(i.num)}</span>` : i.icon ? icon(i.icon, "icon nav-icon") : "") +
    `<span class="nav-label">${i.label}</span>${i.module ? '<span class="nav-status" aria-hidden="true"></span>' : ""}</a></li>`;
  return `<nav class="sidenav" aria-label="${esc(ariaLabel)}">${groups
    .map((g) => `${g.label ? `<p class="nav-group">${esc(g.label)}</p>` : ""}<ul>${g.items.map(item).join("")}</ul>`)
    .join("")}</nav>`;
}

export function pager(prev, next, t) {
  if (!prev && !next) return "";
  const side = (x, dir) =>
    x
      ? `<a class="pager-link pager-link--${dir}" href="${x.href}" rel="${dir}">${dir === "prev" ? icon("arrowL") : ""}<span><small>${esc(dir === "prev" ? t.prev : t.next)}</small><span class="pager-title">${x.label}</span></span>${dir === "next" ? icon("arrowR") : ""}</a>`
      : "<span></span>";
  return `<nav class="pager" aria-label="${esc(t.pagerLabel)}">${side(prev, "prev")}${side(next, "next")}</nav>`;
}

/** Home hero: eyebrow, title, lede paragraphs, actions, stat row, and a slot kit.js fills with the learner's progress. */
export function hero({ eyebrow, title, lede = "", actions = [], stats = [] }) {
  return `<section class="hero">
<div class="hero-text"><p class="eyebrow">${eyebrow}</p><h1>${title}</h1>${lede}
<div class="hero-actions">${actions.map((a, i) => `<a class="btn${i ? " btn--ghost" : ""}" href="${a.href}">${a.label}${i ? "" : icon("arrowR")}</a>`).join("")}</div></div>
${stats.length ? `<dl class="stats">${stats.map((s) => `<div><dt>${esc(s.label)}</dt><dd>${esc(s.value)}</dd></div>`).join("")}</dl>` : ""}
<div class="hero-progress" data-progress-home hidden></div>
</section>`;
}

/** Course map: one card per module. kit.js adds done / current state. */
export function moduleGrid(items, heading) {
  return `<section class="course-map" aria-labelledby="course-map-h"><h2 id="course-map-h">${esc(heading)}</h2><ol class="map">${items
    .map(
      (m) => `<li><a class="map-card" href="${m.href}" data-module="${esc(m.module)}"${m.core ? " data-core" : ""}>
<span class="map-num">${esc(m.num)}</span><span class="map-title">${m.label}</span>${m.meta ? `<span class="map-meta">${esc(m.meta)}</span>` : ""}<span class="map-status" aria-hidden="true">${icon("check")}</span></a></li>`
    )
    .join("")}</ol></section>`;
}

export function tocHtml(toc, label) {
  if (toc.length < 3) return "";
  return `<nav class="toc" aria-label="${esc(label)}"><p class="toc-h">${esc(label)}</p><ul>${toc.map((h) => `<li><a href="#${h.id}">${esc(h.text)}</a></li>`).join("")}</ul></nav>`;
}

/**
 * Full HTML page.
 * opts: { lang, course (1|2|3), title, description, assets (URL prefix for kit.css/kit.js), brand: {href, series, name},
 *         langSwitch: [{ code, href, current }], nav, main, toc, menuLabel, skip, data: {module}, scripts }
 */
export function page(o) {
  const hasMermaid = o.main.includes('class="mermaid"');
  const dataAttrs = Object.entries(o.data ?? {}).filter(([, v]) => v != null).map(([k, v]) => ` data-${k}="${esc(v)}"`).join("");
  return `<!doctype html>
<html lang="${o.lang}" data-course="${o.course}"${o.progressKey ? ` data-progress-key="${esc(o.progressKey)}"` : ""}>
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>${esc(o.title)}</title>
${o.description ? `<meta name="description" content="${esc(o.description)}">` : ""}
<meta name="theme-color" content="#f6f3ec" media="(prefers-color-scheme: light)">
<meta name="theme-color" content="#131210" media="(prefers-color-scheme: dark)">
<link rel="preconnect" href="https://fonts.googleapis.com">
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
<link rel="stylesheet" href="${FONTS_HREF}">
<link rel="stylesheet" href="${o.assets}kit.css">
<link rel="icon" href="data:image/svg+xml,${encodeURIComponent(favicon(o.mark ?? o.course, o.course))}">
${o.alternate ?? ""}
${o.head ?? ""}
</head>
<body${dataAttrs}>
<a class="skip" href="#main">${esc(o.skip)}</a>
<header class="topbar">
  <button class="menu-btn" type="button" aria-controls="sidebar" aria-expanded="false" aria-label="${esc(o.menuLabel)}">${icon("menu")}</button>
  <a class="brand" href="${o.brand.href}"><span class="brand-mark${String(o.mark ?? o.course).length > 1 ? " brand-mark--wide" : ""}" aria-hidden="true">${esc(o.mark ?? o.course)}</span><span class="brand-text"><span class="brand-series">${esc(o.brand.series)}</span><span class="brand-name">${esc(o.brand.name)}</span></span></a>
  <span class="topbar-spacer"></span>
  <nav class="lang-switch" aria-label="Language / Idioma">${o.langSwitch
    .map((l) => (l.current ? `<span aria-current="true" lang="${l.code}">${l.code.toUpperCase()}</span>` : `<a href="${l.href}" hreflang="${l.code}" lang="${l.code}" data-lang="${l.code}">${l.code.toUpperCase()}</a>`))
    .join("")}</nav>
</header>
<div class="shell">
  <aside id="sidebar" class="sidebar">${o.nav}</aside>
  <main id="main" class="content"><article class="prose">${o.main}</article></main>
  <aside class="rail">${o.toc ?? ""}</aside>
</div>
<div class="scrim" hidden></div>
${bottomBar(o)}
<script src="${o.assets}kit.js" defer></script>
${o.scripts ?? ""}
${hasMermaid ? mermaidScript() : ""}
</body>
</html>`;
}

function bottomBar(o) {
  const b = o.bottom ?? {}, t = o.t;
  const cell = (x, label, ic, cls = "") =>
    x ? `<a class="${cls}" href="${x}">${icon(ic)}<span>${esc(label)}</span></a>` : `<a class="${cls}" aria-disabled="true">${icon(ic)}<span>${esc(label)}</span></a>`;
  const contents = `<button type="button" aria-controls="sidebar" aria-expanded="false">${icon("book")}<span>${esc(t.contents)}</span></button>`;
  const cells = b.prev !== undefined || b.next !== undefined
    ? [cell(b.prev, t.prev, "arrowL"), contents, cell(b.next, t.next, "arrowR", "bb-next")]
    : [cell(b.home, t.home, "compass"), contents, cell(b.practice, t.practice, "cards")];
  return `<nav class="bottombar" aria-label="${esc(t.contents)}">${cells.join("")}</nav>`;
}

function favicon(n, course = n) {
  const c = { 1: "#3a3fc4", 2: "#1f7a4d", 3: "#b8321f" }[course] ?? "#1b1a17";
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32"><rect width="32" height="32" rx="7" fill="${c}"/><text x="16" y="23" font-family="Georgia,serif" font-size="${String(n).length > 1 ? 14 : 20}" font-weight="600" fill="#fff" text-anchor="middle">${n}</text></svg>`;
}

function mermaidScript() {
  return `<script type="module">
const { default: mermaid } = await import("${MERMAID}");
const cs = getComputedStyle(document.documentElement), v = (n) => cs.getPropertyValue(n).trim();
mermaid.initialize({ startOnLoad: false, theme: "base", fontFamily: "IBM Plex Sans, system-ui, sans-serif",
  themeVariables: { fontFamily: "IBM Plex Sans, system-ui, sans-serif", fontSize: "15px", background: v("--surface"),
    primaryColor: v("--surface"), primaryBorderColor: v("--accent"), primaryTextColor: v("--ink"), secondaryColor: v("--accent-soft"),
    tertiaryColor: v("--sunken"), lineColor: v("--muted"), textColor: v("--ink"), noteBkgColor: v("--sunken"), noteBorderColor: v("--line-strong"),
    actorBkg: v("--surface"), actorBorder: v("--accent"), signalColor: v("--ink-2"), clusterBkg: v("--sunken"), clusterBorder: v("--line-strong"), edgeLabelBackground: v("--paper") } });
await mermaid.run({ querySelector: "pre.mermaid" });
</script>`;
}
