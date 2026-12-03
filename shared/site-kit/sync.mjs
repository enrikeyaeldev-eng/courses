// Copies the shared design kit into each course site (site/kit/), so every site builds on its own.
//   node shared/site-kit/sync.mjs          → copy
//   node shared/site-kit/sync.mjs --check  → fail if a site's copy is out of date (used in CI)
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const KIT = path.dirname(fileURLToPath(import.meta.url));
const REPO = path.resolve(KIT, "../..");
const FILES = ["kit.css", "kit.js", "kit.mjs"];
// every course's own site/, plus the combined site at the repository root (site/)
const SITES = fs.readdirSync(REPO).filter((d) => /^course-/.test(d) && fs.existsSync(path.join(REPO, d, "site", "build.mjs")));
if (fs.existsSync(path.join(REPO, "site", "build.mjs"))) SITES.unshift(".");
const check = process.argv.includes("--check");
let stale = 0;
for (const site of SITES) {
  const dest = path.join(REPO, site, "site", "kit");
  fs.mkdirSync(dest, { recursive: true });
  for (const f of FILES) {
    const src = fs.readFileSync(path.join(KIT, f), "utf8");
    const target = path.join(dest, f);
    const cur = fs.existsSync(target) ? fs.readFileSync(target, "utf8") : null;
    if (cur === src) continue;
    if (check) { console.error(`out of date: ${path.relative(REPO, target)}`); stale++; }
    else { fs.writeFileSync(target, src); console.log(`updated ${path.relative(REPO, target)}`); }
  }
}
if (check && stale) { console.error("Run: node shared/site-kit/sync.mjs"); process.exit(1); }
if (check) console.log(`site kit in sync (${SITES.map((x) => (x === "." ? "site" : x)).join(", ")})`);
