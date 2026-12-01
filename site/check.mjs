// Checks the built site. Run after `npm run build` (or just `npm test`).
//   1. every internal link resolves to a real file
//   2. both languages have the same set of pages
//   3. nothing secret- or solution-shaped was published
//   4. no page has content that would overflow a 360px phone screen
//   5. the structured data files parse and are non-empty
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { scanForLeaks } from "./lib/leaks.mjs";

const SITE = path.dirname(fileURLToPath(import.meta.url));
const DIST = path.join(SITE, "dist");
const problems = [];
const fail = (where, msg) => problems.push(`${where}: ${msg}`);

if (!fs.existsSync(DIST)) {
  console.error("dist/ is missing. Run: npm run build");
  process.exit(1);
}

const htmlFiles = [];
(function walk(d) {
  for (const e of fs.readdirSync(d, { withFileTypes: true })) {
    const p = path.join(d, e.name);
    if (e.isDirectory()) walk(p);
    else if (e.name.endsWith(".html")) htmlFiles.push(p);
  }
})(DIST);

// ---------------------------------------------------------------- 1. links
for (const f of htmlFiles) {
  const html = fs.readFileSync(f, "utf8");
  const rel = path.relative(DIST, f);
  for (const m of html.matchAll(/(?:href|src)="([^"]+)"/g)) {
    const href = m[1];
    if (/^(https?:|mailto:|tel:|data:|#|\/\/)/.test(href)) continue;
    const [p0] = href.split("#");
    if (!p0) continue;
    const target = path.resolve(path.dirname(f), p0);
    const candidates = [target, path.join(target, "index.html")];
    if (!candidates.some((c) => fs.existsSync(c))) fail(rel, `broken link → ${href}`);
  }
}

// ---------------------------------------------------------------- 2. language parity
const pagesOf = (lang) =>
  htmlFiles
    .filter((f) => path.relative(DIST, f).split(path.sep)[0] === lang)
    .map((f) => path.relative(path.join(DIST, lang), path.dirname(f)));
const en = new Set(pagesOf("en"));
const es = new Set(pagesOf("es"));
for (const p of en) if (!es.has(p)) fail("parity", `en/${p} has no es/ counterpart`);
for (const p of es) if (!en.has(p)) fail("parity", `es/${p} has no en/ counterpart`);

// ---------------------------------------------------------------- 3. leaks
for (const l of scanForLeaks(DIST)) fail(l.file, `${l.why} — ${l.sample}`);

// ---------------------------------------------------------------- 4. phone width
// Nothing can force a 360px viewport wider than itself. Code blocks and tables scroll
// (they have overflow-x), so the risk is an unbreakable word in ordinary prose or a
// heading. 42 characters at 16px is about 360px of text.
const LONG_WORD = /[^\s<>&"'`]{46,}/;
for (const f of htmlFiles) {
  const rel = path.relative(DIST, f);
  const html = fs.readFileSync(f, "utf8");
  // strip the things that are allowed to be wide because they scroll or wrap-anywhere
  const prose = html
    .replace(/<pre[\s\S]*?<\/pre>/g, "")
    .replace(/<code[\s\S]*?<\/code>/g, "")
    .replace(/<script[\s\S]*?<\/script>/g, "")
    .replace(/<style[\s\S]*?<\/style>/g, "")
    .replace(/<head[\s\S]*?<\/head>/g, "")
    .replace(/<a\b[^>]*>|<\/a>/g, "")        // links use overflow-wrap: anywhere
    .replace(/<[^>]+>/g, " ")
    .replace(/&[a-z]+;|&#\d+;/g, " ");
  const hit = prose.match(LONG_WORD);
  // URLs in visible text are fine: the stylesheet breaks them anywhere.
  if (hit && !/^https?:\/\//.test(hit[0]) && !hit[0].includes("/")) {
    fail(rel, `unbreakable ${hit[0].length}-char word may overflow a phone: ${hit[0].slice(0, 50)}`);
  }
  if (!/<meta name="viewport" content="width=device-width/.test(html)) fail(rel, "missing viewport meta");
  if (!/<title>/.test(html)) fail(rel, "missing <title>");
  if (!/lang="(en|es)"/.test(html)) fail(rel, "missing html lang");
}

// ---------------------------------------------------------------- 5. data files
for (const name of ["quiz.json", "flashcards.json", "glossary.json", "courses.json"]) {
  const p = path.join(DIST, "data", name);
  if (!fs.existsSync(p)) { fail("data", `${name} missing`); continue; }
  try {
    const v = JSON.parse(fs.readFileSync(p, "utf8"));
    if (!Array.isArray(v) || !v.length) fail("data", `${name} is empty`);
  } catch (e) {
    fail("data", `${name} does not parse: ${e.message}`);
  }
}

// ---------------------------------------------------------------- report
if (problems.length) {
  console.error(`\nSite check FAILED — ${problems.length} problem(s):`);
  const seen = new Set();
  for (const p of problems) {
    if (seen.has(p)) continue;
    seen.add(p);
    console.error("  " + p);
  }
  process.exit(1);
}
console.log(`Site check OK — ${htmlFiles.length} pages, links resolve, both languages in parity, no leaks, phone-safe.`);
