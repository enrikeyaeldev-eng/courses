// Behaviour for the reading site: menu, quizzes, spaced flashcards, mixed review,
// glossary filter and progress. Everything is stored in this browser only (localStorage).
// Nothing is sent anywhere. No cookies, no analytics, no network calls.
(function () {
  "use strict";

  var T = {
    en: {
      show: "Show answer", knew: "I knew it", didnt: "I didn't", correct: "Correct.", wrong: "Not quite — correct answer: ",
      again: "Again", good: "Good", easy: "Easy", due: "due today",
      none: "Nothing due. Come back tomorrow — the spacing is what makes it stick.",
      score: "Score", restart: "New round", reveal: "Flip", start: "Start", all: "All", none2: "None",
      mark: "Mark module as done", done: "✓ Module done (tap to undo)",
      progress: "Your progress", list: "All modules", of: "modules done", cont: "Continue where you left off:",
      startAt: "Start at the beginning", quiz: "latest quiz",
      exp: "Copy progress code", imp: "Paste progress code",
      copied: "Copied. Paste it on your other device with “Paste progress code”.",
      ask: "Paste your progress code:", bad: "That code isn’t valid.", ok: "Progress restored.",
      note: "Saved only in this browser. Clearing site data erases it, so copy the code now and then as a backup.",
      noMatch: "No terms match."
    },
    es: {
      show: "Ver respuesta", knew: "Me la sabía", didnt: "No me la sabía", correct: "Correcto.", wrong: "No exactamente. Respuesta correcta: ",
      again: "Otra vez", good: "Bien", easy: "Fácil", due: "para hoy",
      none: "No hay tarjetas pendientes. Vuelve mañana: el espaciado es lo que hace que se te quede.",
      score: "Puntaje", restart: "Nueva ronda", reveal: "Voltear", start: "Empezar", all: "Todos", none2: "Ninguno",
      mark: "Marcar módulo como terminado", done: "✓ Módulo terminado (toca para deshacer)",
      progress: "Tu progreso", list: "Todos los módulos", of: "módulos terminados", cont: "Continúa donde te quedaste:",
      startAt: "Empieza por el principio", quiz: "último quiz",
      exp: "Copiar código de progreso", imp: "Pegar código de progreso",
      copied: "Copiado. Pégalo en tu otro dispositivo con “Pegar código de progreso”.",
      ask: "Pega tu código de progreso:", bad: "Ese código no es válido.", ok: "Progreso restaurado.",
      note: "Se guarda solo en este navegador. Si borras los datos del sitio se pierde, así que copia el código de vez en cuando como respaldo.",
      noMatch: "Ningún término coincide."
    }
  };

  var LANG = (document.documentElement.lang === "es") ? "es" : "en";
  var t = T[LANG];

  var store = {
    get: function (k, d) { try { var v = localStorage.getItem(k); return v ? JSON.parse(v) : d; } catch (e) { return d; } },
    set: function (k, v) { try { localStorage.setItem(k, JSON.stringify(v)); } catch (e) {} }
  };
  function el(tag, attrs, kids) {
    var e = document.createElement(tag);
    for (var k in attrs || {}) {
      if (k === "text") e.textContent = attrs[k];
      else if (k === "html") e.innerHTML = attrs[k];
      else if (k === "class") e.className = attrs[k];
      else e.setAttribute(k, attrs[k]);
    }
    (kids || []).forEach(function (c) { if (c) e.appendChild(c); });
    return e;
  }
  function json(id) { var s = document.getElementById(id); try { return s ? JSON.parse(s.textContent) : []; } catch (e) { return []; } }
  function shuffle(a) { a = a.slice(); for (var i = a.length - 1; i > 0; i--) { var j = Math.floor(Math.random() * (i + 1)); var x = a[i]; a[i] = a[j]; a[j] = x; } return a; }
  function uniq(a) { return a.filter(function (v, i) { return a.indexOf(v) === i; }); }

  // ------------------------------------------------------------- menu & language
  var menu = document.querySelector(".menu");
  if (menu) menu.addEventListener("click", function () {
    var open = document.body.classList.toggle("nav-open");
    menu.setAttribute("aria-expanded", String(open));
  });
  document.addEventListener("keydown", function (e) {
    if (e.key === "Escape" && document.body.classList.contains("nav-open")) {
      document.body.classList.remove("nav-open");
      if (menu) menu.setAttribute("aria-expanded", "false");
    }
  });
  var langLink = document.querySelector(".lang");
  if (langLink) langLink.addEventListener("click", function () {
    try { localStorage.setItem("courses.lang", langLink.dataset.lang); } catch (e) {}
  });

  // ------------------------------------------------------------- one question
  function renderQuestion(q, n, onDone) {
    var head = el("h3", { text: n + ". " + q.question });
    if (q.course && q.module) head.appendChild(el("span", { class: "qtag", text: "  " + q.course.toUpperCase() + " " + q.module }));
    var box = el("section", { class: "q" }, [head]);
    if (q.options && q.options.length) {
      var fb = el("p", { class: "feedback", "aria-live": "polite" });
      var opts = el("div", { class: "opts" });
      // Show the options in a fresh random order each time: in the source data the right answer is
      // almost always the second option, so a fixed order teaches "pick B" instead of the idea.
      var order = shuffle(q.options.map(function (_, i) { return i; }));
      var right = order.indexOf(q.answer);
      order.forEach(function (src, i) {
        var o = q.options[src];
        var b = el("button", { class: "opt", type: "button", text: String.fromCharCode(65 + i) + ") " + o });
        b.addEventListener("click", function () {
          if (box.dataset.done) return;
          box.dataset.done = "1";
          var ok = src === q.answer;
          b.classList.add(ok ? "right" : "wrong");
          if (opts.children[right]) opts.children[right].classList.add("right");
          fb.className = "feedback " + (ok ? "ok" : "bad");
          fb.textContent = (ok ? t.correct : t.wrong + String.fromCharCode(65 + right) + ") " + q.options[q.answer]) +
            (q.explanation ? " — " + q.explanation : "");
          if (onDone) onDone(ok);
        });
        opts.appendChild(b);
      });
      box.appendChild(opts);
      box.appendChild(fb);
    } else {
      var ans = el("p", { class: "feedback", text: q.answer || "" });
      ans.hidden = true;
      var row = el("div", { class: "row" });
      var show = el("button", { class: "btn secondary", type: "button", text: t.show });
      show.addEventListener("click", function () {
        ans.hidden = false;
        show.remove();
        var yes = el("button", { class: "btn", type: "button", text: t.knew });
        var no = el("button", { class: "btn secondary", type: "button", text: t.didnt });
        function fin(ok) { if (box.dataset.done) return; box.dataset.done = "1"; yes.disabled = no.disabled = true; if (onDone) onDone(ok); }
        yes.addEventListener("click", function () { fin(true); });
        no.addEventListener("click", function () { fin(false); });
        row.appendChild(yes); row.appendChild(no);
      });
      row.appendChild(show);
      box.appendChild(ans);
      box.appendChild(row);
    }
    return box;
  }

  // ------------------------------------------------------------- module quiz
  var quiz = document.querySelector(".quiz");
  if (quiz) {
    var items = json("quiz-data"), right = 0, answered = 0;
    var score = el("p", { class: "muted", "aria-live": "polite" });
    items.forEach(function (q, i) {
      quiz.appendChild(renderQuestion(q, i + 1, function (ok) {
        answered++; if (ok) right++;
        score.textContent = t.score + ": " + right + "/" + answered + " (" + items.length + ")";
        if (window.coursesProgress) window.coursesProgress.quiz(quiz.dataset.course, quiz.dataset.module, right, items.length);
      }));
    });
    quiz.appendChild(score);
  }

  // ------------------------------------------------------------- mixed review
  var mixed = document.querySelector(".mixed");
  if (mixed) {
    var all = json("quiz-data");
    var keys = uniq(all.map(function (q) { return q.course + ":" + q.module; }));
    var chosen = store.get("courses.mixed", keys);
    if (!chosen.length) chosen = keys;
    var filters = el("div", { class: "filters" });
    uniq(all.map(function (q) { return q.course; })).forEach(function (cid) {
      filters.appendChild(el("span", { class: "grp", text: cid.toUpperCase() }));
      keys.filter(function (k) { return k.indexOf(cid + ":") === 0; }).forEach(function (k) {
        var cb = el("input", { type: "checkbox", value: k });
        cb.checked = chosen.indexOf(k) >= 0;
        filters.appendChild(el("label", {}, [cb, document.createTextNode(k.split(":")[1])]));
      });
    });
    var toggles = el("div", { class: "row" }, [
      el("button", { class: "btn secondary", type: "button", text: t.all }),
      el("button", { class: "btn secondary", type: "button", text: t.none2 })
    ]);
    toggles.children[0].addEventListener("click", function () { setAll(true); });
    toggles.children[1].addEventListener("click", function () { setAll(false); });
    function setAll(v) { filters.querySelectorAll("input").forEach(function (c) { c.checked = v; }); }

    var area = el("div");
    var start = el("button", { class: "btn", type: "button", text: t.start });
    start.addEventListener("click", function () {
      var sel = [].slice.call(filters.querySelectorAll("input:checked")).map(function (c) { return c.value; });
      store.set("courses.mixed", sel);
      area.innerHTML = "";
      var pool = shuffle(all.filter(function (q) { return sel.indexOf(q.course + ":" + q.module) >= 0; })).slice(0, 10);
      var r = 0, n = 0;
      var s = el("p", { class: "muted", "aria-live": "polite" });
      pool.forEach(function (q, i) {
        area.appendChild(renderQuestion(q, i + 1, function (ok) { n++; if (ok) r++; s.textContent = t.score + ": " + r + "/" + n; }));
      });
      if (!pool.length) area.appendChild(el("p", { class: "banner", text: t.noMatch }));
      area.appendChild(s);
      start.textContent = t.restart;
      area.scrollIntoView({ behavior: "smooth", block: "start" });
    });
    mixed.appendChild(filters);
    mixed.appendChild(toggles);
    mixed.appendChild(el("div", { class: "row" }, [start]));
    mixed.appendChild(area);
  }

  // ------------------------------------------------------------- flashcards (Leitner)
  var cardsEl = document.querySelector(".cards");
  if (cardsEl) {
    var cards = json("card-data");
    var INTERVALS = [0, 1, 3, 7, 16, 35];
    var state = store.get("courses.cards", {});
    var day = Math.floor(Date.now() / 86400000);
    var ckeys = uniq(cards.map(function (c) { return c.course + ":" + c.module; }));
    var picked = store.get("courses.cards.sel", ckeys);
    if (!picked.length) picked = ckeys;
    var f = el("div", { class: "filters" });
    uniq(cards.map(function (c) { return c.course; })).forEach(function (cid) {
      f.appendChild(el("span", { class: "grp", text: cid.toUpperCase() }));
      ckeys.filter(function (k) { return k.indexOf(cid + ":") === 0; }).forEach(function (k) {
        var cb = el("input", { type: "checkbox", value: k });
        cb.checked = picked.indexOf(k) >= 0;
        cb.addEventListener("change", function () {
          picked = [].slice.call(f.querySelectorAll("input:checked")).map(function (c) { return c.value; });
          store.set("courses.cards.sel", picked);
          queue = build(); show();
        });
        f.appendChild(el("label", {}, [cb, document.createTextNode(k.split(":")[1])]));
      });
    });
    cardsEl.appendChild(f);
    var info = el("p", { class: "muted", "aria-live": "polite" });
    var stage = el("div");
    cardsEl.appendChild(info);
    cardsEl.appendChild(stage);

    function isDue(c) { var s = state[c.id]; return !s || s.due <= day; }
    function build() { return shuffle(cards.filter(function (c) { return picked.indexOf(c.course + ":" + c.module) >= 0 && isDue(c); })); }
    var queue = build();
    function show() {
      stage.innerHTML = "";
      info.textContent = queue.length + " " + t.due;
      if (!queue.length) { stage.appendChild(el("p", { class: "banner", text: t.none })); return; }
      var c = queue[0];
      var back = el("div", { class: "back", text: c.back });
      back.hidden = true;
      var card = el("div", { class: "card" }, [
        el("div", { class: "muted", text: c.course.toUpperCase() + " " + c.module }),
        el("div", { text: c.front }),
        back
      ]);
      var row = el("div", { class: "row" });
      var flip = el("button", { class: "btn", type: "button", text: t.reveal });
      flip.addEventListener("click", function () {
        back.hidden = false;
        flip.remove();
        [[t.again, 0], [t.good, 1], [t.easy, 2]].forEach(function (g) {
          var b = el("button", { class: g[1] ? "btn" : "btn secondary", type: "button", text: g[0] });
          b.addEventListener("click", function () { grade(c, g[1]); });
          row.appendChild(b);
        });
      });
      row.appendChild(flip);
      stage.appendChild(card);
      stage.appendChild(row);
    }
    function grade(c, g) {
      var s = state[c.id] || { box: 0, due: day };
      if (g === 0) { s.box = 0; queue.push(queue.shift()); }
      else { s.box = Math.min(INTERVALS.length - 1, s.box + g); s.due = day + INTERVALS[s.box]; queue.shift(); }
      state[c.id] = s;
      store.set("courses.cards", state);
      show();
    }
    show();
  }

  // ------------------------------------------------------------- glossary filter
  var fbox = document.querySelector(".filter-box");
  if (fbox) {
    var terms = [].slice.call(document.querySelectorAll(".gterm"));
    var empty = el("p", { class: "banner", text: t.noMatch });
    empty.hidden = true;
    fbox.parentNode.insertBefore(empty, fbox.nextSibling);
    fbox.addEventListener("input", function () {
      var q = fbox.value.trim().toLowerCase();
      var shown = 0;
      terms.forEach(function (d) {
        var hit = !q || d.textContent.toLowerCase().indexOf(q) >= 0;
        d.hidden = !hit;
        if (hit) shown++;
      });
      empty.hidden = shown > 0;
    });
  }

  // ------------------------------------------------------------- progress
  (function () {
    var KEY = "courses.progress";
    function load() {
      var v = store.get(KEY, null);
      return v && typeof v === "object"
        ? { done: v.done || {}, quiz: v.quiz || {}, last: v.last || null }
        : { done: {}, quiz: {}, last: null };
    }
    function save(v) { store.set(KEY, v); }
    // /en/c1/m05-mcp/  →  { lang:"en", rest:"c1/m05-mcp" }
    function parse(href) {
      var m = /\/(en|es)\/(.*?)\/?(?:index\.html)?$/.exec(new URL(href, location.href).pathname);
      return m ? { lang: m[1], rest: m[2] } : null;
    }
    var here = parse(location.href);
    if (!here) return;
    var state = load();
    var courseId = document.body.dataset.course || null;
    var mod = /^(c\d)\/((?:m|e)[^/]+)(\/quiz)?$/.exec(here.rest);
    var h1 = document.querySelector("main h1");

    if (here.rest) {
      state.last = { rest: here.rest, title: h1 ? h1.textContent.trim() : here.rest, at: Date.now() };
      save(state);
    }
    window.coursesProgress = {
      quiz: function (c, m2, right, total) {
        if (!c || !m2) return;
        var s = load();
        s.quiz[c + ":" + m2] = right + "/" + total;
        save(s);
      }
    };

    function key(c, slug) { return c + "/" + slug; }
    function markSidebar() {
      document.querySelectorAll("#side a").forEach(function (a) {
        var p = parse(a.href);
        var m2 = p && /^(c\d)\/((?:m|e)[^/]+)$/.exec(p.rest);
        if (m2) a.classList.toggle("is-done", !!state.done[p.rest]);
      });
    }
    markSidebar();

    // "mark as done" on a module page (not on its quiz)
    if (mod && !mod[3]) {
      var id = here.rest;
      var btn = el("button", { class: "btn done-toggle", type: "button" });
      function paint() {
        var d = !!state.done[id];
        btn.textContent = d ? t.done : t.mark;
        btn.classList.toggle("secondary", d);
        btn.setAttribute("aria-pressed", String(d));
      }
      btn.addEventListener("click", function () {
        state = load();
        if (state.done[id]) delete state.done[id]; else state.done[id] = new Date().toISOString().slice(0, 10);
        save(state); paint(); markSidebar();
      });
      paint();
      document.querySelector("main").appendChild(el("div", { class: "progress-row" }, [btn]));
    }

    // per-course progress line on the series home cards, plus one bar for the whole series
    var seriesDone = 0, seriesTotal = 0;
    document.querySelectorAll(".course-prog").forEach(function (span) {
      var cid = span.dataset.course, total = Number(span.dataset.modules || 0);
      var n = Object.keys(state.done).filter(function (k) { return k.indexOf(cid + "/") === 0; }).length;
      n = Math.min(n, total);
      span.textContent = n + " / " + total + " " + t.of;
      seriesDone += n; seriesTotal += total;
    });
    var slotTop = document.querySelector(".home-progress");
    if (slotTop && seriesTotal) {
      var sCard = el("section", { class: "progress-card", "aria-label": t.progress }, [el("h2", { text: t.progress })]);
      sCard.appendChild(el("p", { text: seriesDone + " / " + seriesTotal + " " + t.of }));
      var sBar = el("div", { class: "bar", role: "progressbar", "aria-label": t.progress, "aria-valuemin": "0", "aria-valuemax": String(seriesTotal), "aria-valuenow": String(seriesDone) }, [el("span")]);
      sBar.firstChild.style.width = Math.round(100 * seriesDone / seriesTotal) + "%";
      sCard.appendChild(sBar);
      var prevTop = state.last;
      if (prevTop && prevTop.rest) {
        sCard.appendChild(el("p", {}, [
          document.createTextNode(t.cont + " "),
          el("a", { href: prevTop.rest + "/", text: prevTop.title || prevTop.rest })
        ]));
      }
      var msgT = el("p", { class: "muted", "aria-live": "polite" });
      var exT = el("button", { class: "btn secondary", type: "button", text: t.exp });
      exT.addEventListener("click", function () {
        var c3 = btoa(unescape(encodeURIComponent(JSON.stringify(load()))));
        if (navigator.clipboard) navigator.clipboard.writeText(c3).then(function () { msgT.textContent = t.copied; }, function () { window.prompt(t.exp, c3); });
        else window.prompt(t.exp, c3);
      });
      var imT = el("button", { class: "btn secondary", type: "button", text: t.imp });
      imT.addEventListener("click", function () {
        var c3 = window.prompt(t.ask);
        if (!c3) return;
        try {
          var v = JSON.parse(decodeURIComponent(escape(atob(c3.trim()))));
          if (!v || typeof v.done !== "object") throw 0;
          save(v); msgT.textContent = t.ok;
          setTimeout(function () { location.reload(); }, 600);
        } catch (e) { msgT.textContent = t.bad; }
      });
      sCard.appendChild(el("div", { class: "row" }, [exT, imT]));
      sCard.appendChild(msgT);
      sCard.appendChild(el("p", { class: "muted small", text: t.note }));
      slotTop.appendChild(sCard);
    }

    // progress card: on the series home and on each course home
    var isCourseHome = /^c\d$/.test(here.rest);
    if (isCourseHome) {
      var links = [].slice.call(document.querySelectorAll("#side a"))
        .map(function (a) { var p = parse(a.href); var m2 = p && /^(c\d)\/(m[^/]+)$/.exec(p.rest); return m2 ? { rest: p.rest, course: m2[1], a: a } : null; })
        .filter(Boolean);
      links = links.filter(function (x) { return x.course === here.rest; });
      if (links.length) {
        var nDone = links.filter(function (x) { return state.done[x.rest]; }).length;
        var card = el("section", { class: "progress-card", "aria-label": t.progress }, [el("h2", { text: t.progress })]);
        card.appendChild(el("p", { text: nDone + " / " + links.length + " " + t.of }));
        var bar = el("div", { class: "bar", role: "progressbar", "aria-label": t.progress, "aria-valuemin": "0", "aria-valuemax": String(links.length), "aria-valuenow": String(nDone) }, [el("span")]);
        bar.firstChild.style.width = (links.length ? Math.round(100 * nDone / links.length) : 0) + "%";
        card.appendChild(bar);

        var prev = state.last;
        if (prev && prev.rest && prev.rest !== here.rest) {
          var up = "../".repeat(here.rest ? here.rest.split("/").length : 0);
          card.appendChild(el("p", {}, [
            document.createTextNode(t.cont + " "),
            el("a", { href: up + prev.rest + "/", text: prev.title || prev.rest })
          ]));
        } else if (links[0]) {
          card.appendChild(el("p", {}, [el("a", { href: links[0].a.getAttribute("href"), text: t.startAt + " →" })]));
        }

        var ul = el("ul", { class: "progress-list" });
        links.forEach(function (x) {
          var m2 = /^c\d\/m(.+)$/.exec(x.rest);
          var q = m2 ? state.quiz[x.course + ":" + (m2[1].split("-")[0].toUpperCase())] : null;
          ul.appendChild(el("li", { class: state.done[x.rest] ? "is-done" : "" }, [
            el("a", { href: x.a.getAttribute("href"), text: x.a.textContent.trim() }),
            q ? el("span", { class: "muted", text: " · " + t.quiz + " " + q }) : null
          ]));
        });
        card.appendChild(el("details", {}, [el("summary", { text: t.list }), ul]));

        var msg = el("p", { class: "muted", "aria-live": "polite" });
        var ex = el("button", { class: "btn secondary", type: "button", text: t.exp });
        ex.addEventListener("click", function () {
          var c2 = btoa(unescape(encodeURIComponent(JSON.stringify(load()))));
          var okCopy = function () { msg.textContent = t.copied; };
          if (navigator.clipboard) navigator.clipboard.writeText(c2).then(okCopy, function () { window.prompt(t.exp, c2); });
          else window.prompt(t.exp, c2);
        });
        var im = el("button", { class: "btn secondary", type: "button", text: t.imp });
        im.addEventListener("click", function () {
          var c2 = window.prompt(t.ask);
          if (!c2) return;
          try {
            var v = JSON.parse(decodeURIComponent(escape(atob(c2.trim()))));
            if (!v || typeof v.done !== "object") throw 0;
            save(v); msg.textContent = t.ok;
            setTimeout(function () { location.reload(); }, 600);
          } catch (e) { msg.textContent = t.bad; }
        });
        card.appendChild(el("div", { class: "row" }, [ex, im]));
        card.appendChild(msg);
        card.appendChild(el("p", { class: "muted small", text: t.note }));

        var slot = document.querySelector(".home-progress");
        if (slot) slot.appendChild(card);
        else {
          var main = document.querySelector("main"), first = main.querySelector("h1");
          main.insertBefore(card, first ? first.nextSibling : main.firstChild);
        }
      }
    }
  })();
})();
