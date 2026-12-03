// Reads the three courses and normalises them into one page/quiz/card/glossary model.
// Nothing here renders HTML. Nothing here reads solutions, tests, gateway source or secrets.
import fs from "node:fs";
import path from "node:path";

export const LANGS = ["en", "es"];

// ---------------------------------------------------------------- small helpers
const exists = (p) => fs.existsSync(p);
const read = (p) => fs.readFileSync(p, "utf8");
const h1 = (md) => md.match(/^#\s+(.+?)\s*$/m)?.[1] ?? null;

/** Strip a leading `--- ... ---` block and return its key: value pairs. */
export function frontMatter(src) {
  const m = src.match(/^---\r?\n([\s\S]*?)\r?\n---\r?\n?/);
  if (!m) return { meta: {}, body: src };
  const meta = {};
  for (const line of m[1].split(/\r?\n/)) {
    const i = line.indexOf(":");
    if (i > 0) meta[line.slice(0, i).trim()] = line.slice(i + 1).trim().replace(/^(["'])(.*)\1$/, "$2");
  }
  return { meta, body: src.slice(m[0].length) };
}

/** Drop the "**English** · [Español](…)" line that exists for GitHub readers; the header has the toggle. */
export function stripLangSwitch(md) {
  return md
    .replace(/^\s*(\*\*English\*\*|\[English\]\([^)]*\))\s*·\s*(\*\*Español\*\*|\[Español\]\([^)]*\))\s*$/m, "")
    .replace(/^\s*🇲🇽\s*\*\*¿Prefieres español\?\*\*[^\n]*$/m, "")
    .replace(/^\s*🇬🇧\s*\*\*Prefer English\?\*\*[^\n]*$/m, "");
}

/**
 * Pick the file for a language: `foo.es.md` / `es/foo.md` when present, else the English one.
 * Returns { file, fallback } where fallback=true means "English shown on a Spanish page".
 */
function pick(root, enRel, lang, esRel) {
  if (lang === "en") return { file: enRel, fallback: false };
  const cand = esRel ?? enRel.replace(/\.md$/, ".es.md");
  return exists(path.join(root, cand)) ? { file: cand, fallback: false } : { file: enRel, fallback: true };
}

// ---------------------------------------------------------------- course 1
function course1(repo) {
  const root = path.join(repo, "course-1-ai-engineering");
  const modsDir = path.join(root, "course", "modules");
  const dirs = fs
    .readdirSync(modsDir)
    .filter((d) => fs.statSync(path.join(modsDir, d)).isDirectory())
    .sort((a, b) => (a.startsWith("e") ? 1 : 0) - (b.startsWith("e") ? 1 : 0) || a.localeCompare(b));

  const pages = [
    { slug: "", en: "README.md", group: "start", nav: { en: "Overview", es: "Resumen" } },
    { slug: "plan", en: "course/study-plan.md", group: "start", nav: { en: "Study plan", es: "Plan de estudio" } },
    { slug: "diagnostic", en: "course/diagnostic.md", group: "start", nav: { en: "Diagnostic", es: "Diagnóstico" } },
    { slug: "capstone", en: "CAPSTONE.md", group: "start", nav: { en: "Capstone contract", es: "Contrato del proyecto" } },
  ];
  for (const d of dirs) {
    const id = d.split("-")[0];
    pages.push({
      slug: id.startsWith("e") ? d : `m${d}`,
      en: `course/modules/${d}/README.md`,
      group: id.startsWith("e") ? "extensions" : "modules",
      module: id.toUpperCase(),
      quizModule: id.toUpperCase(),
      nav: null, // taken from the page's own H1
    });
    if (exists(path.join(root, `course/modules/${d}/quiz.md`))) {
      pages.push({ slug: `${id.startsWith("e") ? d : `m${d}`}/quiz`, en: `course/modules/${d}/quiz.md`, group: null, hidden: true, kind: "quizmd" });
    }
  }
  pages.push(
    { slug: "design", en: "design.md", group: "about", nav: { en: "Course design", es: "Diseño del curso" } },
    { slug: "research", en: "research/report.md", group: "about", nav: { en: "Research & sources", es: "Investigación y fuentes" } },
    { slug: "self-check", en: "evaluation/self-check.md", group: "about", nav: { en: "Builder's self-check", es: "Autoverificación" } },
  );

  // quiz.json: [{ id, module, type, answer?, en:{question,options?,explanation?}, es:{…} }]
  const quiz = [];
  for (const q of JSON.parse(read(path.join(root, "course/data/quiz.json")))) {
    quiz.push({
      id: `c1-${q.id}`,
      course: "c1",
      module: q.module,
      type: q.type === "mcq" ? "mcq" : "recall",
      answer: q.answer,
      en: q.en,
      es: q.es,
    });
  }
  const cards = JSON.parse(read(path.join(root, "course/data/flashcards.json"))).map((c) => ({
    id: `c1-${c.id}`,
    course: "c1",
    module: c.module,
    en: c.en,
    es: c.es,
  }));

  return {
    id: "c1",
    root,
    repoDir: "course-1-ai-engineering",
    order: 1,
    title: { en: "Build the gateway", es: "Construye el gateway" },
    subtitle: {
      en: "AI engineering in .NET: IChatClient, structured output, tools, MCP, RAG, evals, routing and observability.",
      es: "Ingeniería de IA en .NET: IChatClient, salida estructurada, herramientas, MCP, RAG, evals, enrutamiento y observabilidad.",
    },
    hours: { min: 53, full: 65 },
    weeks: { en: "about 4 weeks", es: "unas 4 semanas" },
    status: "ready",
    pages,
    quiz,
    cards,
    glossary: [],
    pick: (enRel, lang) => pick(root, enRel, lang),
  };
}

// ---------------------------------------------------------------- course 2
// Course 2 ships bilingual lesson pages under content/{en,es}/, plus quizzes and
// flashcards in content/data/. Its labs carry their own hints, which we publish on a
// single lab-hints page rather than inside the lessons (the lessons already link the labs).
function course2(repo) {
  const root = path.join(repo, "course-2-platform");
  const labsDir = path.join(root, "labs");
  const labIds = fs
    .readdirSync(labsDir)
    .filter((d) => fs.statSync(path.join(labsDir, d)).isDirectory())
    .sort((a, b) => a.localeCompare(b, "en", { numeric: true }));

  const labs = labIds.map((dir) => {
    const y = read(path.join(labsDir, dir, "lab.yaml"));
    const field = (k) => y.match(new RegExp(`^${k}:\\s*"?(.*?)"?\\s*$`, "m"))?.[1] ?? null;
    const hintFile = (lang) => {
      const f = path.join(labsDir, dir, lang === "es" ? "hints.es.md" : "hints.md");
      return exists(f) ? read(f) : null;
    };
    return {
      id: dir.split("-")[0],
      dir,
      title: field("title"),
      module: field("module"),
      hours: Number(field("hours") ?? 0),
      minimumPath: field("minimum_path") === "true",
      gateFor: field("gate_for"),
      hints: { en: hintFile("en"), es: hintFile("es") },
      page: field("page"),
    };
  });

  // One site page per lesson file; the module id comes from the file's own front matter.
  const enDir = path.join(root, "content", "en");
  const files = fs.readdirSync(enDir).filter((f) => f.endsWith(".md")).sort();
  const pages = [];
  for (const f of files) {
    const base = f.replace(/\.md$/, "");
    const en = frontMatter(read(path.join(enDir, f))).meta;
    const esPath = path.join(root, "content", "es", f);
    const es = exists(esPath) ? frontMatter(read(esPath)).meta : {};
    const module = en.module ?? null;
    const isStart = base === "00-start-here";
    pages.push({
      slug: isStart ? "" : base,
      en: `content/en/${f}`,
      es: `content/es/${f}`,
      group: isStart ? "start" : "modules",
      module,
      quizModule: module,
      nav: { en: en.title ?? base, es: es.title ?? en.title ?? base },
      titleOverride: { en: en.title, es: es.title },
      minutes: Number(en.minutes ?? 0),
    });
  }
  pages.push(
    { slug: "labs", group: "start", kind: "c2labs", nav: { en: "All labs & hints", es: "Todos los labs y pistas" } },
    { slug: "capstone", en: "CAPSTONE.md", group: "start", nav: { en: "Capstone contract", es: "Contrato del proyecto" } },
    { slug: "design", en: "design.md", group: "about", nav: { en: "Course design", es: "Diseño del curso" } },
    { slug: "research", en: "research/report.md", group: "about", nav: { en: "Research & sources", es: "Investigación y fuentes" } },
  );

  // quizzes.json: { pages: [{ page, module, warmup: [...], check: [{ id, en:{q,a}, es:{q,a} }] }] }
  const quiz = [];
  const qf = path.join(root, "content", "data", "quizzes.json");
  if (exists(qf)) {
    for (const pg of JSON.parse(read(qf)).pages ?? []) {
      for (const [kind, list] of [["warmup", pg.warmup], ["check", pg.check]]) {
        for (const q of list ?? []) {
          quiz.push({
            id: `c2-${q.id ?? `${pg.page}-${kind}-${quiz.length}`}`,
            course: "c2",
            module: pg.module,
            type: "recall",
            en: { question: q.en?.q ?? "", answer: q.en?.a ?? "" },
            es: { question: q.es?.q ?? q.en?.q ?? "", answer: q.es?.a ?? q.en?.a ?? "" },
          });
        }
      }
    }
  }

  // flashcards.json: { cards: [{ id, module, en:{q,a}, es:{q,a} }] }
  const cards = [];
  const ff = path.join(root, "content", "data", "flashcards.json");
  if (exists(ff)) {
    for (const c of JSON.parse(read(ff)).cards ?? []) {
      cards.push({
        id: `c2-${c.id}`,
        course: "c2",
        module: c.module,
        en: { front: c.en?.q ?? "", back: c.en?.a ?? "" },
        es: { front: c.es?.q ?? c.en?.q ?? "", back: c.es?.a ?? c.en?.a ?? "" },
      });
    }
  }

  return {
    id: "c2",
    root,
    repoDir: "course-2-platform",
    order: 2,
    title: { en: "Deploy and run it", es: "Despliégalo y opéralo" },
    subtitle: {
      en: "Platform engineering: containers, Kubernetes, Helm, GitLab CI, Terraform and operating an AI service.",
      es: "Ingeniería de plataforma: contenedores, Kubernetes, Helm, GitLab CI, Terraform y operación de un servicio de IA.",
    },
    hours: { min: 63, full: 77 },
    weeks: { en: "3.5–5 weeks", es: "3.5–5 semanas" },
    status: "ready",
    labs,
    pages,
    quiz,
    cards,
    glossary: [],
    pick: (enRel, lang) => {
      const p = pages.find((x) => x.en === enRel);
      return pick(root, enRel, lang, p?.es);
    },
  };
}

// ---------------------------------------------------------------- course 3
function course3(repo) {
  const root = path.join(repo, "course-3-security");
  const enDir = path.join(root, "content", "en");
  const files = fs.readdirSync(enDir).filter((f) => f.endsWith(".md")).sort();

  const SLUG = { index: "", "study-plan": "plan", glossary: "glossary", "own-gateway": "own-gateway" };
  const meta = (f, lang) => {
    const p = path.join(root, "content", lang, f);
    return exists(p) ? frontMatter(read(p)).meta : null;
  };

  const pages = [];
  for (const f of files) {
    const base = f.replace(/\.md$/, "");
    const isModule = /^M\d\d/.test(base);
    const slug = isModule ? base.toLowerCase() : SLUG[base] ?? base;
    const en = meta(f, "en") ?? {};
    const es = meta(f, "es") ?? {};
    pages.push({
      slug,
      en: `content/en/${f}`,
      es: `content/es/${f}`,
      group: isModule ? "modules" : base === "index" ? "start" : "start",
      module: isModule ? base.slice(0, 3) : undefined,
      quizModule: isModule ? base.slice(0, 3) : undefined,
      nav: { en: en.nav ?? base, es: es.nav ?? en.nav ?? base },
      titleOverride: { en: en.title, es: es.title },
    });
  }
  pages.push(
    { slug: "hints", group: "start", kind: "c3hints", nav: { en: "Lab hints", es: "Pistas de los labs" } },
    { slug: "design", en: "design.md", group: "about", nav: { en: "Course design", es: "Diseño del curso" } },
    { slug: "research", en: "research/report.md", group: "about", nav: { en: "Research & sources", es: "Investigación y fuentes" } },
    { slug: "self-check", en: "evaluation/self-check.md", group: "about", nav: { en: "Builder's self-check", es: "Autoverificación" } },
    { slug: "verification", en: "evaluation/verify-reference.md", group: "about", nav: { en: "Lab verification", es: "Verificación de labs" } },
  );

  // quizzes/Mxx.json: { module, questions: [{ id, type:'short'|'mc', q:{en,es}, options:{en,es}, answer, model:{en,es}, explanation:{en,es} }] }
  const quiz = [];
  const qDir = path.join(root, "content", "quizzes");
  for (const f of fs.readdirSync(qDir).filter((f) => f.endsWith(".json")).sort()) {
    const file = JSON.parse(read(path.join(qDir, f)));
    for (const q of file.questions ?? []) {
      const mc = q.type === "mc";
      quiz.push({
        id: `c3-${q.id}`,
        course: "c3",
        module: file.module,
        type: mc ? "mcq" : "recall",
        answer: mc ? q.answer : undefined,
        en: {
          question: q.q?.en ?? "",
          ...(mc ? { options: q.options?.en ?? [] } : { answer: q.model?.en ?? "" }),
          ...(q.explanation?.en ? { explanation: q.explanation.en } : {}),
        },
        es: {
          question: q.q?.es ?? q.q?.en ?? "",
          ...(mc ? { options: q.options?.es ?? q.options?.en ?? [] } : { answer: q.model?.es ?? q.model?.en ?? "" }),
          ...(q.explanation?.es ? { explanation: q.explanation.es } : {}),
        },
      });
    }
  }

  // Anki TSV decks: front \t back \t "ai-security M00"
  const deck = (lang) => {
    const f = path.join(root, "flashcards", lang === "es" ? "deck-es.tsv" : "deck-en.tsv");
    if (!exists(f)) return [];
    return read(f)
      .split(/\r?\n/)
      .filter((l) => l.trim() && !l.startsWith("#"))
      .map((l) => l.split("\t"))
      .filter((c) => c.length >= 2)
      .map(([front, back, tags = ""]) => ({ front, back, module: tags.match(/M\d\d/)?.[0] ?? "M00" }));
  };
  const en = deck("en"), es = deck("es");
  const cards = en.map((c, i) => ({
    id: `c3-card-${String(i).padStart(3, "0")}`,
    course: "c3",
    module: c.module,
    en: { front: c.front, back: c.back },
    es: es[i] ? { front: es[i].front, back: es[i].back } : { front: c.front, back: c.back },
  }));

  const glossary = JSON.parse(read(path.join(root, "content", "glossary.json"))).map((g, i) => ({
    id: `c3-g-${i}`,
    course: "c3",
    en: g.en,
    es: g.es ?? g.en,
  }));

  const hints = [];
  const labsDir = path.join(root, "labs");
  for (const dir of fs.readdirSync(labsDir).sort()) {
    const body = (lang) => {
      const f = path.join(labsDir, dir, `hints.${lang}.md`);
      return exists(f) ? read(f) : null;
    };
    if (body("en") || body("es")) hints.push({ dir, en: body("en"), es: body("es") });
  }

  return {
    id: "c3",
    root,
    repoDir: "course-3-security",
    order: 3,
    title: { en: "Attack and secure it", es: "Atácalo y asegúralo" },
    subtitle: {
      en: "Securing AI systems: prompt injection, agent and MCP security, red teaming, governance.",
      es: "Seguridad en sistemas de IA: inyección de prompts, seguridad de agentes y MCP, red teaming, gobernanza.",
    },
    hours: { min: 46, full: 65 },
    weeks: { en: "3–4 weeks", es: "3–4 semanas" },
    status: "ready",
    pages,
    quiz,
    cards,
    glossary,
    hints,
    pick: (enRel, lang) => {
      const p = pages.find((x) => x.en === enRel);
      return pick(root, enRel, lang, p?.es);
    },
  };
}

export function loadCourses(repo) {
  return [course1(repo), course2(repo), course3(repo)].sort((a, b) => a.order - b.order);
}
