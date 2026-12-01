// Course site behaviour: menu, language preference, quizzes, flashcards (spaced review), mixed review.
// Progress is stored only in this browser (localStorage). Nothing is sent anywhere.
(function () {
  "use strict";
  var T = {
    en: { show: "Show answer", knew: "I knew it", didnt: "I didn't", correct: "Correct.", wrong: "Not quite — correct answer: ", next: "Next", again: "Again", good: "Good", easy: "Easy",
      due: "due today", none: "Nothing due. Come back tomorrow — spacing is what makes it stick.", score: "Score", restart: "New round", all: "All", modules: "Modules",
      reveal: "Flip", cardsInfo: "Cards you mark Good come back after 1, 3, 7, 16, 35 days. Again = later this session.", start: "Start", mixedInfo: "10 random questions from the modules you tick. Mixing topics trains you to choose the right technique." },
    es: { show: "Ver respuesta", knew: "Me la sabía", didnt: "No me la sabía", correct: "Correcto.", wrong: "No exactamente. Respuesta correcta: ", next: "Siguiente", again: "Otra vez", good: "Bien", easy: "Fácil",
      due: "para hoy", none: "No hay tarjetas pendientes. Vuelve mañana: el espaciado es lo que hace que se te quede.", score: "Puntaje", restart: "Nueva ronda", all: "Todos", modules: "Módulos",
      reveal: "Voltear", cardsInfo: "Las tarjetas marcadas Bien regresan después de 1, 3, 7, 16 y 35 días. Otra vez = más tarde en esta sesión.", start: "Empezar", mixedInfo: "10 preguntas al azar de los módulos que marques. Mezclar temas te entrena a elegir la técnica correcta." }
  };
  var store = {
    get: function (k, d) { try { var v = localStorage.getItem(k); return v ? JSON.parse(v) : d; } catch (e) { return d; } },
    set: function (k, v) { try { localStorage.setItem(k, JSON.stringify(v)); } catch (e) {} }
  };
  function el(tag, attrs, children) {
    var e = document.createElement(tag);
    for (var k in attrs || {}) { if (k === "text") e.textContent = attrs[k]; else if (k === "class") e.className = attrs[k]; else e.setAttribute(k, attrs[k]); }
    (children || []).forEach(function (c) { if (c) e.appendChild(c); });
    return e;
  }
  function data(id) { var s = document.getElementById(id); return s ? JSON.parse(s.textContent) : []; }
  function shuffle(a) { a = a.slice(); for (var i = a.length - 1; i > 0; i--) { var j = Math.floor(Math.random() * (i + 1)); var t = a[i]; a[i] = a[j]; a[j] = t; } return a; }

  // Menu and language toggle
  var menu = document.querySelector(".menu");
  if (menu) menu.addEventListener("click", function () {
    var open = document.body.classList.toggle("nav-open"); menu.setAttribute("aria-expanded", String(open));
  });
  var langLink = document.querySelector(".lang");
  if (langLink) langLink.addEventListener("click", function () { store.set("course.lang.raw", langLink.dataset.lang); try { localStorage.setItem("course.lang", langLink.dataset.lang); } catch (e) {} });

  // One question block (used by quiz and mixed review)
  function renderQuestion(q, n, t, onDone) {
    var box = el("section", { class: "q" }, [el("h3", { text: n + ". " + q.question })]);
    if (q.options) {
      var fb = el("p", { class: "feedback", "aria-live": "polite" });
      var opts = el("div", { class: "opts" });
      q.options.forEach(function (o, i) {
        var b = el("button", { class: "opt", type: "button", text: String.fromCharCode(65 + i) + ") " + o });
        b.addEventListener("click", function () {
          if (box.dataset.done) return; box.dataset.done = "1";
          var ok = i === q.answer;
          b.classList.add(ok ? "right" : "wrong"); opts.children[q.answer].classList.add("right");
          fb.className = "feedback " + (ok ? "ok" : "bad");
          fb.textContent = (ok ? t.correct : t.wrong + String.fromCharCode(65 + q.answer) + ") " + q.options[q.answer]) + (q.explanation ? " — " + q.explanation : "");
          onDone && onDone(ok);
        });
        opts.appendChild(b);
      });
      box.appendChild(opts); box.appendChild(fb);
    } else {
      var ans = el("p", { class: "feedback", text: q.answer }); ans.hidden = true;
      var row = el("div", { class: "row" });
      var show = el("button", { class: "btn secondary", type: "button", text: t.show });
      show.addEventListener("click", function () {
        ans.hidden = false; show.remove();
        var yes = el("button", { class: "btn", type: "button", text: t.knew });
        var no = el("button", { class: "btn secondary", type: "button", text: t.didnt });
        function done(ok) { if (box.dataset.done) return; box.dataset.done = "1"; yes.disabled = no.disabled = true; onDone && onDone(ok); }
        yes.addEventListener("click", function () { done(true); }); no.addEventListener("click", function () { done(false); });
        row.appendChild(yes); row.appendChild(no);
      });
      row.appendChild(show); box.appendChild(ans); box.appendChild(row);
    }
    return box;
  }

  // Module quiz
  var quiz = document.querySelector(".quiz");
  if (quiz) {
    var tq = T[quiz.dataset.lang] || T.en;
    var items = data("quiz-data"), right = 0, answered = 0;
    var score = el("p", { class: "muted", "aria-live": "polite" });
    items.forEach(function (q, i) {
      quiz.appendChild(renderQuestion(q, i + 1, tq, function (ok) { answered++; if (ok) right++; score.textContent = tq.score + ": " + right + "/" + answered + " (" + items.length + ")"; }));
    });
    quiz.appendChild(score);
  }

  // Mixed (interleaved) review
  var mixed = document.querySelector(".mixed");
  if (mixed) {
    var tm = T[mixed.dataset.lang] || T.en;
    var all = data("quiz-data");
    var mods = Array.from(new Set(all.map(function (q) { return q.module; })));
    var chosen = store.get("course.mixed.modules", mods);
    mixed.appendChild(el("p", { class: "muted", text: tm.mixedInfo }));
    var filters = el("div", { class: "filters" });
    mods.forEach(function (m) {
      var cb = el("input", { type: "checkbox", value: m }); cb.checked = chosen.indexOf(m) >= 0;
      filters.appendChild(el("label", {}, [cb, document.createTextNode(m)]));
    });
    var area = el("div");
    var start = el("button", { class: "btn", type: "button", text: tm.start });
    start.addEventListener("click", function () {
      var sel = Array.from(filters.querySelectorAll("input:checked")).map(function (c) { return c.value; });
      store.set("course.mixed.modules", sel);
      area.innerHTML = "";
      var pool = shuffle(all.filter(function (q) { return sel.indexOf(q.module) >= 0; })).slice(0, 10), right = 0, n = 0;
      var s = el("p", { class: "muted", "aria-live": "polite" });
      pool.forEach(function (q, i) { area.appendChild(renderQuestion(q, i + 1, tm, function (ok) { n++; if (ok) right++; s.textContent = tm.score + ": " + right + "/" + n; })); });
      area.appendChild(s);
      start.textContent = tm.restart;
    });
    mixed.appendChild(filters); mixed.appendChild(el("div", { class: "row" }, [start])); mixed.appendChild(area);
  }

  // Flashcards: Leitner-style spaced review, schedule shared across languages (same card ids).
  var cardsEl = document.querySelector(".cards");
  if (cardsEl) {
    var tc = T[cardsEl.dataset.lang] || T.en;
    var cards = data("card-data");
    var INTERVALS = [0, 1, 3, 7, 16, 35];
    var state = store.get("course.cards", {});
    var day = Math.floor(Date.now() / 86400000);
    var cmods = Array.from(new Set(cards.map(function (c) { return c.module; })));
    var picked = store.get("course.cards.modules", cmods);
    cardsEl.appendChild(el("p", { class: "muted", text: tc.cardsInfo }));
    var f = el("div", { class: "filters" });
    cmods.forEach(function (m) {
      var cb = el("input", { type: "checkbox", value: m }); cb.checked = picked.indexOf(m) >= 0;
      cb.addEventListener("change", function () {
        picked = Array.from(f.querySelectorAll("input:checked")).map(function (c) { return c.value; });
        store.set("course.cards.modules", picked); queue = build(); show();
      });
      f.appendChild(el("label", {}, [cb, document.createTextNode(m)]));
    });
    cardsEl.appendChild(f);
    var info = el("p", { class: "muted", "aria-live": "polite" });
    var stage = el("div");
    cardsEl.appendChild(info); cardsEl.appendChild(stage);
    function due(c) { var s = state[c.id]; return !s || s.due <= day; }
    function build() { return shuffle(cards.filter(function (c) { return picked.indexOf(c.module) >= 0 && due(c); })); }
    var queue = build();
    function show() {
      stage.innerHTML = "";
      info.textContent = queue.length + " " + tc.due;
      if (!queue.length) { stage.appendChild(el("p", { text: tc.none })); return; }
      var c = queue[0];
      var back = el("div", { class: "back", text: c.back }); back.hidden = true;
      var card = el("div", { class: "card" }, [el("div", { class: "muted", text: c.module }), el("div", { text: c.front }), back]);
      var row = el("div", { class: "row" });
      var flip = el("button", { class: "btn", type: "button", text: tc.reveal });
      flip.addEventListener("click", function () {
        back.hidden = false; flip.remove();
        [[tc.again, 0], [tc.good, 1], [tc.easy, 2]].forEach(function (g) {
          var b = el("button", { class: g[1] ? "btn" : "btn secondary", type: "button", text: g[0] });
          b.addEventListener("click", function () { grade(c, g[1]); });
          row.appendChild(b);
        });
      });
      row.appendChild(flip);
      stage.appendChild(card); stage.appendChild(row);
    }
    function grade(c, g) {
      var s = state[c.id] || { box: 0, due: day };
      if (g === 0) { s.box = 0; queue.push(queue.shift()); }
      else { s.box = Math.min(INTERVALS.length - 1, s.box + g); s.due = day + INTERVALS[s.box]; queue.shift(); }
      state[c.id] = s; store.set("course.cards", state); show();
    }
    show();
  }
})();
