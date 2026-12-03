// Module quiz on the shared kit: pick a module (or open quiz.html#M03), one question per screen. Data: ../data/quizzes.json
(async () => {
  const Kit = window.Kit, app = document.getElementById("app");
  if (!Kit || !app) return;
  const data = await (await fetch("../data/quizzes.json")).json();
  const pick = (o) => (o && (o[LANG] ?? o.en)) || "";
  const area = document.createElement("div");
  const run = (mod) => {
    history.replaceState(null, "", "#" + mod);
    const qs = Kit.shuffle(data.find((m) => m.module === mod).questions).map((q) => ({
      question: pick(q.q),
      options: q.type === "mc" ? (q.options[LANG] ?? q.options.en) : null,
      answer: q.type === "mc" ? q.answer : pick(q.model),
      explanation: pick(q.explain),
    }));
    Kit.quiz(area, qs, { reshuffle: true, onFinish: (r, n) => Kit.progress.quiz(mod, r, n) });
  };
  const fromHash = location.hash.slice(1);
  const first = data.some((m) => m.module === fromHash) ? fromHash : data[0].module;
  Kit.chips(app, data.map((m) => m.module), [first], false, (sel) => sel[0] && run(sel[0]));
  app.append(area);
  run(first);
})();
