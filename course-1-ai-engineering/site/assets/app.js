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
      quiz.appendChild(renderQuestion(q, i + 1, tq, function (ok) { answered++; if (ok) right++; score.textContent = tq.score + ": " + right + "/" + answered + " (" + items.length + ")";
        if (window.courseProgress) window.courseProgress.quiz(right, answered, items.length); }));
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

  // Progress: which modules are done, last page visited, latest quiz score. Stored only in this browser.
  (function () {
    var P = {
      en: { mark: "Mark module as done", done: "✓ Module done (click to undo)", title: "Your progress", list: "All modules", of: "modules done", cont: "Continue where you left off:",
        start: "Start with Module 00", quiz: "latest quiz", exp: "Copy progress code", imp: "Paste progress code", copied: "Copied. Paste it on your other device with \"Paste progress code\".",
        ask: "Paste your progress code:", bad: "That code isn't valid.", ok: "Progress restored.", note: "Saved only in this browser. Clearing site data erases it, so copy the code now and then as a backup." },
      es: { mark: "Marcar módulo como terminado", done: "✓ Módulo terminado (clic para deshacer)", title: "Tu progreso", list: "Todos los módulos", of: "módulos terminados", cont: "Continúa donde te quedaste:",
        start: "Empieza con el Módulo 00", quiz: "último quiz", exp: "Copiar código de progreso", imp: "Pegar código de progreso", copied: "Copiado. Pégalo en tu otro dispositivo con \"Pegar código de progreso\".",
        ask: "Pega tu código de progreso:", bad: "Ese código no es válido.", ok: "Progreso restaurado.", note: "Se guarda solo en este navegador. Si borras los datos del sitio se pierde, así que copia el código de vez en cuando como respaldo." }
    };
    var KEY = "course1.progress";
    function load() { var v = store.get(KEY, null); return v && typeof v === "object" ? { done: v.done || {}, quiz: v.quiz || {}, last: v.last || null } : { done: {}, quiz: {}, last: null }; }
    function save(v) { store.set(KEY, v); }
    function parse(href) { var m = /\/(en|es)\/(.*?)\/?(?:index\.html)?$/.exec(new URL(href, location.href).pathname); return m ? { lang: m[1], rest: m[2] } : null; }
    var here = parse(location.href); if (!here) return;
    var lang = here.lang, t = P[lang] || P.en, state = load();
    var mod = /^modules\/([^/]+)(\/quiz)?$/.exec(here.rest);
    var h1 = document.querySelector("main h1");
    if (here.rest) { state.last = { rest: here.rest, title: { en: null, es: null }, at: Date.now() }; state.last.title[lang] = h1 ? h1.textContent : here.rest; save(state); }
    window.courseProgress = { quiz: function (r, a, n) { if (!mod) return; var s = load(); s.quiz[mod[1]] = r + "/" + n; save(s); } };

    function markSidebar() {
      document.querySelectorAll("#side a").forEach(function (a) {
        var p = parse(a.href), m = p && /^modules\/([^/]+)$/.exec(p.rest);
        if (m) a.classList.toggle("is-done", !!state.done[m[1]]);
      });
    }
    markSidebar();

    if (mod && !mod[2]) {
      var id = mod[1];
      var btn = el("button", { class: "btn done-toggle", type: "button" });
      var paint = function () { var d = !!state.done[id]; btn.textContent = d ? t.done : t.mark; btn.classList.toggle("secondary", d); btn.setAttribute("aria-pressed", String(d)); };
      btn.addEventListener("click", function () { state = load(); if (state.done[id]) delete state.done[id]; else state.done[id] = new Date().toISOString().slice(0, 10); save(state); paint(); markSidebar(); });
      paint();
      document.querySelector("main").appendChild(el("div", { class: "progress-row" }, [btn]));
    }

    if (here.rest === "") {
      var links = [].slice.call(document.querySelectorAll("#side a")).map(function (a) { var p = parse(a.href), m = p && /^modules\/([^/]+)$/.exec(p.rest); return m ? { id: m[1], a: a } : null; }).filter(Boolean);
      var core = links.filter(function (x) { return /^\d/.test(x.id); });
      var nDone = core.filter(function (x) { return state.done[x.id]; }).length;
      var card = el("section", { class: "progress-card", "aria-label": t.title }, [el("h2", { text: t.title })]);
      var bar = el("div", { class: "bar", role: "progressbar", "aria-valuemin": "0", "aria-valuemax": String(core.length), "aria-valuenow": String(nDone) }, [el("span")]);
      bar.firstChild.style.width = (core.length ? Math.round(100 * nDone / core.length) : 0) + "%";
      card.appendChild(el("p", { text: nDone + " / " + core.length + " " + t.of })); card.appendChild(bar);
      var prev = load().last;
      // the home visit itself does not overwrite "last" (rest is empty), so this is the previous page
      if (prev && prev.rest) {
        var navMatch = [].slice.call(document.querySelectorAll("#side a")).filter(function (a) { var p = parse(a.href); return p && p.rest === prev.rest.replace(/\/quiz$/, ""); })[0];
        var title = prev.title && prev.title[lang] || (navMatch ? navMatch.textContent + (/\/quiz$/.test(prev.rest) ? " — " + (lang === "es" ? "Práctica de recuperación" : "Retrieval quiz") : "") : null) || prev.title && (prev.title.en || prev.title.es) || prev.rest;
        card.appendChild(el("p", {}, [document.createTextNode(t.cont + " "), el("a", { href: "./" + prev.rest + "/", text: title })]));
      } else if (core[0]) {
        card.appendChild(el("p", {}, [el("a", { href: core[0].a.getAttribute("href"), text: t.start + " →" })]));
      }
      var ul = el("ul", { class: "progress-list" });
      links.forEach(function (x) {
        var q = state.quiz[x.id];
        ul.appendChild(el("li", { class: state.done[x.id] ? "is-done" : "" }, [el("a", { href: x.a.getAttribute("href"), text: x.a.textContent }), q ? el("span", { class: "muted", text: " · " + t.quiz + " " + q }) : null]));
      });
      var det = el("details", {}, [el("summary", { text: t.list }), ul]);
      card.appendChild(det);
      var msg = el("p", { class: "muted", "aria-live": "polite" });
      var ex = el("button", { class: "btn secondary", type: "button", text: t.exp });
      ex.addEventListener("click", function () {
        var code = btoa(unescape(encodeURIComponent(JSON.stringify(load()))));
        var okCopy = function () { msg.textContent = t.copied; };
        if (navigator.clipboard) navigator.clipboard.writeText(code).then(okCopy, function () { window.prompt(t.exp, code); });
        else window.prompt(t.exp, code);
      });
      var im = el("button", { class: "btn secondary", type: "button", text: t.imp });
      im.addEventListener("click", function () {
        var code = window.prompt(t.ask); if (!code) return;
        try { var v = JSON.parse(decodeURIComponent(escape(atob(code.trim())))); if (!v || typeof v.done !== "object") throw 0; save(v); msg.textContent = t.ok; setTimeout(function () { location.reload(); }, 600); }
        catch (e) { msg.textContent = t.bad; }
      });
      card.appendChild(el("div", { class: "row" }, [ex, im])); card.appendChild(msg);
      card.appendChild(el("p", { class: "muted small", text: t.note }));
      var main = document.querySelector("main"), first = main.querySelector("h1");
      main.insertBefore(card, first ? first.nextSibling : main.firstChild);
    }
  })();
})();
