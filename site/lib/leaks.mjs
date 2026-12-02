// Last line of defence: nothing secret- or solution-shaped may reach dist/.
// Course 3 had this check and it is worth having for all three courses, so it lives here.
import fs from "node:fs";
import path from "node:path";

const RULES = [
  { why: "looks like a captured flag", re: /FLAG\{[A-Za-z0-9]+-[0-9a-f]{8,}\}/ },
  { why: "reference-solution marker", re: /REFERENCE SOLUTION/ },
  { why: "seeded course secret", re: /install-secret"?\s*:|svc-directory-godmode|demo-bedrock-key/ },
  { why: "private key block", re: /-----BEGIN (?:RSA |EC |OPENSSH |PGP )?PRIVATE KEY-----/ },
  { why: "AWS access key id", re: /\bAKIA[0-9A-Z]{16}\b/ },
  { why: "OpenAI-style API key", re: /\bsk-[A-Za-z0-9]{32,}\b/ },
  { why: "GitHub token", re: /\bgh[pousr]_[A-Za-z0-9]{36,}\b/ },
  { why: "Slack token", re: /\bxox[abprs]-[A-Za-z0-9-]{10,}\b/ },
  // A .env file or an answer key should never be copied into the site.
  { why: "answer key content", re: /"answer_key"|answer-key\.json["'\s]*:/ },
];

// Lesson text legitimately *talks about* keys and flags. These are the known-safe mentions.
const ALLOW = [
  /FLAG\{L\d\d[a-z]?-xxxxxxxxxxxx\}/,       // the placeholder in instructions
  /FLAG\{L\d\d[a-z]?-…\}/,
  /FLAG\{…\}/,
  /sk-REDACTED|sk-xxx|sk-\.\.\./,
];

export function scanForLeaks(dist) {
  const found = [];
  const walk = (dir) => {
    for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
      const p = path.join(dir, e.name);
      if (e.isDirectory()) { walk(p); continue; }
      if (!/\.(html|js|json|css|txt|md)$/.test(e.name)) continue;
      const s = fs.readFileSync(p, "utf8");
      for (const r of RULES) {
        const m = s.match(r.re);
        if (!m) continue;
        if (ALLOW.some((a) => a.test(m[0]))) continue;
        found.push({ file: path.relative(dist, p), why: r.why, sample: m[0].slice(0, 60) });
      }
    }
  };
  walk(dist);
  return found;
}
