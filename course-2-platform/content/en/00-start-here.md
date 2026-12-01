---
title: "0 · Start here"
module: M0
minutes: 60
---

# 0 · Start here

**English** · [Español](../es/00-start-here.md)

This course takes the AI gateway you built in Course 1 (or the ready-made one in `gateway/`) and teaches you to **ship and run it**: containers, Kubernetes, Helm, GitLab CI, Terraform, observability and, optionally, AWS. Everything runs on your laptop for free unless a page says otherwise in a red box.

## How this course is built to make you fast *and* make it stick

You told us your goal: learn as fast as possible without forgetting. That goal decides almost every design choice here. These are the habits, with the evidence behind each.

| You will… | Because… |
|---|---|
| **Do before you read much.** Every lesson is short and ends in a lab that a script checks. | People who *do* activities learn about six times more per unit of time than people who only read or watch (the "doer effect"). |
| **Answer questions before you see the answers** (warm-ups, retrieval checks, flashcards). | Recalling something strengthens memory far more than re-reading it (retrieval practice, effect size g ≈ 0.5). |
| **Review a little, often**, with `course review` (10 min per session). | Spaced reviews beat one long session for the same total time. Forgetting is fastest in the first days. |
| **Mix old and new.** Warm-ups ask about *earlier* modules, and break-fix labs mix several problems. | Interleaving teaches you to choose the right tool, not just to use the last one you saw (g ≈ 0.42). |
| **Predict, then run.** Many steps say *"Predict:"* before a command. | A wrong prediction you notice is one of the strongest learning signals there is. |
| **Get feedback in seconds.** `course check` tells you exactly what is wrong and where to look. | Fast, specific feedback is among the most effective things in teaching (d ≈ 0.48). |
| **Skip what you already know**, but only by proving it (diagnostic). | Explaining what you already know slows experts down (the "expertise reversal" effect). |

Two things this course does **not** do: it does not sort content by "learning style" (that idea is not supported by evidence), and it does not ask you to watch long videos. Links to short official docs and talks are there when a picture helps.

## A session, step by step (2–3 hours)

1. **10 min:** `course review` (flashcards due today), then the module **warm-up** (questions from earlier modules). Answer in your head or on paper *before* opening the answers.
2. **20–30 min:** read the lesson part for the next lab. Stop at each *Predict* prompt.
3. **60–120 min:** the lab. `course start <lab>` → edit `workspace/<lab>/` → `course check <lab>`. Stuck for 15 minutes? `course hint <lab>` (up to three levels; each one tells you more).
4. **5 min:** the **retrieval check** at the end of the section, without looking at the lab.

## The commands you will use every day

```bash
course doctor                # are my tools installed and working?
course list                  # all labs, ★ = minimum path, with your status
course start 1.1             # copy the starter into workspace/1.1/ and prepare the cluster
course check 1.1             # is it done? (exit code 0 = pass)
course hint 1.1              # next hint (EN/ES, see 'course lang')
course solution 1.1          # reference solution into workspace/1.1.solution/ (asks first if you have not passed)
course reset 1.1             # undo the lab's cluster changes and start over
course review                # spaced flashcard review (10 min)
course progress              # how far you are, and hours left on the minimum path
course lang es               # hints and page links in Spanish (course lang en to switch back)
```

> **Language.** Every page has an *English · Español* link at the top. `course lang es` switches hints, flashcards and lab links to Spanish, and you can switch back at any moment. Commands, file names and tool output stay in English, as they will in your job.

<a id="lab-01"></a>

## Lab 0.1: setup, diagnostic and study plan (1 h)

**Goal:** working tools, a plan you will actually follow, and a list of modules you may be able to skip.

1. Follow the install steps in [README.md](../../README.md) for your system (Windows → WSL2, macOS, Linux). Then run `course doctor` until every required line is green.
2. `course start 0.1` and open `workspace/0.1/plan.md`.
3. Write your plan as **if–then rules**: *"If it is Tuesday 7 pm, then I study one lab at my desk."* Plans phrased like this are carried out far more often than general intentions (implementation intentions, d ≈ 0.65). Write two session rules, one warm-up rule and one obstacle rule.
4. Do the five-minute **diagnostic** below and list the modules you will try to test out of.
5. `course check 0.1`.

