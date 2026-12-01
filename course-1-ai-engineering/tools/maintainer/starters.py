#!/usr/bin/env python3
"""
Maintainer tool: keeps lab starters in sync with solutions.

Source of truth = files under solutions/<step>/<path-from-repo-root>.
A solution file contains one or more marked blocks:

    // >>> LAB 06.1: instruction shown to the learner
    ...solution code...
    // === STARTER            (optional section)
    // starter code, commented out
    // <<< LAB 06.1

The starter written to <path-from-repo-root> replaces each block with
    // TODO LAB 06.1: instruction
    <starter code uncommented>   (or: throw new NotImplementedException("LAB 06.1: instruction");)

Files without markers are whole-file solutions; their starter is maintained by hand.

Usage:
    python3 tools/maintainer/starters.py extract   # one-time: move marked capstone files into solutions/
    python3 tools/maintainer/starters.py sync      # regenerate starters from solutions
    python3 tools/maintainer/starters.py check     # exit 1 if starters are out of sync (used in CI)
"""
import pathlib, re, sys

ROOT = pathlib.Path(__file__).resolve().parents[2]
SOLUTIONS = ROOT / "solutions"
BEGIN = re.compile(r"^(?P<indent>\s*)// >>> LAB (?P<step>[0-9E][0-9.]*): ?(?P<instr>.*)$")
STARTER = re.compile(r"^\s*// === STARTER\s*$")
END = re.compile(r"^\s*// <<< LAB (?P<step>[0-9E][0-9.]*)\s*$")


def steps_in(text):
    return {m.group("step") for m in map(BEGIN.match, text.splitlines()) if m}


def to_starter(text):
    out, lines, i = [], text.splitlines(keepends=False), 0
    while i < len(lines):
        m = BEGIN.match(lines[i])
        if not m:
            out.append(lines[i]); i += 1; continue
        indent, step, instr = m.group("indent"), m.group("step"), m.group("instr").strip()
        i += 1
        starter = None
        while not END.match(lines[i]):
            if STARTER.match(lines[i]):
                starter = []
            elif starter is not None:
                starter.append(lines[i])
            i += 1
        i += 1  # skip END
        out.append(f"{indent}// TODO LAB {step}: {instr}")
        if starter:
            for s in starter:
                stripped = s[len(indent):] if s.startswith(indent) else s.lstrip()
                if stripped.startswith("// "):
                    out.append(indent + stripped[3:])
                elif stripped.strip() == "//":
                    out.append("")
                else:
                    raise ValueError(f"starter line is not commented: {s!r}")
        else:
            msg = instr.replace('"', "'")
            out.append(f'{indent}throw new NotImplementedException("LAB {step}: {msg}");')
    return "\n".join(out) + ("\n" if text.endswith("\n") else "")


def extract():
    for f in sorted((ROOT / "capstone").rglob("*.cs")):
        if any(p in ("bin", "obj") for p in f.parts):
            continue
        text = f.read_text()
        steps = steps_in(text)
        if not steps:
            continue
        if len(steps) != 1:
            sys.exit(f"{f}: more than one lab step in one file: {steps}")
        rel = f.relative_to(ROOT)
        dest = SOLUTIONS / steps.pop() / rel
        dest.parent.mkdir(parents=True, exist_ok=True)
        dest.write_text(text)
        f.write_text(to_starter(text))
        print(f"extracted {rel} -> {dest.relative_to(ROOT)}")


def sync(check_only):
    stale = []
    for sol in sorted(SOLUTIONS.rglob("*")):
        if not sol.is_file():
            continue
        text = sol.read_text()
        if not steps_in(text):
            continue  # whole-file solution
        rel = pathlib.Path(*sol.relative_to(SOLUTIONS).parts[1:])
        target = ROOT / rel
        wanted = to_starter(text)
        if not target.exists() or target.read_text() != wanted:
            stale.append(str(rel))
            if not check_only:
                target.parent.mkdir(parents=True, exist_ok=True)
                target.write_text(wanted)
    for s in stale:
        print(("out of sync: " if check_only else "updated: ") + s)
    if check_only and stale:
        sys.exit(1)
    print("starters in sync" if not stale or not check_only else "")


if __name__ == "__main__":
    cmd = sys.argv[1] if len(sys.argv) > 1 else "check"
    {"extract": extract, "sync": lambda: sync(False), "check": lambda: sync(True)}[cmd]()
