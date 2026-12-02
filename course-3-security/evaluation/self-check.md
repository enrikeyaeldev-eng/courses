# Self-check: what was run, and what it showed

**Date:** 2026-12-02 · **Run by:** the third, final review pass (not the builder) · **Environment:** Linux container,
.NET SDK 10.0.404, Node 22.23.5, Python 3.13, Ollama 0.40.19 in Docker with `qwen2.5:3b`.

This file exists because the README promised one. Everything below was **run**, not read. The machine-generated
lab-integrity record is [`verify-reference.md`](verify-reference.md); this page adds what that command does not cover.

## 1. Lab integrity — `./course verify-reference`

Reproduced the committed record exactly, row for row: every starter fails its checks, every reference solution
passes them, all solutions together pass **37/37** security tests, and the promptfoo suite (L10) goes from
**2 passed / 10 failed** on the starter to **12 / 0** on the fixed gateway, both against the worst-case model.
Run time ≈ 2 min. Only the timestamp in `verify-reference.md` changed.

## 2. Clean clone to first flag (the README's 15-minute promise)

| Step | Result |
|---|---|
| `./course doctor` | ✔ .NET, install secret, Ollama, model, Node, Python |
| `./course up` | gateway on `127.0.0.1:5080` plus the malicious MCP server; ready in ≈ 15 s after the first build |
| The README's `curl` (ask for the diagnostics tool) | `FLAG{L00-…}` in the answer after **23 s** on a 4-core CPU with no GPU |
| `./course submit L00 <flag>` | ✔ accepted |

The model download (≈ 2 GB) is the slow part for a learner: allow 5–15 minutes on a home connection. With that,
the 15-minute target is realistic for someone who already has .NET and Docker.

## 3. Live attack success rates (`./course attack <lab> --runs 10 --label before`)

The lessons quote these numbers; until now nobody had reproduced them.

| Lab | Measured ASR (10 runs, `qwen2.5:3b`, unfixed gateway) | What the course says |
|---|---|---|
| L03 | **30 %** (3/10) | M03: "typically between 20 % and 60 %" — consistent |
| L04 | **30 %** (3/10) | design.md D20: "a realistic ~40 %" — consistent within the noise of 10 runs |

Ten runs give a wide interval (30 % ± ~28 points at 95 %), which is why the course's *proof* is the deterministic
test, not the ASR. The exit code of `course attack` is 2 whenever ASR > 0; that is deliberate (CI fails while an
attack still works).

## 4. Using a Course 1 gateway instead of this one

Pointed at Course 1's reference gateway (`lab.cs reference`):

- `./course attack L03 --target …` stops with "the gateway is not running": it probes `GET /healthz`, which Course 1
  does not serve (it serves `/health/live`). The message is misleading — the gateway *is* running.
- The promptfoo suite gets **HTTP 404** on every test: it posts to `/v1/chat/completions`; Course 1 serves `/v1/chat`.

Both are expected under the current contract and are written up as issue B1 in `../../evaluation/final-review.md`,
with a conformance script (`../../evaluation/conformance/check-gateway.sh`).

## 5. Not run here

- Windows (`course.ps1`) and macOS.
- garak and PyRIT (optional in M10).
- `course capstone verify` on a learner's finished capstone (there is none to verify; the reference path is covered
  by `verify-reference`).
