// Study pages for the combined site, on the shared kit (kit.js): module quiz, mixed review,
// flashcards and the glossary filter. Menu, progress, copy buttons and the rest live in kit.js.
// Everything is stored in this browser only (localStorage keys "courses.*", unchanged from before).
(function () {
  "use strict";
  var Kit = window.Kit; if (!Kit) return;
  var ES = document.documentElement.lang === "es";
  function json(id) { var s = document.getElementById(id); return s ? JSON.parse(s.textContent) : []; }
  function uniq(a) { return a.filter(function (x, i) { return a.indexOf(x) === i; }); }
  var store = {
    get: function (k, d) { try { var v = localStorage.getItem(k); return v ? JSON.parse(v) : d; } catch (e) { return d; } },
    set: function (k, v) { try { localStorage.setItem(k, JSON.stringify(v)); } catch (e) {} }
  };
  // "c2:M4" → "C2 · M4"
  function label(k) { var p = k.split(":"); return p[0].toUpperCase() + " · " + p[1]; }
  function toItem(q, tag) {
    var mc = Array.isArray(q.options);
    return { question: q.question, options: mc ? q.options : null, answer: q.answer, explanation: q.explanation || "", tag: tag ? label(q.course + ":" + q.module) : null };
  }

  // Module quiz
  var quiz = document.querySelector(".quiz");
  if (quiz) {
    var c = quiz.dataset.course, m = quiz.dataset.module;
    Kit.quiz(quiz, json("quiz-data").map(function (q) { return toItem(q, false); }),
      { reshuffle: false, onFinish: function (r, n) { Kit.progress.quiz(c + ":" + m, r, n); } });
  }

  // Mixed (interleaved) review: pick modules, then 10 random questions.
  var mixed = document.querySelector(".mixed");
  if (mixed) {
    var all = json("quiz-data");
    var keys = uniq(all.map(function (q) { return q.course + ":" + q.module; }));
    var chosen = store.get("courses.mixed", keys).filter(function (k) { return keys.indexOf(k) >= 0; });
    if (!chosen.length) chosen = keys;
    var wrap = Kit.chips(mixed, keys.map(function (k) { return [k, label(k)]; }), chosen, true, function (sel) { chosen = sel; store.set("courses.mixed", sel); });
    var setAll = function (on) {
      wrap.querySelectorAll(".chip").forEach(function (b) { b.setAttribute("aria-pressed", String(on)); });
      chosen = on ? keys.slice() : []; store.set("courses.mixed", chosen);
    };
    var area = Kit.el("div");
    var start = Kit.el("button", { class: "btn", type: "button", text: Kit.t.start });
    var row = Kit.el("div", { class: "row" }, [
      start,
      Kit.el("button", { class: "btn btn--ghost", type: "button", text: ES ? "Todos" : "All", onclick: function () { setAll(true); } }),
      Kit.el("button", { class: "btn btn--ghost", type: "button", text: ES ? "Ninguno" : "None", onclick: function () { setAll(false); } })
    ]);
    start.addEventListener("click", function () {
      var pool = Kit.shuffle(all.filter(function (q) { return chosen.indexOf(q.course + ":" + q.module) >= 0; })).slice(0, 10);
      if (!pool.length) { area.textContent = Kit.t.pick; return; }
      row.hidden = true; wrap.hidden = true;
      Kit.quiz(area, pool.map(function (q) { return toItem(q, true); }), { reshuffle: true });
    });
    mixed.appendChild(row);
    mixed.appendChild(area);
  }

  // Flashcards (Leitner): same storage as before, so existing schedules carry over.
  var cardsEl = document.querySelector(".cards");
  if (cardsEl) {
    Kit.flashcards(cardsEl, json("card-data").map(function (x) { return { id: x.id, tag: x.course + ":" + x.module, front: x.front, back: x.back }; }),
      { key: "courses.cards", filterKey: "courses.cards.sel", label: label });
  }

  // Glossary filter
  var fbox = document.querySelector(".filter-box");
  if (fbox) {
    var terms = [].slice.call(document.querySelectorAll(".gterm"));
    var empty = Kit.el("p", { class: "empty", text: ES ? "Ningún término coincide." : "No term matches." });
    empty.hidden = true;
    fbox.parentNode.insertBefore(empty, fbox.nextSibling);
    fbox.addEventListener("input", function () {
      var q = fbox.value.trim().toLowerCase(), shown = 0;
      terms.forEach(function (d) { var hit = !q || d.textContent.toLowerCase().indexOf(q) >= 0; d.hidden = !hit; if (hit) shown++; });
      empty.hidden = shown > 0;
    });
  }
})();
