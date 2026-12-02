#!/usr/bin/env python3
"""Maintainer tool: extract every page's warm-up and retrieval check (EN + ES) into content/data/quizzes.json.

The markdown pages are the source of truth; this keeps the structured data in sync with them.
  python3 tools/build_quizzes.py           # write
  python3 tools/build_quizzes.py --check   # exit 1 if quizzes.json is out of date
"""
import json, pathlib, re, sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
HEAD = {"en": {"warmup": "## Warm-up", "check": "## Retrieval check"},
        "es": {"warmup": "## Calentamiento", "check": "## Preguntas de repaso"}}

def section(text, start):
    i = text.find("\n" + start)
    if i < 0:
        return None
    j = text.find("\n## ", i + 1 + len(start))
    return text[i:j if j > 0 else len(text)]

def parse(block):
    if not block:
        return []
    m = re.search(r"<details><summary>[^<]*</summary>(.*?)</details>", block, re.S)
    qs_part = block[:m.start()] if m else block
    ans_part = m.group(1) if m else ""
    num = re.compile(r"^(\d+)\.\s+(.*?)(?=^\d+\.\s|\Z)", re.S | re.M)
    qs = {int(n): " ".join(t.split()) for n, t in num.findall(qs_part)}
    ans = {int(n): " ".join(t.split()) for n, t in num.findall(ans_part)}
    return [{"n": n, "q": qs[n], "a": ans.get(n, "")} for n in sorted(qs)]

def build():
    pages = []
    for en in sorted((ROOT / "content/en").glob("*.md")):
        es = ROOT / "content/es" / en.name
        texts = {"en": en.read_text(encoding="utf-8"), "es": es.read_text(encoding="utf-8")}
        module = re.search(r"^module:\s*(\S+)", texts["en"], re.M).group(1)
        entry = {"page": en.stem, "module": module}
        for kind in ("warmup", "check"):
            items = {lang: parse(section(texts[lang], HEAD[lang][kind])) for lang in ("en", "es")}
            if len(items["en"]) != len(items["es"]):
                sys.exit(f"{en.name}: {kind} has {len(items['en'])} EN vs {len(items['es'])} ES questions")
            entry[kind] = [{"id": f"{en.stem}-{kind}-{e['n']}", "en": {"q": e["q"], "a": e["a"]},
                            "es": {"q": s["q"], "a": s["a"]}} for e, s in zip(items["en"], items["es"])]
        pages.append(entry)
    return {"version": 1, "generated_by": "tools/build_quizzes.py — do not edit by hand", "pages": pages}

out = ROOT / "content/data/quizzes.json"
data = json.dumps(build(), ensure_ascii=False, indent=1) + "\n"
if "--check" in sys.argv:
    if not out.exists() or out.read_text(encoding="utf-8") != data:
        sys.exit("content/data/quizzes.json is out of date: run python3 tools/build_quizzes.py")
    print("quizzes.json up to date")
else:
    out.write_text(data, encoding="utf-8")
    print(f"wrote {out.relative_to(ROOT)}")
