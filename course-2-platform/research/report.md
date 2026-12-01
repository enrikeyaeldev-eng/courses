# Phase 1 research report

Course 2 — Platform Engineering for AI Workloads
Research done: 2026-12-01. Every source is listed at the end with its URL, its publication date where known, and the date I accessed it (all accessed 2026-12-01).

**How to read this report.** Each finding is followed by a strength rating:

- **Strong**: several meta-analyses or primary documentation agree.
- **Moderate**: one meta-analysis, or consistent but correlational evidence.
- **Weak**: single studies, vendor surveys, or blogs.

Claims that I checked against a primary page (official docs, release index, pricing page) are marked **[verified]**. Where sources disagree, the disagreement is stated, not hidden.

---

## 1. Learning science for adult, self-taught technical skills

### 1.1 What the evidence supports

| Technique | What it is | Evidence | Effect size | Strength |
|---|---|---|---|---|
| **Retrieval practice** (testing effect) | Recalling information from memory instead of re-reading it | Rowland 2014 meta-analysis, testing vs. restudy | g = 0.50 | Strong |
| | | Adesope et al. 2017 meta-analysis (broader comparison set) | reported g ≈ 0.6–0.7 (secondary sources; the gap with Rowland likely reflects broader inclusion criteria) | Strong |
| | | Dunlosky et al. 2013 review rates practice testing "high utility" | — | Strong |
| **Spacing** (distributed practice) | Spreading practice over days or weeks instead of cramming | Cepeda et al. 2006: 839 assessments in 317 experiments. The best gap grows with the retention interval, roughly 10–20 % of it. | Up to 150 % better recall at the optimal gap (Cepeda 2008) | Strong for the effect itself; **moderate** for the "10–20 %" rule (few studies with retention intervals > 1 week) |
| | | Spaced vs. massed *retrieval* practice | g = 0.74 (secondary source) | Moderate |
| **Worked examples → faded scaffolding** | Study a solved example first, then complete partly-solved ones, then solve alone | Worked-example effect is "very well established" in cognitive load theory (Educational Psychology Review meta-analysis) | Moderated by many factors | Strong |
| | **Expertise reversal**: the benefit shrinks or reverses as learners gain expertise (Kalyuga 2007) | — | — | Strong |
| **Self-explanation** | Explaining *why* each step works, to yourself | Bisra et al. 2018: 64 reports, 69 effect sizes | g = 0.55 (CI ≈ 0.45–0.65) | Strong |
| **Interleaving** | Mixing problem types within one practice session | Brunmair & Richter 2019: 59 studies | overall g = 0.42; large for visual categories (paintings g = 0.67); small or uncertain for maths and expository text | Moderate. Works when items are confusable, not always. |
| **Feedback** | Information about performance | Wisniewski, Zierer & Hattie 2020: 435 studies, N > 61,000 | d = 0.48, with very high heterogeneity. Information-rich feedback works best. Effects are larger for cognitive and motor skills. | Strong that it works; **inconsistent** on timing (immediate vs. delayed) |
| **Learning by doing** ("doer effect") | Doing practice activities instead of only reading or watching | Koedinger et al. 2015/2016: across 4 courses and 12,500+ students, about 6× more learning per activity than per page read or video watched. Replicated at VitalSource; one AP Java MOOC did *not* replicate on outcomes. | ~6× per unit (course-specific) | Moderate. Causal claims rest on quasi-experimental methods. |
| **Problem-solving before instruction** (productive failure) | Try the problem first, then get explicit instruction | Sinha & Kapur 2021: 53 studies, 166 comparisons | g = 0.37–0.58 when done with high fidelity | Moderate. It conflicts in part with Kirschner, Sweller & Clark 2006 (see below). |
| **Guided instruction vs. minimal guidance** | — | Kirschner, Sweller & Clark 2006: minimal guidance is less effective and less efficient for novices | — | Strong for novices. Disputed by Hmelo-Silver et al. 2007 for well-scaffolded problem-based learning. |
| **Project-based learning** | Learning organised around an extended project | Chen & Yang 2019: 30 studies, 12,585 students | d = 0.71 vs. traditional teaching | Moderate (school-level studies, high heterogeneity) |
| **Mastery learning** | Meet a criterion before moving on | Kulik, Kulik & Bangert-Drowns 1990: 108 evaluations | ≈ 0.5 (secondary; not checked against the original) | Moderate |
| **Video** | — | Noetel et al. 2021: 105 randomised trials, 7,776 students. Video *replacing* teaching gave g = 0.28; video *added to* existing teaching gave g = 0.80. Stronger for skills than for knowledge. | 0.28 / 0.80 | Moderate. Heterogeneity is large and design quality matters. |
| **Segmenting** (Mayer) | Learner-paced chunks instead of one continuous stream | Rey et al. 2019 | Positive | Moderate |
| **Implementation intentions** | "If it is Tuesday 7 pm, then I do lab 3" plans | Gollwitzer & Sheeran 2006: 94 tests, > 8,000 participants | d = 0.65 on goal attainment | Strong. Directly relevant to a learner with a full-time job. |
| **Spaced-repetition scheduling** | Algorithms that schedule flashcard reviews | Anki docs: FSRS needs fewer reviews than SM-2 for the same retention. The open benchmark of ~10k collections favours FSRS. | — | Moderate (benchmark of predictive accuracy, not of learning outcomes) |

