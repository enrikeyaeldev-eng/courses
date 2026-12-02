# Phase 1 research report — Course 1: AI Engineering in .NET

*Research done 2026-12-01. "Accessed" dates are 2026-12-01 unless noted. Each source has an ID like `[L3]`; the full list is at the end.*

This report answers four questions:

1. What does learning science say about how a working developer should learn this material alone?
2. What courses already exist, what do they do well, and where do learners struggle?
3. What state are the tools in, as of late 2026?
4. What do employers actually ask for?

It ends with the **design principles** used in `design.md`.

---

## 1. Learning science for adult, self-taught technical skills

### 1.1 Findings ranked by strength of evidence

| Technique | What it is | Evidence | Effect size / strength | Notes and limits |
|---|---|---|---|---|
| **Retrieval practice** (practice testing) | Trying to recall or produce an answer, rather than rereading | Dunlosky et al. 2013 rated it "high utility" [L1]. Adesope et al. 2017 meta-analysis: 118 articles, 272 effect sizes, ~15k participants [L2] | Hedges' g ≈ 0.50–0.70 against restudy (0.70 is how a later review reports Adesope; Rowland 2014 found 0.50) [L2][L3] | **Strong.** The gap over restudy grows when the final test is more than a day later [L2]. Feedback after the test helped in some studies but not consistently [L2] |
| **Spacing** (distributed practice) | Spreading practice over days or weeks instead of cramming | Cepeda et al. 2006: 839 assessments, 317 experiments [L4]. Dunlosky: "high utility" [L1] | Often large. The best gap between sessions grows with how long you want to remember [L4] | **Strong for facts and concepts.** Weaker and less consistent for complex procedural skills (only about a third of "intellectual skill" studies showed a benefit [L4]). So: space the *concepts* with flashcards, and space the *skills* by revisiting them in later labs |
| **Worked examples → faded scaffolding** | Study a solved example, then solve problems where more and more steps are left to you | Worked-example effect, cognitive load theory; Renkl & Atkinson on fading [L5][L6] | Robust for novices | **Expertise reversal** (Kalyuga): once learners know the domain, worked examples can *hurt* [L5]. Our learner is an expert in C# but a novice in LLMs. So use worked examples for the AI concepts and never for C# itself |
| **Interleaving** | Mixing problem types instead of practicing them in blocks | Brunmair & Richter 2019 meta-analysis: 59 studies, 238 effect sizes [L7] | g = 0.42 overall; strongly moderated (I² ≈ 77%) | Helps most when categories look similar but need different solutions (for example: should this be RAG, a tool call, or structured output?). Blocked practice can be better for first exposure. **Moderate evidence, depends on context** |
| **Active learning vs. lecture** | Doing problems during learning instead of listening | Freeman et al. 2014, PNAS: 225 STEM studies [L8] | SMD 0.47; lecture students were 1.5× more likely to fail | **Strong.** Supports hands-on labs over passive reading or video |
| **Productive failure** (problem first, then instruction) | Try a problem *before* being taught the method | Sinha & Kapur 2021: 53 studies, 166 comparisons [L9] | g = 0.36 [0.20, 0.51]; 0.37–0.58 when done faithfully | **Moderate.** Reverses for young learners and for domain-general skills. Use it sparingly, as short "predict first" prompts before a concept |
| **Guided vs. minimal guidance** | Pure discovery / "just build a project" | Kirschner, Sweller & Clark 2006 [L10]; reply by Hmelo-Silver et al. 2007 [L11] | — | The sources **disagree in tone but agree in substance**: unguided discovery is weak, and project-based or problem-based learning works *when it is scaffolded*. That is why the capstone uses guided TODOs with tests, not "build a gateway" with a blank page |
| **Deliberate practice** | Focused practice on weak points with feedback | Macnamara et al. 2014 meta-analysis [L12] | Explains ~12% of performance variance overall, and **<1% in professions** | **Contested.** Ericsson's side says the meta-analysis defined deliberate practice too broadly [L12]. What survives: practice aimed at specific weaknesses, with fast and specific feedback, is better than repeating what you already know. Hours alone are not the answer |
| **Feedback timing** | Immediate vs. delayed | Shute 2008 review [L13]; later timing studies [L14] | Mixed | Around a third of feedback studies found feedback *hurt* [L13]. Immediate feedback tends to help procedural learning and retention, while delayed feedback can help transfer [L14]. So: immediate automated test feedback during labs, and delayed retrieval quizzes (next session) for concepts |
| **Implementation intentions** | "When X happens, I will do Y" plans | Gollwitzer & Sheeran 2006: 94 tests, more than 8,000 people [L15] | d = 0.65 | **Strong, and relevant to self-paced dropout.** Weekly schedule plans in the course are cheap and backed by evidence |
| **Multimedia design** | Coherence (cut extras), signaling, segmenting | Mayer's reviews [L16]; independent meta-analyses [L17] | Mayer's medians: coherence 0.86, signaling 0.70. Independent signaling estimate: d = 0.38 | Mayer's own numbers are higher than independent ones, so trust the *direction* more than the size. Practical rule: short sections, diagrams beside the text they explain, no decorative content |

