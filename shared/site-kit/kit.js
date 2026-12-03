/* Course series client behaviour. Progress lives only in this browser (localStorage); nothing is sent anywhere.
   Source of truth: shared/site-kit/kit.js. Run `node shared/site-kit/sync.mjs` after editing. */
(function () {
  "use strict";
  var doc = document, root = doc.documentElement, LANG = root.lang === "es" ? "es" : "en";
  var T = {
    en: { copy: "Copy", copied: "Copied", desk: "💻 Do this part at a computer. On your phone, read it now and try it when you're at your desk.",
      q: "Question", of: "of", score: "Score", check: "Check", next: "Next question", finish: "See my score", again: "Try again", correct: "Correct", wrong: "Not quite",
      answerIs: "Correct answer:", show: "Show the answer", typeHere: "Type your answer first (optional). Writing it down helps you remember.", model: "Model answer",
      knew: "I got it", didnt: "I didn't", done: "Round complete", great: "Great recall. Come back in a few days to lock it in.", ok: "Review the module, then try again tomorrow.",
      flip: "Tap the card to see the answer", flipK: "Space to flip", again2: "Again", good: "Good", easy: "Easy", soon: "in this session", d1: "1 day", due: "cards due today", left: "left",
      none: "All caught up", noneText: "No cards due. Come back tomorrow: spacing your reviews is what makes them stick.", pick: "Pick at least one module.",
      start: "Start", keys: "Keys: 1–4 to answer · Enter for next",
      markDone: "Mark this module as done", isDone: "Done — tap to undo", progress: "Your progress", modulesDone: "modules done", cont: "Continue:", begin: "Start here:",
      backup: "Use this on another device", exp: "Copy my progress code", imp: "Paste a progress code", copiedCode: "Copied. On your other device, open this page and choose \"Paste a progress code\".",
      ask: "Paste your progress code:", bad: "That code isn't valid.", restored: "Progress restored.", note: "Your progress is saved only in this browser. Clearing site data erases it.", nextUp: "NEXT" },
    es: { copy: "Copiar", copied: "Copiado", desk: "💻 Esta parte se hace en una computadora. En el teléfono, léela ahora y pruébala cuando estés en tu escritorio.",
      q: "Pregunta", of: "de", score: "Puntaje", check: "Comprobar", next: "Siguiente pregunta", finish: "Ver mi puntaje", again: "Intentar de nuevo", correct: "Correcto", wrong: "No exactamente",
      answerIs: "Respuesta correcta:", show: "Ver la respuesta", typeHere: "Escribe tu respuesta primero (opcional). Escribirla te ayuda a recordar.", model: "Respuesta modelo",
      knew: "La sabía", didnt: "No la sabía", done: "Ronda terminada", great: "Muy buen recuerdo. Vuelve en unos días para afianzarlo.", ok: "Repasa el módulo y vuelve a intentarlo mañana.",
      flip: "Toca la tarjeta para ver la respuesta", flipK: "Espacio para voltear", again2: "Otra vez", good: "Bien", easy: "Fácil", soon: "en esta sesión", d1: "1 día", due: "tarjetas para hoy", left: "restantes",
      none: "Todo al día", noneText: "No hay tarjetas pendientes. Vuelve mañana: espaciar los repasos es lo que hace que se queden.", pick: "Elige al menos un módulo.",
      start: "Empezar", keys: "Teclas: 1–4 para responder · Enter para seguir",
      markDone: "Marcar este módulo como terminado", isDone: "Terminado — toca para deshacer", progress: "Tu progreso", modulesDone: "módulos terminados", cont: "Continúa:", begin: "Empieza aquí:",
      backup: "Usarlo en otro dispositivo", exp: "Copiar mi código de progreso", imp: "Pegar un código de progreso", copiedCode: "Copiado. En tu otro dispositivo, abre esta página y elige \"Pegar un código de progreso\".",
      ask: "Pega tu código de progreso:", bad: "Ese código no es válido.", restored: "Progreso restaurado.", note: "Tu progreso se guarda solo en este navegador. Si borras los datos del sitio, se pierde.", nextUp: "SIGUE" }
  }[LANG];

  var store = {
    get: function (k, d) { try { var v = localStorage.getItem(k); return v ? JSON.parse(v) : d; } catch (e) { return d; } },
    set: function (k, v) { try { localStorage.setItem(k, JSON.stringify(v)); } catch (e) {} }
  };
  function el(tag, attrs, kids) {
    var e = doc.createElement(tag);
    for (var k in attrs || {}) {
      var v = attrs[k]; if (v == null || v === false) continue;
      if (k === "text") e.textContent = v; else if (k === "html") e.innerHTML = v; else if (k === "class") e.className = v;
      else if (k.slice(0, 2) === "on") e.addEventListener(k.slice(2), v); else e.setAttribute(k, v === true ? "" : v);
    }
    (kids || []).forEach(function (c) { if (c != null) e.appendChild(typeof c === "string" ? doc.createTextNode(c) : c); });
    return e;
  }
  function shuffle(a) { a = a.slice(); for (var i = a.length - 1; i > 0; i--) { var j = Math.floor(Math.random() * (i + 1)); var t = a[i]; a[i] = a[j]; a[j] = t; } return a; }
  function ring(p, label) { var r = el("div", { class: "ring", style: "--p:" + p }, [el("span", { text: label })]); return r; }
  var CHECK = '<svg class="icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m5 12 5 5 9-10"/></svg>';

  // ---------------------------------------------------------- navigation drawer (phones)
  var btns = doc.querySelectorAll("[aria-controls=sidebar]"), scrim = doc.querySelector(".scrim"), side = doc.getElementById("sidebar");
  function setNav(open) {
    doc.body.classList.toggle("nav-open", open);
    btns.forEach(function (b) { b.setAttribute("aria-expanded", String(open)); });
    if (scrim) scrim.hidden = !open;
    if (open && side) { var cur = side.querySelector("[aria-current]"); (cur || side.querySelector("a")).focus({ preventScroll: true }); if (cur) cur.scrollIntoView({ block: "center" }); }
  }
  btns.forEach(function (b) { b.addEventListener("click", function () { setNav(!doc.body.classList.contains("nav-open")); }); });
  if (scrim) scrim.addEventListener("click", function () { setNav(false); });
  doc.addEventListener("keydown", function (e) { if (e.key === "Escape" && doc.body.classList.contains("nav-open")) setNav(false); });

  // language choice is remembered for the root redirect
  doc.querySelectorAll(".lang-switch a[data-lang]").forEach(function (a) {
    a.addEventListener("click", function () { try { localStorage.setItem("course.lang", a.dataset.lang); localStorage.setItem("lang", a.dataset.lang); } catch (e) {} });
  });

  // ---------------------------------------------------------- code: copy buttons
  doc.querySelectorAll("figure.code").forEach(function (fig) {
    var pre = fig.querySelector("pre"); if (!pre || !navigator.clipboard) return;
    var b = el("button", { class: "copy-btn", type: "button", text: T.copy, "aria-label": T.copy });
    b.addEventListener("click", function () {
      navigator.clipboard.writeText(pre.innerText.replace(/\n$/, "")).then(function () {
        b.textContent = T.copied; b.classList.add("done");
        setTimeout(function () { b.textContent = T.copy; b.classList.remove("done"); }, 1600);
      });
    });
    fig.querySelector("figcaption").appendChild(b);
  });

  // labs need a computer: say so on small screens
  doc.querySelectorAll(".panel--lab").forEach(function (p) { p.setAttribute("data-desk", T.desk); });

  // ---------------------------------------------------------- reading progress + "On this page" highlight
  var main = doc.querySelector(".prose");
  if (main && main.querySelector(".page-head")) {
    var bar = el("div", { class: "read-progress", "aria-hidden": "true" }); doc.body.appendChild(bar);
    var links = [].slice.call(doc.querySelectorAll(".toc a")), heads = links.map(function (a) { return doc.getElementById(a.hash.slice(1)); });
    var ticking = false;
    var onScroll = function () {
      ticking = false;
      var h = doc.documentElement, max = h.scrollHeight - h.clientHeight;
      bar.style.width = (max > 0 ? Math.min(100, 100 * h.scrollTop / max) : 0) + "%";
      var cur = -1; heads.forEach(function (x, i) { if (x && x.getBoundingClientRect().top < 120) cur = i; });
      links.forEach(function (a, i) { a.classList.toggle("active", i === cur); });
    };
    addEventListener("scroll", function () { if (!ticking) { ticking = true; requestAnimationFrame(onScroll); } }, { passive: true });
    onScroll();
  }

  // ---------------------------------------------------------- progress (modules done, where you left off, quiz scores)
  var course = root.dataset.course, KEY = root.dataset.progressKey || (course === "1" ? "course1.progress" : "course" + course + ".progress");
  function load() {
    var v = store.get(KEY, null) || {};
    var last = v.last || null;
    if (last && last.rest != null && !last.href) last = { href: last.rest ? last.rest + "/" : "", title: (last.title && (last.title[LANG] || last.title.en || last.title.es)) || last.rest };
    return { done: v.done || {}, quiz: v.quiz || {}, last: last };
  }
  function save(v) { store.set(KEY, v); }
  // paths are stored relative to the language root, so progress carries over between EN and ES
  var langRoot = (function () { var m = /^(.*\/(?:en|es)\/)/.exec(location.pathname); return m ? m[1] : null; })();
  var bodyMod = doc.body.dataset.module, isHome = doc.body.hasAttribute("data-home");
  if (langRoot && !isHome) {
    var st = load(), h1 = doc.querySelector(".prose h1");
    st.last = { href: location.pathname.slice(langRoot.length), title: h1 ? h1.textContent : doc.title };
    save(st);
  }
  function paintDone() {
    var s = load();
    doc.querySelectorAll("[data-module]").forEach(function (a) { if (a.tagName === "A") a.classList.toggle("is-done", !!s.done[a.dataset.module]); });
  }
  paintDone();
  window.Kit = window.Kit || {};
  window.Kit.progress = { quiz: function (mod, right, total) { if (!mod) return; var s = load(); s.quiz[mod] = right + "/" + total; save(s); } };

  if (bodyMod && doc.body.hasAttribute("data-lesson")) {
    var end = doc.querySelector(".lesson-end");
    if (end) {
      var tog = el("button", { class: "btn btn--ghost done-toggle", type: "button" });
      var paint = function () { var d = !!load().done[bodyMod]; tog.innerHTML = (d ? CHECK : "") + "<span>" + (d ? T.isDone : T.markDone) + "</span>"; tog.setAttribute("aria-pressed", String(d)); };
      tog.addEventListener("click", function () { var s = load(); if (s.done[bodyMod]) delete s.done[bodyMod]; else s.done[bodyMod] = new Date().toISOString().slice(0, 10); save(s); paint(); paintDone(); });
      paint(); var cta = end.querySelector(".cta"); end.insertBefore(tog, cta ? cta.nextSibling : end.firstChild);
    }
  }

  // "n / total" on course cards: <span data-course-progress data-modules="id,id,…">
  doc.querySelectorAll("[data-course-progress]").forEach(function (sp) {
    var ids = (sp.dataset.modules || "").split(",").filter(Boolean), s = load();
    var n = ids.filter(function (id) { return s.done[id]; }).length;
    sp.textContent = n + " / " + ids.length + " " + T.modulesDone;
    var ring2 = sp.closest("[data-ring-host]"); if (ring2) ring2.style.setProperty("--p", ids.length ? Math.round(100 * n / ids.length) : 0);
  });
  var slot = doc.querySelector("[data-progress-home]");
  if (slot) {
    var s = load();
    var cards = [].slice.call(doc.querySelectorAll(".map-card[data-core]"));
    var ids = slot.dataset.modules ? slot.dataset.modules.split(",") : cards.map(function (c) { return c.dataset.module; });
    var nDone = ids.filter(function (id) { return s.done[id]; }).length;
    var pct = ids.length ? Math.round(100 * nDone / ids.length) : 0;
    var nextCard = cards.filter(function (c) { return !s.done[c.dataset.module]; })[0];
    if (nextCard) { nextCard.classList.add("is-next"); nextCard.setAttribute("data-next-label", T.nextUp); }
    var link = s.last && s.last.href ? el("a", { href: s.last.href, text: s.last.title }) : nextCard ? el("a", { href: nextCard.getAttribute("href"), text: nextCard.querySelector(".map-title").textContent }) : null;
    var msg = el("p", { class: "small muted", "aria-live": "polite" });
    var exp = el("button", { class: "btn btn--quiet", type: "button", text: T.exp, onclick: function () {
      var code = btoa(unescape(encodeURIComponent(JSON.stringify(load()))));
      if (navigator.clipboard) navigator.clipboard.writeText(code).then(function () { msg.textContent = T.copiedCode; }, function () { prompt(T.exp, code); });
      else prompt(T.exp, code);
    } });
    var imp = el("button", { class: "btn btn--quiet", type: "button", text: T.imp, onclick: function () {
      var code = prompt(T.ask); if (!code) return;
      try { var v = JSON.parse(decodeURIComponent(escape(atob(code.trim())))); if (!v || typeof v.done !== "object") throw 0; save(v); msg.textContent = T.restored; setTimeout(function () { location.reload(); }, 600); }
      catch (e) { msg.textContent = T.bad; }
    } });
    slot.appendChild(el("div", { class: "hp-top" }, [
      ring(pct, nDone + "/" + ids.length),
      el("div", { class: "hp-text" }, [el("b", { text: T.progress + " · " + nDone + " " + T.modulesDone }), link ? el("span", {}, [(s.last && s.last.href ? T.cont : T.begin) + " ", link]) : null])
    ]));
    slot.appendChild(el("details", { class: "hp-backup" }, [el("summary", { text: T.backup }), el("p", { class: "small muted", text: T.note }), el("div", { class: "row" }, [exp, imp]), msg]));
    slot.hidden = false;
  }

  // ---------------------------------------------------------- quiz runner (one question per screen)
  // items: [{ question, options?: [..], answer: index (mc) or text (open), explanation?, tag? }]
  function quiz(host, items, opts) {
    opts = opts || {};
    var i = 0, right = 0, results = [];
    host.innerHTML = "";
    var head = el("div", { class: "study-head" }), meter = el("div", { class: "meter" }, [el("span")]), stage = el("div", { "aria-live": "polite" });
    host.appendChild(el("div", { class: "study" }, [head, meter, stage]));
    var nextBtn = null, keyHandler = null;
    function setHead() {
      head.innerHTML = ""; head.appendChild(el("span", { text: T.q + " " + Math.min(i + 1, items.length) + " " + T.of + " " + items.length }));
      head.appendChild(el("span", { text: T.score + " " + right + "/" + results.length }));
      meter.firstChild.style.width = (100 * results.length / items.length) + "%";
    }
    function record(ok) { results.push(ok); if (ok) right++; setHead(); }
    function actions(btn) { nextBtn = btn; return el("div", { class: "study-actions" }, [btn]); }
    function advance() { i++; show(); }
    function nextButton() { return el("button", { class: "btn", type: "button", text: i + 1 < items.length ? T.next : T.finish, onclick: advance }); }
    function show() {
      stage.innerHTML = ""; nextBtn = null; setHead();
      if (i >= items.length) return summary();
      var q = items[i];
      var card = el("div", { class: "qcard" }, [q.tag ? el("span", { class: "qtag", text: q.tag }) : null, el("h2", { text: q.question })]);
      if (q.options) {
        var box = el("div", { class: "opts" });
        q.options.forEach(function (o, k) {
          box.appendChild(el("button", { class: "opt", type: "button", "data-k": k, onclick: function () { pick(k); } }, [el("span", { class: "opt-key", text: String.fromCharCode(65 + k) }), el("span", { text: o })]));
        });
        card.appendChild(box);
        var pick = function (k) {
          if (card.dataset.done) return; card.dataset.done = "1";
          var ok = k === q.answer;
          [].forEach.call(box.children, function (b, j) { b.disabled = true; if (j === q.answer) b.classList.add("right"); else if (j === k) b.classList.add("wrong"); else b.classList.add("dim"); });
          card.appendChild(el("div", { class: "feedback " + (ok ? "ok" : "bad") }, [el("b", { text: ok ? T.correct : T.wrong }),
            !ok ? el("span", { text: T.answerIs + " " + String.fromCharCode(65 + q.answer) + ". " }) : null, q.explanation ? el("span", { text: q.explanation }) : null]));
          record(ok);
          var nb = nextButton(); card.appendChild(actions(nb)); nb.focus({ preventScroll: true });
        };
        card._pick = pick;
      } else {
        var ta = el("textarea", { class: "answer-box", placeholder: T.typeHere, "aria-label": T.typeHere });
        card.appendChild(ta);
        var showBtn = el("button", { class: "btn", type: "button", text: T.show, onclick: function () {
          showBtn.parentNode.remove();
          card.appendChild(el("div", { class: "feedback model" }, [el("b", { text: T.model }), el("span", { text: q.answer })]));
          var yes = el("button", { class: "btn", type: "button", text: T.knew, onclick: function () { record(true); advance(); } });
          var no = el("button", { class: "btn btn--ghost", type: "button", text: T.didnt, onclick: function () { record(false); advance(); } });
          card.appendChild(el("div", { class: "study-actions" }, [no, yes]));
        } });
        card.appendChild(actions(showBtn));
      }
      card.appendChild(el("p", { class: "kbd-hint", text: T.keys }));
      stage.appendChild(card);
    }
    function summary() {
      var pct = items.length ? Math.round(100 * right / items.length) : 0;
      if (opts.onFinish) opts.onFinish(right, items.length);
      stage.appendChild(el("div", { class: "qcard summary" }, [
        ring(pct, pct + "%"), el("p", { class: "eyebrow", text: T.done }), el("div", { class: "big", text: right + " / " + items.length }),
        el("p", { class: "muted", text: pct >= 80 ? T.great : T.ok }),
        el("div", { class: "study-actions" }, [el("button", { class: "btn", type: "button", text: T.again, onclick: function () { i = 0; right = 0; results = []; if (opts.reshuffle) items = shuffle(items); show(); } })])
      ]));
    }
    if (host._keys) doc.removeEventListener("keydown", host._keys);
    keyHandler = host._keys = function (e) {
      if (!host.isConnected || /TEXTAREA|INPUT/.test(e.target.tagName)) return;
      var card = stage.querySelector(".qcard");
      var n = "1234".indexOf(e.key); if (n < 0) n = "abcd".indexOf(e.key.toLowerCase());
      if (n >= 0 && card && card._pick && !card.dataset.done && items[i] && items[i].options && n < items[i].options.length) { e.preventDefault(); card._pick(n); }
      else if (e.key === "Enter" && nextBtn && doc.activeElement === doc.body) { e.preventDefault(); nextBtn.click(); }
    };
    doc.addEventListener("keydown", keyHandler);
    show();
  }

  // ---------------------------------------------------------- module filter chips
  function chips(host, values, selected, multi, onChange) {
    var wrap = el("div", { class: "chips", role: multi ? "group" : "radiogroup" });
    values.forEach(function (v) {
      var label = v; if (Array.isArray(v)) { label = v[1]; v = v[0]; }
      var b = el("button", { class: "chip", type: "button", text: label, "data-v": v, "aria-pressed": String(selected.indexOf(v) >= 0) });
      b.addEventListener("click", function () {
        if (multi) b.setAttribute("aria-pressed", String(b.getAttribute("aria-pressed") !== "true"));
        else wrap.querySelectorAll(".chip").forEach(function (c) { c.setAttribute("aria-pressed", String(c === b)); });
        onChange([].slice.call(wrap.querySelectorAll('[aria-pressed="true"]')).map(function (c) { return c.dataset.v; }));
      });
      wrap.appendChild(b);
    });
    host.appendChild(wrap);
    return wrap;
  }

  // ---------------------------------------------------------- flashcards (Leitner spaced review)
  // cards: [{ id, tag, front, back }]; opts: { key, filterKey, migrate(state) }
  function flashcards(host, cards, opts) {
    var INTERVALS = [0, 1, 3, 7, 16, 35];
    var state = store.get(opts.key, null); if (!state && opts.migrate) state = opts.migrate(); state = state || {};
    var day = Math.floor(Date.now() / 86400000);
    var tags = Array.from(new Set(cards.map(function (c) { return c.tag; })));
    var picked = store.get(opts.filterKey, tags).filter(function (t) { return tags.indexOf(t) >= 0; }); if (!picked.length) picked = tags;
    host.innerHTML = "";
    var label = opts.label || function (x) { return x; };
    chips(host, tags.map(function (x) { return [x, label(x)]; }), picked, true, function (sel) { picked = sel; store.set(opts.filterKey, sel); queue = build(); total = queue.length; show(); });
    var head = el("div", { class: "study-head" }), meter = el("div", { class: "meter" }, [el("span")]), stage = el("div");
    host.appendChild(el("div", { class: "study" }, [head, meter, stage]));
    function isDue(c) { var s = state[c.id]; return !s || s.due <= day; }
    function build() { return shuffle(cards.filter(function (c) { return picked.indexOf(c.tag) >= 0 && isDue(c); })); }
    var queue = build(), total = queue.length, flipped = false, card = null;
    function show() {
      stage.innerHTML = ""; flipped = false;
      head.innerHTML = ""; head.appendChild(el("span", { text: total + " " + T.due })); head.appendChild(el("span", { text: queue.length + " " + T.left }));
      meter.firstChild.style.width = (total ? 100 * (total - queue.length) / total : 100) + "%";
      if (!picked.length) { stage.appendChild(el("div", { class: "empty" }, [el("p", { text: T.pick })])); return; }
      if (!queue.length) { stage.appendChild(el("div", { class: "empty" }, [el("div", { class: "big", text: T.none }), el("p", { text: T.noneText })])); return; }
      var c = queue[0];
      card = el("div", { class: "flip", role: "button", tabindex: "0", "aria-label": T.flip }, [el("div", { class: "flip-inner" }, [
        el("div", { class: "face face--front" }, [el("span", { class: "face-tag", text: label(c.tag) }), el("div", { class: "face-text", text: c.front }), el("span", { class: "face-hint", text: matchMedia("(hover:hover)").matches ? T.flipK : T.flip })]),
        el("div", { class: "face face--back", "aria-hidden": "true" }, [el("span", { class: "face-tag", text: label(c.tag) }), el("div", { class: "face-text", text: c.back })])
      ])]);
      var grades = el("div", { class: "grade" });
      [[T.again2, 0, T.soon, "btn--ghost"], [T.good, 1, INTERVALS[Math.min(5, ((state[c.id] || {}).box || 0) + 1)] + "d", ""], [T.easy, 2, INTERVALS[Math.min(5, ((state[c.id] || {}).box || 0) + 2)] + "d", "btn--quiet"]].forEach(function (g) {
        grades.appendChild(el("button", { class: "btn " + g[3], type: "button", disabled: true, onclick: function () { grade(c, g[1]); } }, [el("span", { text: g[0] }), el("small", { text: g[2] })]));
      });
      var flip = function () {
        flipped = !flipped; card.classList.toggle("is-flipped", flipped);
        card.querySelector(".face--back").setAttribute("aria-hidden", String(!flipped)); card.querySelector(".face--front").setAttribute("aria-hidden", String(flipped));
        grades.querySelectorAll("button").forEach(function (b) { b.disabled = false; });
      };
      card.addEventListener("click", flip);
      card._flip = flip; card._grade = function (g) { if (!grades.querySelector("button").disabled) grade(c, g); };
      stage.appendChild(card); stage.appendChild(grades);
    }
    function grade(c, g) {
      var s = state[c.id] || { box: 0, due: day };
      if (g === 0) { s.box = 0; queue.push(queue.shift()); }
      else { s.box = Math.min(INTERVALS.length - 1, s.box + g); s.due = day + INTERVALS[s.box]; queue.shift(); }
      state[c.id] = s; store.set(opts.key, state); show();
    }
    doc.addEventListener("keydown", function (e) {
      if (!card || !host.isConnected || /TEXTAREA|INPUT|BUTTON/.test(e.target.tagName)) return;
      if (e.key === " " || e.key === "Enter") { e.preventDefault(); card._flip(); }
      else if ("123".indexOf(e.key) >= 0 && flipped) card._grade(+e.key - 1);
    });
    show();
  }

  window.Kit.quiz = quiz;
  window.Kit.chips = chips;
  window.Kit.flashcards = flashcards;
  window.Kit.shuffle = shuffle;
  window.Kit.el = el;
  window.Kit.t = T;
  doc.dispatchEvent(new Event("kit:ready"));
})();
