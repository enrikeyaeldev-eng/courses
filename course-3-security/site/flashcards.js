// Flashcards from quiz questions + glossary, on the shared kit's spaced review (saved only in this browser).
(async () => {
  const Kit = window.Kit, app = document.getElementById("app");
  if (!Kit || !app) return;
  const [quizzes, glossary] = await Promise.all([fetch("../data/quizzes.json").then((r) => r.json()), fetch("../data/glossary.json").then((r) => r.json())]);
  const pick = (o) => (o && (o[LANG] ?? o.en)) || "";
  const cards = [];
  for (const m of quizzes) for (const q of m.questions)
    cards.push({ id: q.id, tag: m.module, front: pick(q.q), back: q.type === "mc" ? (q.options[LANG] ?? q.options.en)[q.answer] + (pick(q.explain) ? " — " + pick(q.explain) : "") : pick(q.model) });
  const gTag = LANG === "es" ? "Glosario" : "Glossary";
  for (const g of glossary) cards.push({ id: "g-" + g.en.term, tag: gTag, front: g[LANG].term, back: g[LANG].definition });
  // Earlier versions kept a box number per card under "boxes": carry it over as "due today".
  const migrate = () => {
    try {
      const old = JSON.parse(localStorage.getItem("boxes") || "null"); if (!old) return null;
      const day = Math.floor(Date.now() / 86400000), s = {};
      for (const id in old) s[id] = { box: Math.min(5, old[id] | 0), due: day };
      return s;
    } catch (e) { return null; }
  };
  Kit.flashcards(app, cards, { key: "course3.cards", filterKey: "course3.cards.tags", migrate });
})();