### 1.2 Myths and weak ideas to avoid

- **Learning styles ("I'm a visual learner").** Pashler et al. 2008 found no adequate evidence for matching teaching to a learner's preferred style (the "meshing hypothesis"). Several properly designed studies contradicted it [L18]. Willingham 2018 confirmed that later work had not changed this [L18]. → We do **not** offer "visual / auditory tracks". We use diagrams because a diagram suits the content (architecture, data flow), not because of a learner type.
- **Rereading and highlighting.** Dunlosky rated both "low utility" [L1]. → No "review the chapter" steps. Review means flashcards and quizzes.
- **"10,000 hours" and deliberate-practice absolutism.** See [L12].
- **"Video is the most engaging format, so it teaches best."** Engagement is not learning. Guo et al. 2014 is often quoted for "keep videos under 6 minutes". What the paper actually shows is that engagement falls with length; it does not measure learning [L19]. See 1.3.

### 1.3 Video vs. text vs. hands-on

- Freeman [L8] supports *doing* over *watching*.
- Guo et al. [L19] studied 6.9 million video sessions on edX. Shorter, informal videos kept people watching longer. (Watch time is an engagement measure, not a learning measure.)
- For a developer who studies in short evening blocks and will copy-paste commands, text can be searched, skimmed and diffed, which video cannot. Text also stays correct for longer: one `sed` can fix a renamed API in text, but fixing it in a video means re-recording.
- **Conclusion:** text plus diagrams plus hands-on labs make up the core. Video is optional and external (links to official short videos), never required.

### 1.4 Self-paced dropout

- Reich & Ruipérez-Valiente 2019 (*Science*) looked at 12.67 million edX registrations. 52% of registrants never started, and completion rates did not improve over six years [L20].
- Evidence on self-paced vs. cohort courses conflicts. One single-course study found 13% retention for the self-paced version vs. 45% for a fixed-schedule one, while another study found no difference [L20]. **Sources disagree.**
- What we can act on: early wins (first working lab within 15 minutes), a visible progress check, a defined weekly plan with implementation intentions [L15], and a minimum path that is short enough to finish.

### 1.5 Spaced-repetition tooling

- Anki has offered FSRS since 23.10 as an opt-in alternative to its SM-2-based default. Anki's docs say FSRS needs fewer reviews for the same retention, and is "roughly on par with SM-17" [L21]. Most head-to-head claims come from the FSRS community's own benchmark [L21]. → We ship an Anki-importable deck and recommend turning FSRS on, but the deck works with either scheduler.

---

## 2. What already exists

