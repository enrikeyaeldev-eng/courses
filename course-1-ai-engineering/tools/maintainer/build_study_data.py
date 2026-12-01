#!/usr/bin/env python3
"""Generates study material from the structured data in course/data/ (the single source of truth):

  course/flashcards/deck.tsv, deck.es.tsv      Anki-importable decks (Front<TAB>Back<TAB>Tags)
  course/modules/*/quiz.md, quiz.es.md         retrieval questions with folded answers

Run after editing course/data/*.json:   python3 tools/maintainer/build_study_data.py
CI runs it with --check to make sure the generated files are up to date.
"""
import json
import pathlib
import sys

ROOT = pathlib.Path(__file__).resolve().parents[2]
DATA = ROOT / "course" / "data"
MODULES = ROOT / "course" / "modules"
LABELS = {
    "en": {"title": "Retrieval check", "intro": "Answer each question **from memory, out loud or on paper**, before opening the answer. Getting it wrong first and then checking is what makes it stick.",
           "answer": "Answer", "switch": "**English** · [Español](quiz.es.md)", "back": "Back to the module"},
    "es": {"title": "Práctica de recuperación", "intro": "Responde cada pregunta **de memoria, en voz alta o en papel**, antes de abrir la respuesta. Equivocarte primero y luego comprobar es lo que hace que se te quede.",
           "answer": "Respuesta", "switch": "[English](quiz.md) · **Español**", "back": "Volver al módulo"},
}


def module_dir(module: str) -> pathlib.Path:
    prefix = module.lower()
    matches = [d for d in MODULES.iterdir() if d.is_dir() and d.name.split("-")[0] == prefix]
    if len(matches) != 1:
        raise SystemExit(f"no unique module folder for {module}")
    return matches[0]


def render_quiz(items, lang):
    L = LABELS[lang]
    out = [L["switch"], "", f"# {L['title']}", "", L["intro"], ""]
    for n, item in enumerate(items, 1):
        t = item[lang]
        out.append(f"**{n}. {t['question']}**")
        out.append("")
        if "options" in t:
            for i, opt in enumerate(t["options"]):
                out.append(f"- {chr(65 + i)}) {opt}")
            out.append("")
            answer = f"{chr(65 + item['answer'])}) {t['options'][item['answer']]}"
            if t.get("explanation"):
                answer += f" — {t['explanation']}"
        else:
            answer = t["answer"]
        out.append(f"<details><summary>{L['answer']}</summary>\n\n{answer}\n</details>")
        out.append("")
    out.append(f"[{L['back']}](README{'.es' if lang == 'es' else ''}.md)")
    return "\n".join(out) + "\n"


def render_deck(cards, lang):
    rows = ["#separator:tab", "#html:false", "#tags column:3"]
    for c in cards:
        f, b = (c[lang][k].replace("\t", " ").replace("\n", " ") for k in ("front", "back"))
        rows.append(f"{f}\t{b}\tcourse1 m{c['module'].lower()} {lang}")
    return "\n".join(rows) + "\n"


def outputs():
    quiz = json.loads((DATA / "quiz.json").read_text(encoding="utf-8"))
    cards = json.loads((DATA / "flashcards.json").read_text(encoding="utf-8"))
    files = {}
    for module in sorted({q["module"] for q in quiz}):
        items = [q for q in quiz if q["module"] == module]
        d = module_dir(module)
        files[d / "quiz.md"] = render_quiz(items, "en")
        files[d / "quiz.es.md"] = render_quiz(items, "es")
    files[ROOT / "course" / "flashcards" / "deck.tsv"] = render_deck(cards, "en")
    files[ROOT / "course" / "flashcards" / "deck.es.tsv"] = render_deck(cards, "es")
    return files


if __name__ == "__main__":
    check = "--check" in sys.argv
    stale = []
    for path, text in outputs().items():
        if not path.exists() or path.read_text(encoding="utf-8") != text:
            stale.append(path.relative_to(ROOT))
            if not check:
                path.parent.mkdir(parents=True, exist_ok=True)
                path.write_text(text, encoding="utf-8")
    for s in stale:
        print(("stale: " if check else "wrote: ") + str(s))
    if check and stale:
        sys.exit(1)
