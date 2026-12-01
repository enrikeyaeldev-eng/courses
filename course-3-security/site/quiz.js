// Interactive retrieval quiz (touch-friendly). Data: ../data/quizzes.json
(async () => {
  const app = document.getElementById("app");
  const data = await (await fetch("../data/quizzes.json")).json();
  const pick = (o) => (o && (o[LANG] ?? o.en)) || "";
  const select = document.createElement("div");
  select.innerHTML = data.map(m => `<button class="sec" data-m="${m.module}" style="margin:4px">${m.module}</button>`).join("");
  app.append(select);
  const area = document.createElement("div"); app.append(area);
  function run(mod) {
    const qs = data.find(m => m.module === mod).questions.slice().sort(() => Math.random() - .5);
    let i = 0, score = 0;
    const show = () => {
      if (i >= qs.length) { area.innerHTML = `<div class="card"><b>${UI.score}: ${score}/${qs.length}</b></div>`; return; }
      const q = qs[i];
      area.innerHTML = `<div class="card"><div class="muted">${mod} · ${i + 1}/${qs.length}</div><p><b>${pick(q.q)}</b></p><div id="a"></div></div>`;
      const a = area.querySelector("#a");
      if (q.type === "mc") {
        (q.options[LANG] ?? q.options.en).forEach((o, k) => {
          const b = document.createElement("button"); b.className = "opt"; b.textContent = o;
          b.onclick = () => {
            a.querySelectorAll(".opt").forEach((x, j) => { x.disabled = true; if (j === q.answer) x.classList.add("ok"); });
            if (k === q.answer) score++; else b.classList.add("bad");
            const n = document.createElement("div"); n.innerHTML = `<p>${k === q.answer ? "✅ " + UI.correct : "❌ " + UI.wrong}. ${pick(q.explain)}</p>`;
            const nx = document.createElement("button"); nx.textContent = UI.next; nx.onclick = () => { i++; show(); };
            n.append(nx); a.append(n);
          };
          a.append(b);
        });
      } else {
        a.innerHTML = `<textarea placeholder="${UI.yours}…"></textarea><p><button>${UI.show}</button></p>`;
        const showBtn = a.querySelector("button");
        showBtn.onclick = () => {
          showBtn.remove();
          const ans = document.createElement("div"); ans.className = "card";
          ans.innerHTML = `<b>${UI.model}:</b> ${pick(q.model)}`;
          a.append(ans);
          const yes = document.createElement("button"); yes.textContent = "✅ " + UI.knew; yes.onclick = () => { score++; i++; show(); };
          const no = document.createElement("button"); no.className = "sec"; no.textContent = "🔁 " + UI.again; no.style.marginLeft = "8px"; no.onclick = () => { i++; show(); };
          a.append(yes, no);
        };
      }
    };
    show();
  }
  select.querySelectorAll("button").forEach(b => b.onclick = () => run(b.dataset.m));
  const fromHash = location.hash.slice(1);
  run(data.some(m => m.module === fromHash) ? fromHash : data[0].module);
})();
