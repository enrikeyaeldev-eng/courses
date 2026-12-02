// Sanity checks on the built site: every page exists in both languages, and nothing that must stay local leaks
// (lab solutions, hidden tests, checkers, secrets).
import fs from "node:fs";
import path from "node:path";

const dist = path.join(path.dirname(new URL(import.meta.url).pathname), "dist");
const root = path.resolve(dist, "../..");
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
if (en.length < 30) problems.push(`only ${en.length} English pages: lessons or quizzes are missing`);

const forbidden = [
  [/href="[^"]*\/(solution|hidden)(\/|")/, "link to a lab solution or hidden test"],
  [/href="[^"]*check\.sh/, "link to a checker"],
  [/\bsk-[A-Za-z0-9_-]{20,}/, "OpenAI-style key"],
  [/\bAKIA[0-9A-Z]{16}\b/, "AWS access key"],
  [/BEGIN (RSA |EC )?PRIVATE KEY/, "private key"],
  [/\bglpat-[A-Za-z0-9_-]{20}/, "GitLab token"],
];
// Distinctive lines that exist only in lab solutions must not appear anywhere in the site.
const solutionLines = [];
const labs = path.join(root, "labs");
const walkAll = (d) => fs.readdirSync(d).flatMap((f) => { const p = path.join(d, f); return fs.statSync(p).isDirectory() ? walkAll(p) : [p]; });
for (const lab of fs.readdirSync(labs)) {
  const sol = path.join(labs, lab, "solution");
  if (!fs.existsSync(sol)) continue;
  const starter = path.join(labs, lab, "starter");
  const starterText = fs.existsSync(starter) ? walkAll(starter).map((f) => fs.readFileSync(f, "utf8")).join("\n") : "";
  for (const f of walkAll(sol)) {
    if (!/\.(ya?ml|tf|sh|cs|md|json|tpl|txt)$|Dockerfile/.test(f)) continue;
    for (const line of fs.readFileSync(f, "utf8").split("\n")) {
      const l = line.trim();
      if (l.length >= 40 && !starterText.includes(l) && !/^(#|\/\/|- |\*|FROM )/.test(l)) solutionLines.push([l, path.relative(root, f)]);
    }
  }
}
let text = "";
for (const file of walkAll(dist)) {
  if (/\.(env|cs|py|sh|tf)$/.test(file)) problems.push(`unexpected file type in site: ${file}`);
  const t = fs.readFileSync(file, "utf8");
  text += t;
  for (const [rx, what] of forbidden) if (rx.test(t)) problems.push(`${what} in ${path.relative(dist, file)}`);
}
const leaked = solutionLines.filter(([l]) => text.includes(l) || text.includes(l.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;").replace(/"/g, "&quot;")));
// Lessons legitimately show some solution-shaped snippets; only report lines that are unique to a solution file.
for (const [l, f] of leaked.slice(0, 20)) problems.push(`solution line from ${f} appears in the site: ${l.slice(0, 80)}`);
console.log(`${en.length} English pages, ${es.length} Spanish pages; ${solutionLines.length} solution-only lines checked`);
if (problems.length) { console.error(problems.join("\n")); process.exit(1); }
console.log("site check OK");