### 1.2 Myths and weak claims to avoid

- **Learning styles ("I'm a visual learner").** Pashler et al. 2008 found almost no evidence for the meshing hypothesis (matching instruction to a preferred style), and a 2018 follow-up found effect sizes near zero. **Do not** offer "choose your learning style" paths. *Do* use words plus diagrams for everyone: Mayer's multimedia principle has a median d ≈ 1.35 across studies.
- **Re-reading and highlighting** are rated low utility (Dunlosky 2013). Courses that are mostly long reading pages invite exactly this.
- **"Deliberate practice explains expertise."** Macnamara et al. 2014 found deliberate practice explains about 4 % of performance variance in education and under 1 % in professions. Their definition is disputed, but practice alone is not the whole story. Feedback quality and well-designed tasks matter more than hours logged.
- **"Video is the best way to learn tech."** Not supported. Video *added* to active practice helps; video *instead of* practice helps little (Noetel 2021). Watching is the low end of the doer effect.

### 1.3 Self-paced completion

- Completion in open online courses has stayed low for years. Reich & Ruipérez-Valiente 2019 (Science, 12.67 M edX registrations): 52 % of registrants never entered the courseware, and completion did not improve over 6 years. Self-paced formats tend to complete *less* than cohort-paced ones (single-course evidence; **weak**).
- **Implication:** the course has to fight drop-off on purpose. Short sessions with a clear stopping point, visible progress, if-then study plans (d = 0.65), and early wins (a running container in session 1).

### 1.4 Where the evidence conflicts

- **Guidance vs. struggle.** Kirschner et al. argue strongly for explicit guidance for novices. Kapur's productive failure shows benefits from struggling *first* — but only for conceptual understanding, and only with high-fidelity design followed by instruction. My reading: the learner is a novice in infrastructure but an expert developer. So: worked example first for brand-new mechanics (expertise reversal says the experienced will outgrow it fast), and *break-fix* problems (struggle, then a reveal) once the basic model exists.
- **Feedback timing.** The evidence is mixed. Automated checkers give immediate *verification* feedback ("pod not Ready because readinessProbe fails on /readyz"). Explanations are kept in graduated hints, so learners attempt before they look.

---

## 2. What already exists

| Resource | Format | What works | Where learners struggle / what's outdated |
|---|---|---|---|
| **Killercoda** | Free browser scenarios, including CKA/CKAD practice | Zero setup; real clusters | Environments are short-lived, so you can't build a project that spans weeks. Free tier exists alongside paid plans. |
| **KodeKloud** | Video + browser labs, paid (~US$20/month per a 2026 comparison) | Large catalogue (advertises 1,280 labs), tightly coupled to exams | Video-heavy. Labs are isolated exercises, not one evolving system. Paywall. |
| **iximiuz Labs** | Freemium real-VM playgrounds and challenges | Real multi-node clusters, deep "how it works" content | Free tier limits playtime. Best for Linux and container internals, less for CI/IaC. |
| **SadServers** | Break-fix scenarios on live VMs, with a visible `check.sh` | The format: "something is broken, here's a check script, fix it". Time-boxed (10–30 min). | Few Kubernetes scenarios are free; Helm and StatefulSet ones are often paid. No continuity between scenarios. |
| **Katacoda** | (Historic) | — | Shut down for the public in 2022; Kubernetes.io tutorials using it stopped 2023-03-31. Many older courses still link to it. |
| **HashiCorp tutorials** (developer.hashicorp.com) | Free text tutorials + Associate 004 learning path | Authoritative and current. Terraform Associate 004 is based on Terraform 1.12. | Mostly need a real cloud account. Very little on testing and team workflows. |
| **Linux Foundation CKA/CKAD** | Exams + killer.sh simulator | **[verified]** Both on Kubernetes v1.37. US$445 exam-only, 2 hours, includes 2 killer.sh simulator sessions. CKAD domains: Design & Build 20 %, Deployment 20 %, Observability & Maintenance 15 %, Environment/Config/Security 25 %, Services & Networking 20 %. | Exam-shaped, not job-shaped: no CI, IaC or cloud. The CKA page links a v1.35 curriculum PDF while stating the exam is v1.37 — internal inconsistency. |
| **GitLab docs/tutorials** | Free text | Accurate and current | No break-fix, nothing on running pipelines offline. **[verified]** "CI/CD for external repositories" (GitHub) needs Premium. Pull mirroring needs Premium. |
| **CNCF / LF free courses** (e.g., Intro to Kubernetes) | Text + quizzes | Free, vendor-neutral | Mostly multiple choice; little automated hands-on assessment. |

**Common struggle points:**

