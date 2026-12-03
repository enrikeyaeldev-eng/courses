// Builds the reading site into site/dist from ../content (EN + ES). No .NET, Docker, Ollama or secrets needed.
// Publishes ONLY: content/{en,es}/*.md, content/quizzes/*.json, content/glossary.json, content/diagnostic.json,
// and labs/*/hints.{en,es}.md. Lab solutions, answer keys and the gateway are never copied.
// Look and behaviour come from the shared series kit (site/kit/, synced from shared/site-kit/).
import { readFileSync, writeFileSync, mkdirSync, readdirSync, rmSync, existsSync, copyFileSync } from "node:fs";
import { join, dirname, basename } from "node:path";
import { fileURLToPath } from "node:url";
import { marked } from "marked";
import { codeBlock, enhance, esc, navHtml, pager, hero, moduleGrid, tocHtml, page, splitTitle } from "./kit/kit.mjs";

const here = dirname(fileURLToPath(import.meta.url));
const root = join(here, "..");
const content = join(root, "content");
const dist = join(here, "dist");
const LANGS = ["en", "es"];
const UI = {
  en: { lang: "English", quiz: "Quiz", flashcards: "Flashcards", hints: "Lab hints", glossary: "Glossary", plan: "Study plan", home: "Home",
        quizIntro: "Pick a module. Answer from memory first, then check: retrieval is what makes it stick.",
        cardsIntro: "Questions and glossary terms, spaced over days. Cards you mark Good come back later; Again comes back this session.",
        hintsIntro: "Stuck on a lab? Open one hint at a time, and try for a few more minutes before opening the next.",
        skip: "Skip to content", series: "AI Gateway series", name: "Secure the gateway", start: "Start here", practice: "Practice", modules: "Modules",
        menu: "Open the course menu", contents: "Contents", prev: "Previous", next: "Next", pagerLabel: "Lessons", onPage: "On this page",
        module: "Module", of: "of", quizCta: "Test yourself: module quiz", hintsCta: "Stuck on the lab? Hints", startCta: "Start Module 00", planCta: "See the study plan",
        map: "The course, module by module", hours: "h minimum",
        stats: [["Modules", "13"], ["Minimum path", "≈ 46 h"], ["Cost", "Free"]],
        howto: [["Read on any device", "Lessons work on your phone. Read on the train, practise at your desk."], ["Attack, then fix, at a computer", "Each module has a lab against a deliberately vulnerable gateway on your laptop."], ["Practise to remember", "Short quizzes and flashcards bring it back over the following days."]] },
  es: { lang: "Español", quiz: "Quiz", flashcards: "Tarjetas", hints: "Pistas de labs", glossary: "Glosario", plan: "Plan de estudio", home: "Inicio",
        quizIntro: "Elige un módulo. Responde primero de memoria y luego revisa: recordar es lo que fija el aprendizaje.",
        cardsIntro: "Preguntas y términos del glosario, espaciados en días. Las que marcas Bien regresan después; Otra vez regresa en esta sesión.",
        hintsIntro: "¿Atorado en un lab? Abre una pista a la vez e intenta unos minutos más antes de abrir la siguiente.",
        skip: "Saltar al contenido", series: "Serie AI Gateway", name: "Asegura el gateway", start: "Empieza aquí", practice: "Practica", modules: "Módulos",
        menu: "Abrir el menú del curso", contents: "Contenido", prev: "Anterior", next: "Siguiente", pagerLabel: "Lecciones", onPage: "En esta página",
        module: "Módulo", of: "de", quizCta: "Ponte a prueba: quiz del módulo", hintsCta: "¿Atorado en el lab? Pistas", startCta: "Empezar el Módulo 00", planCta: "Ver el plan de estudio",
        map: "El curso, módulo por módulo", hours: "h mínimo",
        stats: [["Módulos", "13"], ["Ruta mínima", "≈ 46 h"], ["Costo", "Gratis"]],
        howto: [["Lee en cualquier dispositivo", "Las lecciones funcionan en el celular. Lee en el camino y practica en tu escritorio."], ["Ataca y corrige en una computadora", "Cada módulo tiene un lab contra un gateway vulnerable a propósito en tu laptop."], ["Practica para recordar", "Quizzes cortos y tarjetas te lo traen de vuelta en los días siguientes."]] },
};

