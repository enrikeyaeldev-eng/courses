// Course 1 study pages: module quiz, mixed review and flashcards, built on the shared kit (kit.js).
// Progress is stored only in this browser (localStorage). Nothing is sent anywhere.
(function () {
  "use strict";
  var Kit = window.Kit; if (!Kit) return;
  function data(id) { var s = document.getElementById(id); return s ? JSON.parse(s.textContent) : []; }
  function toItem(q, withTag) {
    var mc = Array.isArray(q.options);
    return { question: q.question, options: mc ? q.options : null, answer: q.answer, explanation: q.explanation || "", tag: withTag ? q.module : null };
  }
  var store = {
    get: function (k, d) { try { var v = localStorage.getItem(k); return v ? JSON.parse(v) : d; } catch (e) { return d; } },
    set: function (k, v) { try { localStorage.setItem(k, JSON.stringify(v)); } catch (e) {} }
  };

  // Module quiz
  var quiz = document.querySelector(".quiz");
  if (quiz) {
    var mod = quiz.dataset.module;
    Kit.quiz(quiz, data("quiz-data").map(function (q) { return toItem(q, false); }), { onFinish: function (r, n) { Kit.progress.quiz(mod, r, n); } });
  }

  // Mixed (interleaved) review: pick modules, then 10 random questions.
  var mixed = document.querySelector(".mixed");
  if (mixed) {
    var all = data("quiz-data");
    var mods = Array.from(new Set(all.map(function (q) { return q.module; })));
    var chosen = store.get("course.mixed.modules", mods);
    Kit.chips(mixed, mods, chosen, true, function (sel) { chosen = sel; store.set("course.mixed.modules", sel); });
    var area = Kit.el("div");
    var start = Kit.el("button", { class: "btn", type: "button", text: Kit.t.start });
    start.addEventListener("click", function () {
      var pool = Kit.shuffle(all.filter(function (q) { return chosen.indexOf(q.module) >= 0; })).slice(0, 10);
      if (!pool.length) { area.textContent = Kit.t.pick; return; }
      Kit.quiz(area, pool.map(function (q) { return toItem(q, true); }), { reshuffle: true });
      start.parentNode.hidden = true;
    });
    mixed.appendChild(Kit.el("div", { class: "row" }, [start]));
    mixed.appendChild(area);
  }

  // Flashcards (schedule shared across languages: same card ids)
  var cardsEl = document.querySelector(".cards");
  if (cardsEl) {
    Kit.flashcards(cardsEl, data("card-data").map(function (c) { return { id: c.id, tag: c.module, front: c.front, back: c.back }; }),
      { key: "course.cards", filterKey: "course.cards.modules" });
  }
})();
