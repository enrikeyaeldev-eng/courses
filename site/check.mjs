// Sanity checks on the built site: every page exists in both languages, and nothing that must stay local leaks.
import fs from "node:fs";
import path from "node:path";

const dist = path.join(path.dirname(new URL(import.meta.url).pathname), "dist");
const pages = (lang) => {
  const out = [];
  const walk = (d) => { for (const f of fs.readdirSync(d)) { const p = path.join(d, f); fs.statSync(p).isDirectory() ? walk(p) : f === "index.html" && out.push(path.relative(path.join(dist, lang), p)); } };
  walk(path.join(dist, lang));
  return out.sort();
};
const problems = [];
const en = pages("en"), es = pages("es");
for (const p of en) if (!es.includes(p)) problems.push(`missing Spanish page: ${p}`);
for (const p of es) if (!en.includes(p)) problems.push(`missing English page: ${p}`);

const forbidden = [
  [/\/\/ >>> LAB|=== STARTER/, "solution marker"],
  [/\bsk-[A-Za-z0-9_-]{20,}/, "OpenAI-style key"],
  [/\bAKIA[0-9A-Z]{16}\b/, "AWS access key"],
  [/BEGIN (RSA |EC )?PRIVATE KEY/, "private key"],
];
const walkAll = (d) => fs.readdirSync(d).flatMap((f) => { const p = path.join(d, f); return fs.statSync(p).isDirectory() ? walkAll(p) : [p]; });
for (const file of walkAll(dist)) {
  if (/\.(env|cs|py)$/.test(file)) problems.push(`unexpected file type in site: ${file}`);
  const text = fs.readFileSync(file, "utf8");
  for (const [rx, what] of forbidden) if (rx.test(text)) problems.push(`${what} in ${path.relative(dist, file)}`);
}
console.log(`${en.length} English pages, ${es.length} Spanish pages`);
if (problems.length) { console.error(problems.join("\n")); process.exit(1); }
console.log("site check OK");