function frontMatter(src) {
  const m = src.match(/^---\n([\s\S]*?)\n---\n/);
  if (!m) return { meta: {}, body: src };
  const meta = Object.fromEntries(m[1].split("\n").map(l => l.split(/:\s(.*)/s)).filter(p => p.length >= 2).map(([k, v]) => [k.trim(), v.trim()]));
  return { meta, body: src.slice(m[0].length) };
}

const isMod = (slug) => /^M\d\d/.test(slug);
const num = (slug) => slug.slice(1, 3);
const pages = {}; // lang -> [{slug,title,nav}]
const modTitle = (p) => splitTitle(p.title).title;

function renderMd(md) {
  const renderer = new marked.Renderer();
  renderer.code = ({ text, lang }) => codeBlock(text, lang);
  renderer.link = function ({ href, title, tokens }) {
    const text = this.parser.parseInline(tokens);
    const local = href.replace(/^([A-Za-z0-9-]+)\.md(#.*)?$/, "$1.html$2");
    const external = /^https?:/.test(local);
    const cls = !external ? "" : local.startsWith("https://github.com/") ? ' class="gh"' : ' class="ext"';
    return `<a href="${esc(local)}"${cls}${title ? ` title="${esc(title)}"` : ""}${external ? ' target="_blank" rel="noopener"' : ""}>${text}</a>`;
  };
  return marked.parse(md, { renderer, gfm: true });
}

function nav(lang, slug) {
  const t = UI[lang];
  const find = (s) => pages[lang].find((p) => p.slug === s);
  const item = (s, label, icon) => ({ href: `${s}.html`, label: esc(label), icon, current: s === slug });
  return navHtml([
    { label: t.start, items: [item("index", t.home, "compass"), item("study-plan", t.plan, "clock"), find("own-gateway") && item("own-gateway", modTitle(find("own-gateway")), "flask")].filter(Boolean) },
    { label: t.practice, items: [item("quiz", t.quiz, "target"), item("flashcards", t.flashcards, "cards"), item("hints", t.hints, "info"), item("glossary", t.glossary, "book")] },
    { label: t.modules, items: pages[lang].filter((p) => isMod(p.slug)).map((p) => ({ href: `${p.slug}.html`, label: esc(modTitle(p)), num: num(p.slug), current: p.slug === slug, module: p.slug, core: true })) },
  ], t.modules);
}

function layout(lang, slug, title, body, { toc = [], data = {}, bottom, scripts = "" } = {}) {
  const t = UI[lang], other = lang === "en" ? "es" : "en";
  return page({
    lang, course: 3, title: `${title} · ${t.name}`, description: "Securing AI Systems — Course 3",
    assets: "../assets/", skip: t.skip, menuLabel: t.menu, t,
    head: `<script>try{localStorage.setItem('lang','${lang}')}catch(e){}</script>`,
    brand: { href: "index.html", series: t.series, name: t.name },
    langSwitch: [{ code: lang, current: true }, { code: other, href: `../${other}/${slug}.html` }].sort((a, b) => a.code.localeCompare(b.code)),
    nav: nav(lang, slug), main: body, toc: tocHtml(toc, t.onPage), data,
    bottom: bottom ?? { home: "index.html", practice: "flashcards.html" }, scripts,
  });
}

rmSync(dist, { recursive: true, force: true });
mkdirSync(join(dist, "assets"), { recursive: true });
for (const f of ["kit.css", "kit.js"]) copyFileSync(join(here, "kit", f), join(dist, "assets", f));
for (const f of ["quiz.js", "flashcards.js"]) copyFileSync(join(here, f), join(dist, "assets", f));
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
  const mods = pages[lang].filter((p) => isMod(p.slug));
  const indexMd = frontMatter(readFileSync(join(content, lang, "index.md"), "utf8")).body;
  const minHours = Object.fromEntries([...indexMd.matchAll(/\[(M\d\d)\]\([^)]*\)\s*\|[^|]*\|\s*([\d.,]+)\s*\|/g)].map((m) => [m[1], m[2]]));

  for (const p of pages[lang]) {
    const { body } = frontMatter(readFileSync(join(content, lang, p.slug + ".md"), "utf8"));
    if (p.slug === "index") {
      writeFileSync(join(dist, lang, "index.html"), layout(lang, "index", splitTitle(p.title).title, homePage(lang, body, mods, minHours), { data: { home: "" } }));
      continue;
    }
    const mod = isMod(p.slug);
    const { html, toc } = enhance(renderMd(body), mod ? { eyebrow: `${t.module} ${num(p.slug)} ${t.of} ${num(mods.at(-1).slug)}` } : {});
    let out = html, bottom;
    if (mod) {
      const i = mods.indexOf(p), prev = mods[i - 1], next = mods[i + 1];
      const link = (x) => x && { href: `${x.slug}.html`, label: `${num(x.slug)} · ${esc(modTitle(x))}` };
      out += `<div class="lesson-end"><p class="cta"><a class="btn" href="quiz.html#${p.slug.slice(0, 3)}">${t.quizCta}</a></p>
<p class="cta"><a class="btn btn--ghost" href="hints.html">${t.hintsCta}</a></p>${pager(link(prev), link(next), t)}</div>`;
      bottom = { prev: prev ? `${prev.slug}.html` : null, next: next ? `${next.slug}.html` : null };
    }
    writeFileSync(join(dist, lang, p.slug + ".html"), layout(lang, p.slug, p.title, out, { toc, data: mod ? { module: p.slug, lesson: "" } : {}, bottom }));
  }

  // Hints page (progressive <details>); solutions are never published.
  let hints = `<header class="page-head"><p class="eyebrow">${t.practice}</p><h1>${t.hints}</h1><p class="lede">${t.hintsIntro}</p></header>`;
  const hintToc = [];
  for (const dir of readdirSync(join(root, "labs")).sort()) {
    const f = join(root, "labs", dir, `hints.${lang}.md`);
    if (!existsSync(f)) continue;
    hints += `<h2 id="${esc(dir)}">${esc(dir)}</h2>`;
    hintToc.push({ id: dir, text: dir });
    for (const sec of readFileSync(f, "utf8").split(/^## /m).filter(s => s.trim())) {
      const [head, ...rest] = sec.split("\n");
      hints += `<details><summary>${esc(head)}</summary>${renderMd(rest.join("\n"))}</details>`;
    }
  }
  writeFileSync(join(dist, lang, "hints.html"), layout(lang, "hints", t.hints, hints, { toc: hintToc }));

  const appData = `<script>const LANG=${JSON.stringify(lang)};</script>`;
  writeFileSync(join(dist, lang, "quiz.html"), layout(lang, "quiz", t.quiz,
    `<header class="page-head"><p class="eyebrow">${t.practice}</p><h1>${t.quiz}</h1><p class="lede">${t.quizIntro}</p></header><div id="app"></div>`,
    { scripts: appData + `<script src="../assets/quiz.js" defer></script>` }));
  writeFileSync(join(dist, lang, "flashcards.html"), layout(lang, "flashcards", t.flashcards,
    `<header class="page-head"><p class="eyebrow">${t.practice}</p><h1>${t.flashcards}</h1><p class="lede">${t.cardsIntro}</p></header><div id="app"></div>`,
    { scripts: appData + `<script src="../assets/flashcards.js" defer></script>` }));
}

// Home: hero (title, promise, actions, stats, your progress), how-to strip, module map, then the rest of index.md.
function homePage(lang, md, mods, minHours) {
  const t = UI[lang];
  const h1 = md.match(/^# (.+)$/m)?.[1] ?? "";
  const afterH1 = md.replace(/^# .+$/m, "");
  const firstH2 = afterH1.search(/^## /m);
  const intro = (firstH2 < 0 ? afterH1 : afterH1.slice(0, firstH2)).split(/\n\s*\n/).map((x) => x.trim()).filter(Boolean);
  const rest = firstH2 < 0 ? "" : afterH1.slice(firstH2);
  const lede = intro.map((x) => renderMd(x).replace(/^<p><strong>([\s\S]*)<\/strong><\/p>\s*$/, '<p class="lede">$1</p>')).join("");
  const map = moduleGrid(mods.map((p) => ({ href: `${p.slug}.html`, num: num(p.slug), label: esc(modTitle(p)), module: p.slug, core: true, meta: minHours[p.slug.slice(0, 3)] ? `★ ${minHours[p.slug.slice(0, 3)]} ${t.hours}` : "" })), t.map);
  const howto = `<ol class="howto">${t.howto.map(([b, s]) => `<li><span><b>${b}</b>${s}</span></li>`).join("")}</ol>`;
  return hero({
    eyebrow: lang === "es" ? "Curso 3" : "Course 3", title: esc(h1), lede,
    actions: [{ href: `${mods[0].slug}.html`, label: t.startCta }, { href: "study-plan.html", label: t.planCta }],
    stats: t.stats.map(([label, value]) => ({ label, value })),
  }) + howto + map + "<hr>" + enhance(renderMd(rest)).html;
}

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