| Resource | What it does well | Where learners struggle / gaps | Currency |
|---|---|---|---|
| **Generative AI for Beginners .NET** (Microsoft, open source) [C1][C2] | Free. Version 2 (March 2026) was rebuilt on .NET 10 with `Microsoft.Extensions.AI` as the main abstraction. Supports cloud or local Ollama. Five lessons | Breadth over depth. Lessons are samples, not a cumulative project. Pure Semantic Kernel samples were moved to a deprecated folder in v2, and the announcement says "if you went through v1, this is a different course" [C2]. Little on evals, gateways or production concerns. Setup depends on Codespaces or a cloud account for some paths | Current (March 2026) |
| **Microsoft Learn docs for .NET AI** (`learn.microsoft.com/dotnet/ai`) [T1][T6] | Authoritative and up to date: quickstarts for `IChatClient`, vector stores, evaluation libraries | Reference material, not a course. No sequencing, practice or assessment | Kept current |
| **Microsoft Agent Framework docs + migration guide** [T3][T4] | Official. Covers the move from Semantic Kernel and AutoGen | Changes fast (1.0 in April 2026, 1.28 by December 2026). Many blog tutorials from 2025 use preview APIs | Current |
| **Polyglot Notebooks / .NET Interactive** | Used to be the standard way to do interactive C# tutorials | **Deprecated** (extension March 27 2026; .NET Interactive April 24 2026, repository archived). Users reacted badly to the short notice [T10] | **Do not use** |
| **AI Evals for Engineers & PMs** (Husain & Shankar, Maven) [C3][C4] | The consensus pick for evals: error analysis, LLM-as-judge, CI suites | Expensive (~US$4,200–4,500 depending on source, **sources disagree**). Live cohort, so it doesn't fit a fixed self-paced week. Python-centric. Reviewers note much of it is free on Hamel's blog [C4][C5] | Current |
| **DeepLearning.AI short courses** [C6] | Free and short (1–3 h each). Good breadth | Python only. Notebook-based, so little software-engineering practice (tests, DI, deployment). Not cumulative | Frequently updated |
| **Chip Huyen, *AI Engineering* (O'Reilly, 2025)** | Widely recommended conceptual book on evals, RAG, agents and inference optimization | A book, so no practice. Python-flavored. *Not verified by the searches this session; listed from prior knowledge as a recommended reading* | 2025 |
| **Anthropic, "Building effective agents"** [C7] | The clearest explanation of workflows vs. agents (prompt chaining, routing, evaluator-optimizer) | The page itself says much of the tooling has changed since December 2024 | Conceptually current |

**Gap we fill:** no free resource takes a .NET developer through a *single cumulative, production-shaped project* with *automated tests for every objective*, covering both the AI features (tools, MCP, RAG, evals) and the gateway/production concerns (routing, fallback, rate limits, caching, telemetry, cost, security).

---

## 3. Current state of the tools (checked against NuGet / vendor sites on 2026-12-01)

Versions below were read straight from the NuGet v3 API (`api.nuget.org/v3-flatcontainer/<id>/index.json`) unless marked otherwise.

| Component | Version / status | 2026 changes | Course decision |
|---|---|---|---|
| **.NET** | .NET 10.0 (LTS, SDK 10.0.404) and .NET 11.0 (STS, SDK 11.0.100, released Nov 10 2026). .NET 8 and .NET 9 reached **end of support** Nov 10 2026 [T0] | .NET 11 shipped | **Target .NET 10 LTS** (supported to Nov 2028). Libraries also work on 11 |
| **Microsoft.Extensions.AI** (+ `.Abstractions`, `.OpenAI`) | **11.0.1** (stable, targets net8/9/10/11, netstandard2.0) [T1] | 11.x line Nov 2026; 10.x continues | `IChatClient`, `IEmbeddingGenerator`, middleware (function invocation, caching, OpenTelemetry). **Use 11.0.1** |
| **OllamaSharp** | **5.5.2**, implements `IChatClient` / `IEmbeddingGenerator` | `Microsoft.Extensions.AI.Ollama` is **deprecated**; NuGet names OllamaSharp as its replacement [T2] | Use OllamaSharp for the local, free provider |
| **Ollama** (server) | 0.40.19 (Wikipedia lists release 26 Nov 2026 [T11]; confirmed by `ollama --version` in the official Docker image on 2026-12-01) | Fast release cadence | Free local inference. Course models: `qwen3:1.7b` (chat, tool calling) and `all-minilm` (embeddings, 384 dimensions) |
| **ModelContextProtocol** C# SDK (+ `.AspNetCore`) | **2.4.0** stable. 1.0 shipped Feb 25 2026 [T5]; 2.x since mid-2026 | MCP spec **2026-07-28** removed protocol-level sessions (stateless Streamable HTTP) and deprecated Roots, Sampling, Logging and HTTP+SSE [T7] | Use 2.4.0, stateless HTTP transport. The .NET 10 SDK has a built-in `dotnet new mcpserver` template (verified; it currently pins `ModelContextProtocol.AspNetCore` 2.1.0, which we bump) |
| **Microsoft Agent Framework** (`Microsoft.Agents.AI`) | **1.28.0** stable. GA on April 3 2026 (some sources say the announcement was April 6) [T3][T8] | Successor to Semantic Kernel and AutoGen, which are now in maintenance mode (bug and security fixes only) [T4] | **Still the right choice for .NET agents** (see Decision D4). Built on `IChatClient`, so everything learned in the core carries over. Used in extension E1 |
| **Semantic Kernel** | Maintenance mode [T4] | — | Not taught (only mentioned, because learners will see it in legacy code) |
| **Microsoft.Extensions.VectorData.Abstractions** | 11.0.1 (GA) | — | Mentioned as the production abstraction. Official in-memory connector `Microsoft.SemanticKernel.Connectors.InMemory` is **still preview** (1.74.0-preview). `CommunityToolkit.VectorData.InMemory` 1.0.1 is stable |
| **Microsoft.Extensions.AI.Evaluation** (+ `.Quality`) | 11.0.1 | — | Introduced in Module 9 as the "next step" library. The lab builds a small harness first, so the concepts are clear |
| **OpenTelemetry .NET** | 1.21.0 | GenAI semantic conventions are **still in Development status**. In v1.42.0 (June 2026) they moved to the separate `semantic-conventions-genai` repository [T9] | Use the `gen_ai.*` names that `UseOpenTelemetry()` emits, and warn that they may change |
| **AWS Bedrock for MEAI** | `AWS.Bedrock.MEAI` 1.1.3 (renamed from `AWSSDK.Extensions.Bedrock.MEAI`) [T12] | Package rename | Optional paid extension only |
| **GitHub Models** (free tier) | **Status unclear.** Official docs describe a free tier, but two third-party sources (July and November 2026) say it has been retired [T13] | — | **Not used.** Too uncertain to build a course on |
| **Gemini API free tier** via OpenAI-compatible endpoint | Exists; free-tier limits vary and were cut in December 2025 per third-party sources [T14] | — | Optional "free cloud" path through the generic OpenAI-compatible provider. Not required |
| **Polyglot Notebooks** | Deprecated (see §2) [T10] | — | Not used; .NET 10 file-based apps (`dotnet run file.cs`) fill the "quick experiment" role |
| **xUnit** | xunit 2.9.3, xunit.v3 4.0.3 | — | xunit 2.9.3 (most tutorials still use it, and `dotnet new xunit` targets it) |

**API facts confirmed by building and running a spike** (on 2026-12-01, against Ollama 0.40.19 with `qwen3:0.6b`): `OllamaApiClient` works as an `IChatClient`; `GetResponseAsync<T>` produced a typed record; `UseFunctionInvocation()` called a C# tool; `IEmbeddingGenerator` returned 384-dimension vectors from `all-minilm`; `IChatClient.AsAIAgent()` (Agent Framework 1.28) produced an agent. One useful observation: `qwen3` "thinks" by default, so a 3-word reply cost **413 output tokens**. That is a real-world lesson about cost and latency, and Module 1 uses it.

---

## 4. What employers ask for

**Global AI-engineer postings (2026).** All of these are small or vendor-run samples, so read them as direction, not exact numbers:

- 390 postings [J1]: LLMs 63%, **evals 56%**, **agents 50%**, RAG 26%.
- 4,155 postings from one job board [J2]: LLMs first, agents 47%, RAG 40%.
- 43,500 postings [J3]: Python ~60%, cloud close behind, RAG ~32%.
- 198 companies [J4]: evals/benchmarking, agent building, **observability** and inference optimization named as core production skills.
- **Sources disagree on percentages** (RAG ranges from 26% to 40%), but every source agrees on the set: LLM APIs, RAG, agents/tool use, evals, observability, cloud, Python.

**Mexico specifically:**

- PwC's 2026 AI Jobs Barometer: demand for AI-related talent in Mexico roughly doubled during 2025 [J5].
- Get on Board / AWS: demand for AI skills up 148% from 2023 to 2025 [J6].
- CI&T: 76% of tech leaders plan to increase nearshore hiring [J7].
- Vendor salary data (Lemon.io; vendor marketing, low reliability) reports pay premiums for C#/.NET enterprise work and for LLM engineering [J7].

**Developer sentiment.** Stack Overflow 2025 [J8]: AI tool use is rising but trust is falling (46% distrust accuracy vs. 33% who trust it). 66% name "almost right" AI output as their top frustration, and 87% worry about agent accuracy. → *Evaluating and reviewing AI output* is a marketable skill. This supports both Module 9 (evals) and Module 11 (reviewing AI coding agents' work).

**Implications for the course:**

- Evals and agents/tool use must be in the **core path**, not extras.
- Observability and cost must be core too. Our gateway modules cover them, and they are what separates a production engineer from a demo builder.
- Python appears in most postings. → Optional Python versions of three labs (model call, RAG, evals) so the concepts transfer (requested by the course owner; matches J1–J3).
- Security: the OWASP Top 10 for LLM Applications **2026 edition** (published August 4, 2026; found during the build, after the first draft of this report used the 2025 edition) keeps prompt injection #1 and sensitive information disclosure #2. It moves excessive agency up to #3, drops improper output handling to #10, and renames system prompt leakage "hidden context exposure" [S1][S5]. These details come from secondary sources; the official text is at genai.owasp.org. The separate **OWASP Top 10 for Agentic Applications** (December 9, 2025) ranks **ASI01 Agent Goal Hijack** first [S6]. Indirect prompt injection is well documented [S2]. Willison's "lethal trifecta" gives a simple design rule: an agent with private data + untrusted content + external communication is exploitable, and the fix is to remove one of the three [S3]. → Module 10 covers these essentials. Course 3 goes deep.

---

## 5. Where sources disagree (summary)

- **Practice-test effect size:** g = 0.50 (Rowland) vs. 0.70 (Adesope as reported by a later review). Both are clearly positive.
- **Self-paced vs. scheduled MOOC dropout:** conflicting studies [L20].
- **Feedback timing:** immediate vs. delayed depends on the task [L13][L14].
- **Deliberate practice:** Macnamara vs. Ericsson on definitions [L12].
- **Multimedia effects:** Mayer's medians are larger than independent meta-analyses [L16][L17].
- **Agent Framework GA date:** April 3 vs. April 6 2026 [T8].
- **Job-market percentages:** vary by sample [J1–J4].
- **Gemini free-tier limits:** vary by source [T14].
- **GitHub Models status:** official docs vs. third-party retirement reports [T13].

---

## 6. Design principles derived (used in `design.md`)

1. **P1 — One cumulative, guided project.** Every lab adds a real component to the AI gateway (scaffolded project-based learning [L10][L11], active learning [L8]). No standalone toy exercises in the core path.
2. **P2 — Worked example → faded TODO.** Early labs give most of the code and leave small, focused gaps. Later labs leave more. C# boilerplate is never the exercise (expertise reversal [L5]).
3. **P3 — Automated, immediate feedback on code.** Every objective has a test. Tests run offline and deterministically using fake model clients, so feedback takes seconds and costs nothing [L13][L14]. Optional "live" checks run against Ollama.
4. **P4 — Retrieval, spaced.** Every module ends with retrieval questions answered *before* reading the answers. Every concept goes into an Anki deck. Each module opens with a 5-minute retrieval warm-up on *earlier* modules [L1][L2][L4].
5. **P5 — Interleave decisions, not syntax.** Mixed "which technique fits?" scenarios (prompting vs. structured output vs. tools vs. RAG vs. agent) appear in quizzes from Module 5 on [L7].
6. **P6 — Predict first.** Short "predict, then run" prompts before key experiments (tokens, temperature, cache hits). This is a light dose of productive failure [L9].
7. **P7 — Text, diagrams and code over video.** Mermaid diagrams sit next to the text they explain. No required video [L16][L19].
8. **P8 — Plan for dropout, and for speed.** First working lab in under 15 minutes. A minimum path of ~53 h: about 4 weeks for a learner studying 2–3 h on most weekdays (the learner's stated pace), ~10 weeks at 5–8 h/week. A weekly "when/where" plan [L15]. `lab progress` shows a visible progress table [L20].
9. **P9 — Zero cost by default.** Ollama locally, fakes in tests. Any paid step is labelled with a cost estimate.
10. **P10 — Built to stay current.** Versions are pinned in one place (`Directory.Packages.props`). An automated "freshness" check lists outdated packages. The course text cites the docs, not blog posts.
11. **P11 — Market-aligned.** Evals, agents/tools, RAG, observability and security are core. Python transfer labs are optional [J1–J5].
12. **P12 — Learn to direct and review AI coding agents.** The repo ships `AGENTS.md`. Every module has an "agent drill", and the review skill is assessed with an automated mutation-testing kata [J8].

---

## Sources

### Learning science
- [L1] Dunlosky, Rawson, Marsh, Nathan, Willingham (2013). *Improving Students' Learning With Effective Learning Techniques.* Psychological Science in the Public Interest 14(1). https://doi.org/10.1177/1529100612453266 — summary: https://www.psychologicalscience.org/news/releases/which-study-strategies-make-the-grade.html
- [L2] Adesope, Trevisan, Sundararajan (2017). *Rethinking the Use of Tests: A Meta-Analysis of Practice Testing.* Review of Educational Research 87(3). https://education.wsu.edu/documents/2018/01/rethinking-use-tests.pdf/ (DOI 10.3102/0034654316689306)
- [L3] Later review reporting g = 0.70 (Adesope) and 0.50 (Rowland 2014): https://pmc.ncbi.nlm.nih.gov/articles/PMC10409703
- [L4] Cepeda, Pashler, Vul, Wixted, Rohrer (2006). *Distributed practice in verbal recall tasks.* Psychological Bulletin 132(3). https://pubmed.ncbi.nlm.nih.gov/16719566/
- [L5] Worked-example effect and expertise reversal (Kalyuga; Reisslein, Atkinson et al. 2006): https://en.wikipedia.org/wiki/Worked-example_effect ; https://doi.org/10.1016/j.learninstruc.2006.02.008 (the ASU-hosted PDF returned 404 on 2026-12-02)
- [L6] MIT Open Learning, worked and faded examples: https://openlearning.mit.edu/mit-faculty/research-based-learning-findings/worked-and-faded-examples
- [L7] Brunmair & Richter (2019). *Similarity matters: A meta-analysis of interleaved learning.* Psychological Bulletin 145(11). https://pubmed.ncbi.nlm.nih.gov/31556629/
- [L8] Freeman et al. (2014). *Active learning increases student performance in science, engineering, and mathematics.* PNAS 111(23). https://pmc.ncbi.nlm.nih.gov/articles/PMC4060654/
- [L9] Sinha & Kapur (2021). *When Problem Solving Followed by Instruction Works.* Review of Educational Research. DOI 10.3102/00346543211019105 — https://phys.org/news/2021-09-productively-wiser.html
- [L10] Kirschner, Sweller, Clark (2006). *Why Minimal Guidance During Instruction Does Not Work.* Educational Psychologist 41(2). https://caseresources.hsph.harvard.edu/resource/why-minimal-guidance-during-instruction-does-not-work
- [L11] Hmelo-Silver, Duncan, Chinn (2007) and Sweller et al. reply (2007): https://ntnu.no/wiki/download/attachments/8324914/sweller_kirschner_clark_reply_ep07.pdf
- [L12] Macnamara, Hambrick, Oswald (2014). *Deliberate practice and performance… a meta-analysis.* Psychological Science. https://pubmed.ncbi.nlm.nih.gov/24986855/ ; critique: https://www.frontiersin.org/articles/10.3389/fpsyg.2019.02396/full
- [L13] Shute (2008). *Focus on Formative Feedback.* Review of Educational Research 78(1), 153–189 (via secondary summaries: https://link.springer.com/article/10.1007/s10984-024-09501-4)
- [L14] Effects of timing of formative feedback in computer-assisted learning environments: https://fis.tu-dresden.de/portal/en/publications/effects-of-timing-of-formative-feedback-in-computerassisted-learning-environments(256a8b86-ac39-410e-9271-f41149adc98c).html
- [L15] Gollwitzer & Sheeran (2006). *Implementation intentions and goal achievement: A meta-analysis.* https://www.socmot.uni-konstanz.de/publications/implementation-intentions-and-goal-achievement-meta-analysis-effects-and-processes
- [L16] Mayer, *Research-Based Principles for Designing Multimedia Instruction*: https://www.unh.edu/teaching-learning-resource-hub/sites/default/files/media/2023-06/itow-research-based-principles-for-designing-multimedia-instruction-mayer.pdf
- [L17] Meta-analysis of the signaling principle (d = .38): https://rex.libraries.wsu.edu/esploro/outputs/journalArticle/A-meta-analysis-of-signaling-principle-in/99900601052901842
- [L18] Pashler, McDaniel, Rohrer, Bjork (2008). *Learning Styles: Concepts and Evidence.* https://pubmed.ncbi.nlm.nih.gov/26162104/ ; Willingham (2018): https://www.aft.org/sites/default/files/ae_summer2018_willingham.pdf
- [L19] Guo, Kim, Rubin (2014). *How video production affects student engagement.* L@S 2014. https://up.csail.mit.edu/other-pubs/las2014-pguo-engagement.pdf
- [L20] Reich & Ruipérez-Valiente (2019). *The MOOC Pivot.* Science. https://webs.um.es/jruiperez/papers/journals/2019_Science_MOOCPivot_postprint.pdf ; self-paced comparison: https://e-archivo.uc3m.es/bitstream/10016/31087/1/temporal_CE_2020_ps.pdf
- [L21] Anki manual, *What spaced repetition algorithm does Anki use?* https://docs.ankiweb.net/faqs/what-spaced-repetition-algorithm

### Existing courses
- [C1] Generative AI for Beginners .NET — announcement (Feb 12 2025): https://devblogs.microsoft.com/dotnet/announcing-generative-ai-for-beginners-dotnet/
- [C2] Generative AI for Beginners .NET: Version 2 on .NET 10 (Mar 23 2026): https://devblogs.microsoft.com/dotnet/generative-ai-for-beginners-dotnet-version-2-on-dotnet-10/
- [C3] AI Evals for Engineers & PMs, review: https://www.aicoursereview.com/reviews/maven-ai-evals-for-engineers-and-pms
- [C4] Second review (price and format differ): https://www.systemdesign.academy/ai-evals-course
- [C5] Hamel Husain, *Your AI Product Needs Evals* (Mar 29 2024): https://hamel.dev/blog/posts/evals/ and *AI Evals FAQ*: https://hamel.dev/blog/posts/evals-faq/
- [C6] Roundup incl. DeepLearning.AI short courses (2026): https://www.dataquest.io/blog/best-ai-engineering-courses/
- [C7] Anthropic, *Building effective agents* (Dec 2024): https://www.anthropic.com/research/building-effective-agents

### Tools
- [T0] .NET release metadata (read 2026-12-01): https://dotnetcli.blob.core.windows.net/dotnet/release-metadata/releases-index.json
- [T1] Microsoft.Extensions.AI on NuGet: https://www.nuget.org/packages/Microsoft.Extensions.AI/ ; docs: https://learn.microsoft.com/dotnet/ai/
- [T2] OllamaSharp: https://www.nuget.org/packages/OllamaSharp ; deprecation of Microsoft.Extensions.AI.Ollama: https://www.nuget.org/packages/Microsoft.Extensions.AI.Ollama
- [T3] Microsoft Agent Framework 1.0 (Microsoft Tech Community): https://techcommunity.microsoft.com/blog/azuredevcommunityblog/the-future-of-agentic-ai-inside-microsoft-agent-framework-1-0/4510698
- [T4] Migration guide from Semantic Kernel: https://learn.microsoft.com/agent-framework/migration-guide/from-semantic-kernel ; RC announcement (Feb 19 2026): https://devblogs.microsoft.com/semantic-kernel/migrate-your-semantic-kernel-and-autogen-projects-to-microsoft-agent-framework-release-candidate/
- [T5] MCP C# SDK v1.0 (.NET Blog): https://devblogs.microsoft.com/dotnet/release-v10-of-the-official-mcp-csharp-sdk/ ; GitHub release: https://github.com/modelcontextprotocol/csharp-sdk/releases/tag/v1.0.0
- [T6] Vector stores in .NET: https://learn.microsoft.com/dotnet/ai/vector-stores/overview
- [T7] MCP specification 2026-07-28 changelog: https://modelcontextprotocol.io/specification/2026-07-28/changelog ; blog: https://blog.modelcontextprotocol.io/posts/2026-07-28/
- [T8] Agent Framework status overview (secondary, used only for dates): https://atlan.com/know/ai-agent/microsoft/agent-framework/
- [T9] OpenTelemetry GenAI conventions: https://opentelemetry.io/docs/specs/semconv/gen-ai/ ; new repo: https://github.com/open-telemetry/semantic-conventions-genai ; status article (2026): https://dev.to/azena-ai/opentelemetrys-genai-semantic-conventions-are-not-stable-yet-heres-what-actually-shipped-in-2026-3mke
- [T10] Polyglot Notebooks deprecation: https://www.devclass.com/databases/2026/02/14/microsoft-deprecates-polyglot-notebooks-developers-react/4091167 ; https://theregister.com/2026/02/12/polyglot_notebooks_deprecation
- [T11] Ollama (version infobox): https://en.wikipedia.org/wiki/Ollama
- [T12] AWS.Bedrock.MEAI: https://www.nuget.org/packages/AWS.Bedrock.MEAI/
- [T13] GitHub Models billing docs: https://docs.github.com/en/billing/concepts/product-billing/github-models ; retirement claims: https://www.activepieces.com/blog/github-models-pricing-2026-free-tier-and-paid-costs
- [T14] Gemini OpenAI compatibility: https://ai.google.dev/api/compatibility ; rate limits: https://ai.google.dev/gemini-api/docs/rate-limits

### Jobs and market
- [J1] 390-posting analysis (2026): https://dev.to/ali_82f3409ed625e8ba8515b/ai-engineer-roadmap-2026-what-390-job-postings-actually-require-3jdo
- [J2] 4,155-posting analysis: https://interviewstack.io/blog/how-ai-is-changing-ai-engineer-2026
- [J3] 43,500-posting analysis: https://axialsearch.com/insights/ai-engineering-jobs
- [J4] 198-company study: https://aijobprep.app/ai-engineer-skills
- [J5] PwC AI Jobs Barometer 2026 — Mexico: https://www.pwc.com/gx/en/issues/artificial-intelligence/job-barometer/aijb-2026-mexico.pdf ; https://mexicobusiness.news/cloudanddata/news/ai-talent-demand-doubled-mexico-during-2025-pwc
- [J6] AI job skills in Mexico +148%: https://mexicobusiness.news/talent/news/ai-job-skills-mexico-jump-148
- [J7] Nearshore and pay (CI&T via Mexico Business News; Lemon.io vendor data): https://mexicobusiness.news/tech/news/mexico-tech-hub-nearshoring-shifts-ai-and-engineering ; https://lemon.io/rate-calculator/mexico/
- [J8] Stack Overflow Developer Survey 2025 coverage: https://www.techrepublic.com/article/news-developer-trust-in-ai-declines/ ; https://devops.com/stack-overflow-survey-shows-ai-adoption-for-devs/

### Security
- [S1] OWASP Top 10 for LLM Applications 2025 (coverage): https://www.hackerone.com/blog/owasp-top-10-llms-2025-how-genai-risks-are-evolving ; project: https://genai.owasp.org/
- [S2] Greshake et al. (2023). *Not what you've signed up for: Compromising Real-World LLM-Integrated Applications with Indirect Prompt Injection.* AISec '23. https://arxiv.org/abs/2302.12173
- [S3] Willison, *The lethal trifecta for AI agents* (Jun 16 2025): https://simonwillison.net/2025/Jun/16/the-lethal-trifecta/
- [S5] OWASP Top 10 for LLM Applications 2026 (secondary coverage; official project page genai.owasp.org): https://aembit.io/blog/the-owasp-top-10-for-llm-applications-2026-what-changed-and-why-it-matters/ ; https://cycode.com/blog/owasp-top-10-llm-applications/
- [S6] OWASP Top 10 for Agentic Applications (Dec 9, 2025): https://genai.owasp.org/2025/12/09/owasp-top-10-for-agentic-applications-the-benchmark-for-agentic-security-in-the-age-of-autonomous-ai/
- [S4] Zheng et al. (2023). *Judging LLM-as-a-Judge with MT-Bench and Chatbot Arena.* NeurIPS. https://arxiv.org/abs/2306.05685