<a id="diagnostic"></a>

## Diagnostic: skip what you can prove

For each module, ask yourself the three questions *without looking anything up*. If you can honestly answer yes to all three, run that module's **gate lab** cold with a 45-minute timebox:

```bash
course start 4.1 && course check 4.1   # after doing the work, no reading
course skip M4                         # only works if the gate lab(s) passed
```

Skipped modules still give you their **flashcards**. Skipping the practice must not mean skipping the review.

| Module | Could you, right now… | Gate lab |
|---|---|---|
| M1 Containers | write a multi-stage Dockerfile for .NET; explain image layers and cache order; explain why a digest is safer than a tag? | 1.2 |
| M2 Compose | wire three services with health-gated startup; explain service-name DNS; keep data in a named volume? | 2.1 |
| M3 Kubernetes basics | write a Deployment + Service; fix ImagePullBackOff, CrashLoopBackOff and an empty endpoint list? | 3.2 |
| M4 Reliability | choose startup vs readiness vs liveness probes; make shutdown graceful; route with Gateway API? | 4.1 + 4.4 |
| M5 AI workloads | keep a 2-minute streaming request alive through the edge *and* a rollout? | 5.1 |
| M6 Packaging | write a Helm chart from scratch; upgrade, test and roll back a release? | 6.1 + 6.2 |
| M7 GitLab CI | write rules/needs/artifacts; gate on a scan; reuse jobs with `spec:inputs`? | 7.2 + 7.3 |
| M8 Terraform | write a module with validated inputs; test it with a mock provider; lint it? | 8.2 + 8.4 |
| M10 Operate | write PromQL for error ratio, p95 and cost; unit-test an alert? | 10.2 |
| M11 Platform | build a paved road that another team can use without knowing Kubernetes? | 11.1 |

<a id="fast-schedule"></a>

## The minimum path and the time it takes

★ labs are the **minimum path: about 63 hours**. At 12–18 hours a week in 2–3-hour sessions, that is **4 to 5½ weeks**. Optional labs add about 14 hours, and the paid AWS module about 7.5 hours (≈ US$1–2 if you tear down after every session).

```mermaid
flowchart LR
  M0[0 Start] --> M1[1 Containers] --> M2[2 Compose] --> M3[3 Kubernetes] --> M4[4 Reliability]
  M4 --> M5[5 AI workloads]
  M4 --> M6[6 Helm/Kustomize]
  M6 --> M7[7 GitLab CI]
  M6 --> M8[8 Terraform]
  M8 -.optional, paid.-> M9[9 AWS]
  M6 --> M10[10 Operate]
  M7 --> M11[11 Platform]
  M8 --> M11
  M5 --> CAP[12 Capstone]
  M10 --> CAP
  M11 --> CAP
```

| Week (≈15 h) | Modules |
|---|---|
| 1 | 0, 1, 2, start of 3 |
| 2 | 3, 4, 5 |
| 3 | 6, 7 |
| 4 | 8, 10 |
| 5 | 11, capstone (+ any optional labs) |

## What you need

- A computer with **16 GB RAM** (8 GB free while working) and **25 GB** of free disk.
- Windows 11 with **WSL2**, macOS 13+ or Linux. On Windows, *everything* runs inside WSL2 (Ubuntu); see the README.
- No cloud account. Module 9 (AWS) is optional and clearly marked with its cost.

## Retrieval check

Answer from memory, then open the answers.

1. Name three habits this course uses to make learning stick, and what each one does.
2. What should the first 10 minutes of every session be?
3. What must be true before `course skip M4` works?
4. What is the difference between `course hint` and `course solution`, and when should you use each?

<details><summary>Answers</summary>

1. Any three of: retrieval practice (recalling strengthens memory), spacing (`course review` over days), interleaving (warm-ups from older modules), prediction before running, fast feedback from `course check`, doing over reading.
2. `course review` (due flashcards), then the module warm-up.
3. The module's gate lab(s), here 4.1 and 4.4, must have passed `course check`.
4. Hints are graded nudges: use them after about 15 minutes stuck. The solution is the full answer: compare with it *after* you pass, or when you have used all hints and are still stuck.

</details>
