// Flashcards from quiz questions + glossary, with a simple Leitner box saved in this browser.
(async () => {
  const app = document.getElementById("app");
  const [quizzes, glossary] = await Promise.all([fetch("../data/quizzes.json").then(r => r.json()), fetch("../data/glossary.json").then(r => r.json())]);
  const pick = (o) => (o && (o[LANG] ?? o.en)) || "";
  const cards = [];
  for (const m of quizzes) for (const q of m.questions)
    cards.push({ id: q.id, front: pick(q.q), back: q.type === "mc" ? (q.options[LANG] ?? q.options.en)[q.answer] + (pick(q.explain) ? " — " + pick(q.explain) : "") : pick(q.model), tag: m.module });
  for (const g of glossary) cards.push({ id: "g-" + g.en.term, front: g[LANG].term, back: g[LANG].definition, tag: "glossary" });
  let boxes = {}; try { boxes = JSON.parse(localStorage.getItem("boxes") || "{}"); } catch (e) {}
  const save = () => { try { localStorage.setItem("boxes", JSON.stringify(boxes)); } catch (e) {} };
  const order = () => cards.slice().sort((a, b) => (boxes[a.id] || 0) - (boxes[b.id] || 0) || Math.random() - .5);
  let deck = order(), i = 0, flipped = false;
  const show = () => {
    const c = deck[i % deck.length];
    app.innerHTML = `<div class="card fc" id="c"><div><div class="muted">${c.tag} · box ${boxes[c.id] || 0}</div><p>${flipped ? c.back : c.front}</p></div></div>
      <p><button id="k">✅ ${UI.knew}</button> <button class="sec" id="r">🔁 ${UI.again}</button></p>`;
    app.querySelector("#c").onclick = () => { flipped = !flipped; show(); };
    app.querySelector("#k").onclick = () => { boxes[c.id] = Math.min(5, (boxes[c.id] || 0) + 1); save(); i++; flipped = false; show(); };
    app.querySelector("#r").onclick = () => { boxes[c.id] = 0; save(); i++; flipped = false; show(); };
  };
  show();
})();
