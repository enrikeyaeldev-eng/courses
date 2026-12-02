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
  // Anthropic (sk-ant-api03-…) and OpenAI project keys (sk-proj-…) contain hyphens/underscores, so the rule above missed them.
  { why: "Anthropic/OpenAI project API key", re: /\bsk-(?:ant|proj|svcacct|admin)-[A-Za-z0-9_-]{20,}/ },
  { why: "Google API key", re: /\bAIza[0-9A-Za-z_-]{35}\b/ },
  { why: "Hugging Face token", re: /\bhf_[A-Za-z0-9]{30,}\b/ },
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
      if (!/\.(html|js|json|css|txt|md|svg|xml)$/.test(e.name)) continue;
      const s = fs.readFileSync(p, "utf8");
      for (const r of RULES) {
        // Check every match: an allowed placeholder earlier on the page must not hide a real secret after it.
        for (const m of s.matchAll(new RegExp(r.re.source, r.re.flags.includes("g") ? r.re.flags : r.re.flags + "g"))) {
          if (ALLOW.some((a) => a.test(m[0]))) continue;
          found.push({ file: path.relative(dist, p), why: r.why, sample: m[0].slice(0, 60) });
          break;
        }
      }
    }
  };
  walk(dist);
  return found;
}