- The Linux Foundation's "Kubernetes turns 10" report ranks the **learning curve** as the top Kubernetes challenge (59 %), ahead of security (44 %) and talent shortage (36 %).
- The 2025 CNCF Annual Survey reports cultural resistance (≈ 46–47 %) and skills gaps (≈ 38 %) as the main barriers. Write-ups disagree slightly on the exact numbers.
- Debugging is a distinct skill from building ("good programmers are not necessarily good debuggers"). It is rarely taught explicitly, and short structured debugging exercises reduced later debugging time.

**Gap in the market.** Nothing I found combines all of these:

1. One continuous, realistic app (an AI gateway) carried through containers → Kubernetes → CI → IaC → cloud → operations.
2. Runs fully locally and free.
3. Has automated checks for every objective.
4. Includes break-fix scenarios with graduated hints.
5. Covers AI-specific operating concerns (streaming, long requests, token cost, GPU scheduling concepts).

---

## 3. Current state of the tools (checked 2026-12-01)

Versions were taken from release indexes and registries: the Go module proxy, releases.hashicorp.com, dl.k8s.io, Docker Hub / MCR tag lists, the NuGet API, and npm.

| Tool | Current version | 2025–2026 changes that matter |
|---|---|---|
| **Kubernetes** | **1.37.3** (supported: 1.37, 1.36, 1.35) **[verified]** | 1.37 "Garhwal" released 2026-08-26. In-place pod resize GA in 1.35. DRA (Dynamic Resource Allocation) core GA in 1.34. 1.37 adds HPA scale-to-zero beta (on by default) and a GA Metrics API. **Kubelet refuses cgroup v1 hosts by default** (`failCgroupV1: true`) — I hit this myself while testing; see `evaluation/self-check.md`. |
| **ingress-nginx** | Retired | **[verified]** Retirement announced 2025-11-11. Maintenance stopped March 2026: no fixes or security patches. The project recommends Gateway API. **The course teaches Gateway API, not ingress-nginx.** |
| **Gateway API** | v1.7.0 (Go module, 2026-10-29) | The successor to Ingress. The Inference Extension (InferencePool) is at v1.x. I found no GA announcement for InferencePool, so it is presented as emerging. |
| **kind** | **v0.33.0** (2026-08-26), default node `kindest/node:v1.37.0` **[verified]** | Prints a cgroup v1 deprecation warning. |
| **k3d** | v5.9.0 | — |
| **Helm** | **v4.3.2** (2026-11-13); v3.22.1 | Helm 4 GA'd Nov 2025: server-side apply by default for new releases, WebAssembly plugins, SDK changes. **[verified]** Helm 3: last feature release 2026-09-09; security fixes only until **2027-02-10**. The course uses Helm 4. |
| **Kustomize** | v5.8.3 (also built into kubectl) | — |
| **kapp (Carvel)** | v0.66.2 (2026-11-11) | Still releasing. One third-party project (SAP's Kubeapps fork) dropped its kapp-controller plugin as "not actively maintained", so watch it. Covered briefly because the learner's organisation uses it. |
| **Argo CD** | v3.6.3 | CNCF 2025 end-user survey: Argo CD runs about 60 % of respondents' clusters. Octopus's State of GitOps: Argo ~50 % vs. Flux 11 % (vendor survey). |
| **Flux** | v2.10.1 | Smaller share; still CNCF graduated. |
| **Terraform** | **1.17.2** **[verified]** | Business Source License 1.1 since 2023. Production use is allowed unless you offer it as a hosted product that competes with HashiCorp's. IBM completed its HashiCorp acquisition in early 2025. Terraform Associate exam **004** (based on Terraform 1.12) launched 2026-01-08. |
| **OpenTofu** | **1.13.11** (1.13.0 released 2026-09-29) **[verified]** | MPL-2.0, CNCF Sandbox since 2025-04-23. 1.11 (Dec 2025): ephemeral resources and the `enabled` meta-argument. 1.12 (May 2026): dynamic `prevent_destroy`, import by identity. 1.13: experimental built-in linting. Native state encryption is OpenTofu-only. |
| **Docker Engine / Compose** | Engine 29.x, Compose v5.x (as installed here) | Docker Desktop is free only for companies with < 250 employees **and** < US$10 M revenue. Docker Engine itself is Apache-2.0. |
| **.NET** | **10.0 LTS** (10.0.15, Nov 2026); 11.0 STS released 2026-11-10 | .NET 10 images: Ubuntu 24.04 "noble" is the default; **no Debian images**; chiseled (distroless) variants; non-root `app` user (UID 1654); port **8080** default. .NET 8 and 9 reached EOL on 2026-11-10. |
| **OpenTelemetry .NET** | 1.21.0 | GenAI semantic conventions (`gen_ai.usage.input_tokens`, `gen_ai.client.token.usage`) are still **Development** status, not Stable. They moved to a dedicated repo in June 2026. The course uses them and flags that the names may change. |
| **OTel Collector contrib** | 0.166.0 | — |
| **Prometheus** | v3.16.0 | Prometheus 3 accepts OTLP natively. |
| **grafana/otel-lgtm** | 0.41.2 | One container bundling Collector + Prometheus + Tempo + Loki + Grafana. Fits a laptop. |
| **Qdrant** | v1.20.2 | — |
| **Ollama** | v0.40.19 | Registry reachable; small models (e.g., `qwen2.5:0.5b`) fit in a laptop's RAM. |
| **Trivy** | v0.76.2 | tfsec has been folded into Trivy (`trivy config`). |
| **TFLint** | v0.66.0 | — |
| **hadolint** | v2.15.1 | — |
| **kaniko** | Archived by Google, June 2025 | Forked by Chainguard and others. **The course does not teach kaniko.** It builds with BuildKit (docker buildx) and mentions Buildah. |
| **Bitnami images** | Catalog moved Aug/Sep 2025 | Free images moved to `bitnamilegacy` with no updates. Many old Helm tutorials now break. **The course avoids Bitnami charts and images.** |
| **LocalStack** | Community edition archived 2026-03-23 | Now needs an account/token. So "emulate AWS locally" is no longer a clean free default. The course uses Terraform mock providers plus a real-but-optional AWS module instead. |
| **GitLab.com Free** | — | **[verified]** 400 compute minutes per top-level group per month; 10 GiB per project; 5 users per private top-level group. Credit/debit card verification is required to use GitLab-hosted (shared) runners; a self-hosted runner avoids it. Push mirroring is Free; pull mirroring and "CI/CD for external repos" are Premium. `only`/`except` are **deprecated** in favour of `rules`. `include:component` + `spec:inputs` exist. |
| **gitlab-ci-local** | 4.77.1 (npm) | Runs `.gitlab-ci.yml` jobs locally in Docker. No GitLab account needed. |

### Terraform vs. OpenTofu: recommendation

**Write the course so every lab runs on either tool, default the commands to `terraform`, and teach OpenTofu as a first-class alternative.** Reasons:

1. The learner's organisation uses Terraform. Job postings say "Terraform", and the Terraform Associate exam exists.
2. For this learner's use (internal infrastructure), BSL restrictions don't apply.
3. The two are still compatible at the language level for everything this course teaches.
4. OpenTofu has real momentum: CNCF Sandbox; ~12 % adoption overall (vendor survey, **weak**); a majority of runs on some TACOS platforms; native state encryption.

**Lab code avoids features that exist in only one of them.** The checkers accept either binary (`TF=tofu course check ...`).

For a *new* organisation choosing today, I'd lean OpenTofu: licence, foundation governance, and state encryption. That is a recommendation for the learner's future decisions, not something the course enforces.

---

## 4. What employers ask for

| Source | Finding | Strength |
|---|---|---|
| Analysis of 396 platform-engineer postings (2026) | CI/CD 22 %, Kubernetes 20 %, Terraform 19 %, AWS 18 % | Weak–moderate (small, single source) |
| 224 remote platform postings | AWS, Python, Kubernetes, CI/CD, Terraform, GCP, Azure, Go | Weak |
| Stack Overflow Developer Survey 2025 | Docker 71.1 %, Kubernetes 28.5 %, Terraform 17.8 % usage (blog figures; another write-up gives Docker 59.1 % / K8s 26 % — conflicting) | Moderate |
| CNCF Annual Survey 2025 | 82 % production Kubernetes use; skills gaps a main barrier | Moderate |
| DORA 2025 (State of AI-assisted Software Development) | 90 % (announcement) / 94 % (exec summary) of orgs use an internal platform; platform quality is linked to getting value from AI. "AI is an amplifier." | Moderate |
| Gartner (via its own page) | By 2026, 80 % of **large** software engineering orgs will have platform teams (up from 45 % in 2022). Secondary sources often drop "large". | Analyst forecast |
| State of Platform Engineering Vol. 4 (518 engineers) | 45.3 % struggle with developer adoption; 29.6 % don't measure success; "shifting down" guardrails into the platform | Weak–moderate (community survey) |
| AI-infra postings (individual listings) | GPU Kubernetes (NVIDIA GPU Operator, MIG), vLLM/Triton serving, GPU cost/utilisation observability, 3–6 years of infra experience | Weak (examples, not counts) |
| Mexico market (Payscale, Himalayas, CodersLink 2026) | Mid-level DevOps median ≈ MX$434k–648k/year (sources differ); remote for US companies ≈ US$3,000–4,700 net/month; MLOps/LLM skills command ≈ 21 % premium in one contractor dataset | Weak (methods differ) |
| Linux Foundation State of Tech Talent 2025/2026 | Shortages in AI/ML, cloud, FinOps; organisations prefer upskilling; certifications used to verify skills | Moderate |

**Certification recommendation.** No rigorous study isolates the salary effect of a single certificate, and claims of "+10–20 %" are unsourced marketing. That said:

- **CKA is the most-cited Kubernetes credential.** It is performance-based (you solve tasks in a real cluster), which matches how this course assesses.
- **CKAD fits a developer moving toward platform work better.** Its domains — build, deploy, observe, configure, network — map almost one-to-one onto Modules 3–6 here.

**Recommendation:** after this course, take **CKAD** first (US$445, includes a retake and 2 killer.sh sessions). Consider CKA later if the job moves toward cluster operations. The **Terraform Associate (004)** is cheap and a reasonable second credential. For AWS, the **AWS Certified Solutions Architect – Associate** or **DevOps Engineer – Professional** carry the most recruiter recognition; they are not the focus here.

The course is not an exam-prep course, but Appendix C of `design.md` maps CKAD domains to modules.

---

## 5. Design principles derived from the evidence

1. **Doing beats watching.** Every module is built around hands-on labs on one evolving system. Reading is short and exists to set up the lab. *(Doer effect; Noetel 2021; Chen & Yang 2019)*
2. **Worked example → faded → independent.** Each new mechanic starts with a fully worked step, then a lab with TODOs (partly worked), then a break-fix or "build it yourself" task. Later modules give less scaffolding. *(Worked-example effect; expertise reversal; fading)*
3. **Retrieval, not re-reading.** Each module ends with retrieval questions (recall *before* revealing answers). Each module begins with a 5-minute warm-up on *earlier* modules. An Anki deck is shipped (FSRS-compatible). *(Testing effect g ≈ 0.5; spacing)*
4. **Spacing and interleaving are built into the schedule.** Warm-ups mix older topics. Break-fix "game days" in later modules deliberately mix container, Kubernetes, Helm and CI failures, because "which layer is broken?" is the confusable discrimination where interleaving helps. *(Brunmair & Richter 2019)*
5. **Immediate, specific, automated feedback.** Every objective has a checker that says *what* is wrong in plain language, not just pass/fail. Hints come in levels, so explanation feedback is delayed by choice. *(Wisniewski 2020)*
6. **Struggle with a safety net.** Break-fix scenarios: struggle first, then hints, then a full explanation. They are used only after the learner has the basic mental model. *(Kapur 2021, bounded by Kirschner 2006)*
7. **Self-explanation prompts** are built into labs ("Before you run this, predict what `kubectl get pods` will show and why"). *(Bisra 2018, g = 0.55)*
8. **Words + diagrams for everyone, no learning styles.** Mermaid diagrams sit next to the text, so they render on GitHub with no extra tools. *(Mayer; Pashler 2008)*
9. **Mastery gates, not time gates.** A module counts as done when its checkers pass, and the diagnostic lets an experienced learner skip ahead. *(Mastery learning; expertise reversal)*
10. **Design against drop-off.** Sessions of 45–90 minutes, each ending at a checkpoint. An if-then study plan in Module 0. A visible `course progress`. A first win (running container) in session 1. *(Reich 2019; Gollwitzer 2006)*
11. **Free and local by default; cloud is optional and costed.** Cost is a real barrier for a self-funded learner. The only paid modules are clearly marked, with estimates, teardown scripts and leftover checks.
12. **Teach what is current and what employers ask for.** Gateway API, not ingress-nginx. Helm 4. `rules`, not `only`/`except`. BuildKit, not kaniko. Terraform with OpenTofu parity. GitLab CI as the primary CI, mapped to GitHub Actions.
13. **No custom videos.** The evidence says video helps mostly as a *supplement*, and producing quality video isn't feasible here. Short, official external videos are linked as optional extras.

---

## 6. Sources

All accessed 2026-12-01. Publication dates are given where known.

### Learning science
1. Dunlosky, J. et al. (2013). Improving Students' Learning With Effective Learning Techniques. *Psychological Science in the Public Interest* 14(1). doi:10.1177/1529100612453266 — summary: https://www.aft.org/ae/fall2013/dunlosky
2. Rowland, C. A. (2014). The effect of testing versus restudy on retention: a meta-analytic review. *Psychological Bulletin*. https://pubmed.ncbi.nlm.nih.gov/25150680/
3. Adesope, O., Trevisan, D., Sundararajan, N. (2017). Rethinking the Use of Tests: A Meta-Analysis of Practice Testing. *Review of Educational Research* 87(3). https://education.wsu.edu/documents/2018/01/rethinking-use-tests.pdf/
4. Cepeda, N. J. et al. (2006). Distributed practice in verbal recall tasks: A review and quantitative synthesis. *Psychological Bulletin*. https://pubmed.ncbi.nlm.nih.gov/16719566/
5. Cepeda, N. J. et al. (2009). Optimizing distributed practice. https://home.cs.colorado.edu/~mozer/Research/Selected%20Publications/reprints/Cepedaetal2009.pdf
6. Kalyuga, S. (2007). Expertise reversal effect and its implications for learner-tailored instruction. *Educ. Psych. Review*. https://link.springer.com/article/10.1007/s10648-007-9054-3
7. Worked-example meta-analysis, *Educ. Psych. Review* (2010), doi:10.1007/s10648-010-9136-5. https://link.springer.com/doi/10.1007/s10648-010-9136-5
8. Bisra, K. et al. (2018). Inducing Self-Explanation: a Meta-Analysis. *Educ. Psych. Review*. https://doi.org/10.1007/s10648-018-9434-x
9. Brunmair, M., Richter, T. (2019). Similarity matters: A meta-analysis of interleaved learning and its moderators. *Psychological Bulletin* 145(11). https://pubmed.ncbi.nlm.nih.gov/31556629/
10. Wisniewski, B., Zierer, K., Hattie, J. (2020). The Power of Feedback Revisited. *Frontiers in Psychology*. https://www.frontiersin.org/articles/10.3389/fpsyg.2019.03087/full
11. Koedinger, K. et al. (2015). Learning is Not a Spectator Sport: Doing is Better than Watching. https://davis68.github.io/2016-12-12-ttt-uiuc/files/papers/koedinger-doing-watching-2015.pdf ; CMU news (Sept 2015): https://www.cmu.edu//news//stories/archives/2015/september/moocs-vs-oli.html
12. Sinha, T., Kapur, M. (2021). When Problem Solving Followed by Instruction Works: Evidence for Productive Failure. *Review of Educational Research* 91(5). https://ouci.dntb.gov.ua/works/4KnMgZq7
13. Kirschner, P., Sweller, J., Clark, R. (2006). Why Minimal Guidance During Instruction Does Not Work. *Educational Psychologist*. https://research.ou.nl/en/publications/why-minimal-guidance-during-instruction-does-not-work-an-analysis/
14. Chen, C.-H., Yang, Y.-C. (2019). Revisiting the effects of project-based learning on students' academic achievement: A meta-analysis. *Educational Research Review*. (Abstract-level data via https://pmc.ncbi.nlm.nih.gov/articles/PMC10411581/)
15. Kulik, C., Kulik, J., Bangert-Drowns, R. (1990). Effectiveness of Mastery Learning Programs: A Meta-Analysis. https://www.academia.edu/81783373/Effectiveness_of_Mastery_Learning_Programs_A_Meta_Analysis
16. Noetel, M. et al. (2021). Video Improves Learning in Higher Education: A Systematic Review. *Review of Educational Research* (Feb 17, 2021). https://www.aera.net/Newsroom/Video-Improves-Learning-in-Higher-Education-A-Systematic-Review
17. Mayer, R. — Research-based principles for designing multimedia instruction. https://www.unh.edu/teaching-learning-resource-hub/sites/default/files/media/2023-06/itow-research-based-principles-for-designing-multimedia-instruction-mayer.pdf
18. Gollwitzer, P., Sheeran, P. (2006). Implementation intentions and goal achievement: A meta-analysis. *Adv. Exp. Soc. Psychology* 38. https://www.socmot.uni-konstanz.de/publications/implementation-intentions-and-goal-achievement-meta-analysis-effects-and-processes
19. Pashler, H. et al. (2008). Learning Styles: Concepts and Evidence. https://pubmed.ncbi.nlm.nih.gov/26162104/ ; Mini-review (2018): https://www.ncbi.nlm.nih.gov/pmc/articles/PMC6113575/
20. Macnamara, B., Hambrick, D., Oswald, F. (2014). Deliberate practice and performance... a meta-analysis. *Psychological Science*. https://pubmed.ncbi.nlm.nih.gov/24986855/
21. Reich, J., Ruipérez-Valiente, J. (2019). The MOOC Pivot. *Science* 363(6423). https://webs.um.es/jruiperez/papers/journals/2019_Science_MOOCPivot_postprint.pdf
22. Anki manual — What spaced repetition algorithm does Anki use? https://docs.ankiweb.net/faqs/what-spaced-repetition-algorithm ; Benchmark: https://expertium.github.io/Benchmark.html
23. Debugging education: Context-Specific Instruction: A Longitudinal Study on Debugging Skill Acquisition (2025). https://arxiv.org/html/2509.22420v1 ; McCauley et al. "Debugging: finding, fixing and flailing". https://research.aber.ac.uk/en/publications/debugging-finding-fixing-and-flailing-a-multi-institutional-study/

### Existing courses and platforms
24. iximiuz — Learn-by-doing platforms. https://iximiuz.com/en/posts/learn-by-doing-platforms/ ; https://labs.iximiuz.com/about
25. Killercoda Kubernetes playground. https://killercoda.com/playgrounds/scenario/kubernetes
26. KodeKloud labs. https://kodekloud.com/courses/labs-kubernetes-crash-course/
27. SadServers Kubernetes troubleshooting. https://sadservers.com/scenarios/topic/kubernetes ; https://sadservers.com/labs/kubernetes/guide
28. Kubernetes blog — Free Katacoda Kubernetes Tutorials Are Shutting Down (2023-02-14). https://kubernetes.io/blog/2023/02/14/kubernetes-katacoda-tutorials-stop-from-2023-03-31/
29. Linux Foundation — CKAD page **[verified]**. https://training.linuxfoundation.org/certification/certified-kubernetes-application-developer-ckad/
30. Linux Foundation — CKA page **[verified]**. https://training.linuxfoundation.org/certification/certified-kubernetes-administrator-cka/
31. HashiCorp — Terraform Associate 004 review. https://developer.hashicorp.com/terraform/tutorials/certification-004/associate-review-004 ; Learning path: https://developer.hashicorp.com/terraform/tutorials/certification-004/associate-study-004
32. Linux Foundation Research — Kubernetes Turns 10 (2024). https://www.linuxfoundation.org/hubfs/LF%20Research/lfr_kubernetes10_110124a.pdf
33. CNCF Annual Survey 2025 report (Jan 2026). https://www.linuxfoundation.org/hubfs/Research%20Reports/CNCF_Annual_Survey_Report_1.15.26.pdf ; CNCF blog (2026-01-20): https://www.cncf.io/blog/2026/01/20/kubernetes-fuels-ai-growth-organizational-culture-remains-the-decisive-factor/

### Tools
34. Kubernetes releases page **[verified]**. https://kubernetes.io/releases/
35. Kubernetes v1.37 release blog (2026-08-26). https://kubernetes.io/blog/2026/08/26/kubernetes-v1-37-release/ ; InfoQ coverage: https://infoq.com/news/2026/09/kubernetes-1-37
36. Ingress NGINX Retirement (2025-11-11) **[verified]**. https://kubernetes.io/blog/2025/11/11/ingress-nginx-retirement/ ; Steering/SRC statement (2026-01-29): https://www.kubernetes.io/blog/2026/01/29/ingress-nginx-statement/
37. Gateway API Inference Extension intro (2025-06-05). https://kubernetes.io/blog/2025/06/05/introducing-gateway-api-inference-extension/ ; llm-d joins CNCF (2026-03-24): https://www.cncf.io/blog/2026/03/24/welcome-llm-d-to-the-cncf-evolving-kubernetes-into-sota-ai-infrastructure/
38. kind quick start **[verified]**. https://kind.sigs.k8s.io/docs/user/quick-start/ ; v0.33.0 release: https://github.com/kubernetes-sigs/kind/releases/tag/v0.33.0
39. Helm 4 released (Nov 2025). https://helm.sh/blog/helm-4-released ; CNCF announcement: https://www.cncf.io/announcements/2025/11/12/helm-marks-10-years-with-release-of-version-4/
40. Helm 3 End of Life (2026-06-02) **[verified]**. https://helm.sh/blog/helm-v3-end-of-life/
41. CNCF Argo CD end-user survey (2025-07-24). https://cncf.io/announcements/2025/07/24/cncf-end-user-survey-finds-argo-cd-as-majority-adopted-gitops-solution-for-kubernetes
42. The New Stack — Survey: Argo CD leaves Flux behind. https://thenewstack.io/survey-argocd-leaves-flux-and-other-gitops-platforms-behind/
43. OpenTofu blog (1.11 Dec 2025, 1.12 May 2026, 1.13 Sep 2026) **[verified]**. https://opentofu.org/blog/ ; https://opentofu.org/blog/opentofu-1-13-0/
44. CNCF — OpenTofu project page (Sandbox 2025-04-23). https://www.cncf.io/projects/opentofu/
45. HashiCorp BSL 1.1 text **[verified]**. https://www.hashicorp.com/en/bsl
46. releases.hashicorp.com/terraform **[verified]**. https://releases.hashicorp.com/terraform/
47. Scalr — OpenTofu vs Terraform 2026. https://scalr.com/learning-center/opentofu-vs-terraform ; CodeOxi survey: https://codeoxi.com/blog/opentofu-vs-terraform (vendor sources; weak)
48. Terraform tests / mock providers docs. https://developer.hashicorp.com/terraform/language/v1.13.x/tests
49. .NET release metadata (releases-index.json) **[verified]**. https://builds.dotnet.microsoft.com/dotnet/release-metadata/releases-index.json
50. .NET container docs / distroless. https://learn.microsoft.com/dotnet/core/docker/introduction ; https://github.com/dotnet/dotnet-docker/blob/main/documentation/distroless.md ; Rootless/port 8080 (2023-03-21): https://devblogs.microsoft.com/dotnet/securing-containers-with-rootless
51. OpenTelemetry GenAI semantic conventions (Development status). https://opentelemetry.io/docs/specs/semconv/gen-ai/gen-ai-spans/ ; registry: https://opentelemetry.io/docs/specs/semconv/attributes-registry/gen-ai/
52. Bitnami changes — Broadcom community (2025-08-18). https://community.broadcom.com/blogs/beltran-rueda-borrego/2025/08/18/how-to-prepare-for-the-bitnami-changes-coming-soon ; The New Stack: https://thenewstack.io/broadcom-ends-free-bitnami-images-forcing-users-to-find-alternatives/
53. Kaniko archive / Chainguard fork. https://www.chainguard.dev/unchained/fork-yeah-were-bringing-kaniko-back ; https://raw.githubusercontent.com/GoogleContainerTools/kaniko/main/README.md
54. LocalStack — Road ahead / single image (2026). https://blog.localstack.cloud/the-road-ahead-for-localstack/ ; InfoQ (Feb 2026): https://www.infoq.com/news/2026/02/localstack-aws-community
55. Docker Desktop license. https://docs.docker.com/subscription/desktop-license/
56. GitLab compute minutes **[verified]**. https://docs.gitlab.com/ci/pipelines/compute_minutes/ ; Pricing **[verified]**: https://about.gitlab.com/pricing/
57. GitLab CI/CD for external repositories (Premium) **[verified]**. https://docs.gitlab.com/ci/ci_cd_for_external_repos/
58. GitLab push mirroring (Free) / pull mirroring (Premium) **[verified]**. https://docs.gitlab.com/user/project/repository/mirror/push/ ; https://docs.gitlab.com/user/project/repository/mirror/pull/
59. GitLab identity verification **[verified]**. https://docs.gitlab.com/security/identity_verification/
60. GitLab CI YAML reference & deprecated keywords **[verified]**. https://docs.gitlab.com/ci/yaml/ ; https://docs.gitlab.com/ci/yaml/deprecated_keywords/
61. GitLab CI/CD components. https://docs.gitlab.com/ci/components
62. gitlab-ci-local (npm 4.77.1). https://www.npmjs.com/package/gitlab-ci-local
63. Version data: Go module proxy (proxy.golang.org `@latest` for kind, helm, kustomize, opentofu, terraform, trivy, tflint, argo-cd, flux2, kapp, gateway-api, …), Docker Hub tag API, MCR tag list, NuGet flat container API — queried 2026-12-01.

### Cloud costs
64. Amazon EKS pricing **[verified]**: $0.10/cluster-hour standard; $0.60 extended. https://aws.amazon.com/eks/pricing/
65. Amazon VPC pricing **[verified]**: public IPv4 $0.005/hour; NAT gateway example (US East–Ohio) $0.045/hour + $0.045/GB. https://aws.amazon.com/vpc/pricing/
66. Amazon ECR pricing **[verified]**: $0.10/GB-month; 500 MB-month free for one year. https://aws.amazon.com/ecr/pricing/
67. AWS Secrets Manager pricing **[verified]**: $0.40/secret-month; $0.05 per 10,000 calls. https://aws.amazon.com/secrets-manager/pricing/
68. Elastic Load Balancing pricing **[verified]**: ALB/NLB $0.0225/hour (US-East-1 example). https://aws.amazon.com/elasticloadbalancing/pricing/
69. DynamoDB on-demand pricing **[verified]**. https://aws.amazon.com/dynamodb/pricing/on-demand/
70. AWS Free Tier update (July 2025): up to $200 credits, 6-month free plan. https://aws.amazon.com/about-aws/whats-new/2025/07/aws-free-tier-credits-month-free-plan ; https://aws.amazon.com/blogs/aws/aws-free-tier-update-new-customers-can-get-started-and-explore-aws-with-up-to-200-in-credits/
71. EC2 on-demand pricing page (t3 per-instance prices did not render for automated reading; the course uses the AWS Pricing Calculator figure and tells learners to re-check). https://aws.amazon.com/ec2/pricing/on-demand/

### Platform engineering and job market
72. CNCF Platforms white paper & Platform Engineering Maturity Model. https://tag-app-delivery.cncf.io/wgs/platforms/maturity-model/readme/ ; https://tag-app-delivery.cncf.io/whitepapers/platform-eng-maturity-model/
73. State of Platform Engineering Vol. 4. https://platformengineering.org/reports/state-of-platform-engineering-volume-4 ; https://platformengineering.org/blog/five-key-recommendations-for-platform-teams-in-2026
74. Gartner — What is platform engineering. https://www.gartner.com/en/articles/what-is-platform-engineering
75. DORA 2025 State of AI-assisted Software Development. https://dora.dev/dora-report-2025/ ; https://cloud.google.com/blog/products/ai-machine-learning/announcing-the-2025-dora-report
76. Stack Overflow Developer Survey 2025 — Technology. https://survey.stackoverflow.co/2025/technology/ ; Retrospective (2026-09-30): https://stackoverflow.blog/2026/09/30/getting-ready-for-2026-results-a-look-back-on-developer-survey-findings/
77. Platform-engineer job posting analyses (2026). https://www.datamatastudios.com/careers/platform-engineer ; https://skillenai.com/data/role/platform-infrastructure-engineer ; https://remoteherd.com/article/remote-platform-engineering-jobs-guide
78. Linux Foundation 2026 State of Tech Talent. https://training.linuxfoundation.org/blog/just-released-2026-state-of-tech-talent-report/ ; 2025 report PDF: https://www.linuxfoundation.org/hubfs/Research%20Reports/LFTraining_Tech_Talent_Report_Global_2025_060525.pdf
79. AI-infrastructure job listings (examples). https://jobs.sapphireventures.com/companies/mirantis/jobs/87804453-ai-infrastructure-engineer ; https://www.tealhq.com/job/ai-infrastructure-engineer_7ea1ad5c54818979a70abb88e1d677238b765
80. Mexico salaries. https://www.payscale.com/research/MX/Job=Development_Operations_(DevOps)_Engineer/Salary ; https://himalayas.app/salaries/countries/mexico/mid-level-devops-engineer ; https://salaries.coderslink.com/ ; https://lemon.io/rate-calculator/mexico/
81. Certification overviews (secondary, weak). https://www.splunk.com/en_us/blog/learn/devops-certifications ; https://www.roberthalf.com/us/en/insights/career-development/which-it-certifications-are-most-valuable.html
