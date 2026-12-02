# Course 2: Platform Engineering for AI Workloads

**English** · [Español](README.es.md)

Docker → Kubernetes → Helm/Kustomize → GitLab CI → Terraform → observability → (optional) AWS EKS, all applied to one real service: the **AI gateway** of this course series. Course 1 builds it, this course ships and runs it, and Course 3 attacks and secures it.

- **For:** a developer who knows C#/.NET and some JS/SQL, and is new to containers, Kubernetes, CI/CD and infrastructure as code.
- **Format:** short lessons, then hands-on labs that a script checks in seconds (`course check`), with hints in English and Spanish, spaced flashcard review, and a capstone.
- **Time:** minimum path ≈ **63 h** (4–5½ weeks at 12–18 h/week). Optional labs ≈ 14 h.
- **Cost:** **US$0**. Everything runs on your laptop. Only Module 9 (AWS) costs money: it is optional, and it is clearly marked with the cost and a teardown step.

Start here: **[content/en/00-start-here.md](content/en/00-start-here.md)** · the design and the evidence behind it: [design.md](design.md) · [research/report.md](research/report.md) · the gateway contract and the Course 1 swap: [CAPSTONE.md](CAPSTONE.md)

Read on your phone: the lessons, quizzes and flashcards of all three courses are on one static site with an EN/ES toggle, **https://ai-gateway-courses.vercel.app** (built from [`../site/`](../site/)). Labs still run on your computer.

---

## From clone to your first lab in 15 minutes

You need a computer with 16 GB RAM (8 GB free) and 25 GB of free disk. **Windows users: do everything inside WSL2** (step 0).

### 0. Windows only: WSL2 (5 min + a restart)

In PowerShell as Administrator:

```powershell
wsl --install -d Ubuntu-24.04
```

Restart, open the **Ubuntu** app, and create your Linux user. Install **Docker Desktop** and enable *Settings → Resources → WSL integration → Ubuntu*. Then follow the **Linux** steps below *inside Ubuntu*. Keep the course in your Linux home folder (`~/courses`), not in `/mnt/c/...`, which is much slower.

### 1. Install the tools

**macOS** (Homebrew; Docker Desktop, OrbStack or Colima for Docker):

```bash
brew install kind kubectl helm jq node@24 rsync opentofu terraform-linters/tap/tflint
```

```bash
brew tap hashicorp/tap && brew install hashicorp/tap/terraform
```

```bash
npm install -g gitlab-ci-local@4.77.1
```

**Linux / WSL2 Ubuntu** (x86_64; on ARM replace `amd64` with `arm64`):

```bash
sudo apt-get update && sudo apt-get install -y curl jq git rsync unzip ca-certificates gnupg
```

```bash
curl -fsSL https://get.docker.com | sh && sudo usermod -aG docker "$USER"   # skip on WSL2 if you use Docker Desktop
```

```bash
curl -Lo kind https://kind.sigs.k8s.io/dl/v0.33.0/kind-linux-amd64 && sudo install kind /usr/local/bin/ && rm kind
```

```bash
curl -LO https://dl.k8s.io/release/v1.37.3/bin/linux/amd64/kubectl && sudo install kubectl /usr/local/bin/ && rm kubectl
```

```bash
curl -fsSL https://get.helm.sh/helm-v4.3.2-linux-amd64.tar.gz | tar -xz && sudo install linux-amd64/helm /usr/local/bin/ && rm -rf linux-amd64
```

```bash
curl -fsSL https://deb.nodesource.com/setup_24.x | sudo bash - && sudo apt-get install -y nodejs && sudo npm install -g gitlab-ci-local@4.77.1
```

Terraform and tflint are needed from Module 8 (you can install them later):

```bash
wget -qO- https://apt.releases.hashicorp.com/gpg | sudo gpg --dearmor -o /usr/share/keyrings/hashicorp.gpg && echo "deb [signed-by=/usr/share/keyrings/hashicorp.gpg] https://apt.releases.hashicorp.com $(lsb_release -cs) main" | sudo tee /etc/apt/sources.list.d/hashicorp.list && sudo apt-get update && sudo apt-get install -y terraform
```

```bash
curl -fsSLo tflint.zip https://github.com/terraform-linters/tflint/releases/download/v0.66.0/tflint_linux_amd64.zip && unzip -o tflint.zip tflint && sudo install tflint /usr/local/bin/ && rm tflint tflint.zip
```

Log out and in again (or run `newgrp docker`) so that `docker` works without `sudo`.

*Optional:* [kapp](https://carvel.dev/kapp/docs/latest/install/) for lab 6.4, the [AWS CLI](https://docs.aws.amazon.com/cli/latest/userguide/getting-started-install.html) for Module 9, and [OpenTofu](https://opentofu.org/docs/intro/install/) if you prefer it (`TF=tofu`).

### 2. Get the course and put `course` on your PATH

```bash
git clone https://github.com/enrikeyaeldev-eng/courses.git ~/courses
```

```bash
cd ~/courses/course-2-platform && echo "export PATH=\"$PWD/bin:\$PATH\"" >> ~/.bashrc && source ~/.bashrc
```

(On macOS with zsh, use `~/.zshrc` instead of `~/.bashrc`.)

### 3. Check, then start

```bash
course doctor
```

```bash
course start 0.1
```

Then open [content/en/00-start-here.md](content/en/00-start-here.md) (or [the Spanish version](content/es/00-start-here.md)). Want hints and links in Spanish? Run `course lang es`; `course lang en` switches back.

---

## Course map

| Module | Labs (★ minimum path) | Hours |
|---|---|---|
| [0 Start here](content/en/00-start-here.md) | ★0.1 | 1 |
| [1 Containers](content/en/01-containers.md) | ★1.1 ★1.2 ★1.3 ★1.4 | 5 |
| [2 Compose](content/en/02-compose.md) | ★2.1 ★2.2 | 3 |
| [3 Kubernetes fundamentals](content/en/03-kubernetes.md) | ★3.1 ★3.2 ★3.3 | 6.5 |
| [4 Reliability](content/en/04-reliability.md) | ★4.1 ★4.2 ★4.3 ★4.4 | 7 |
| [5 AI workloads](content/en/05-ai-workloads.md) | ★5.1 ★5.2 · 5.3 | 3.5 (+2) |
| [6 Packaging & delivery](content/en/06-packaging.md) | ★6.1 ★6.2 ★6.3 · 6.4 · 6.5 | 6 (+2.5) |
| [7 GitLab CI](content/en/07-gitlab-ci.md) | ★7.1 ★7.2 ★7.3 ★7.4 · 7.5 | 8 (+1) |
| [8 Terraform](content/en/08-terraform.md) | ★8.1 ★8.2 ★8.3 ★8.4 · 8.5 | 7.5 (+1) |
| [9 AWS — paid, optional](content/en/09-aws.md) | 9.1 9.2 9.3 9.4 | (7.5) |
| [10 Operating it](content/en/10-operate.md) | ★10.1 ★10.2 ★10.3 ★10.4 | 7.5 |
| [11 Platform engineering](content/en/11-platform.md) | ★11.1 ★11.2 | 3 |
| [12 Capstone](content/en/12-capstone.md) | ★12.1 | 5 |

## What is in this folder

| Path | What |
|---|---|
| `content/en/`, `content/es/` | the lessons, one page per module, same anchors in both languages |
| `content/data/` | `flashcards.json` (EN/ES) and `quizzes.json` (warm-ups and retrieval checks, generated from the pages) |
| `labs/<id>/` | `starter/`, `solution/`, `check.sh`, `hints.md` + `hints.es.md`, `lab.yaml` |
| `gateway/` | the ready-made .NET 10 AI gateway (mock model by default, Ollama optional, Qdrant for RAG, OpenTelemetry) |
| `platform/` | the platform you build on: kind cluster, Helm chart, observability, guardrails, golden path, AWS Terraform, Course 1 swap kit |
| `bin/course` | the CLI (`course help`) |
| `tools/` | maintainer scripts |

## Cleaning up

```bash
course cluster down          # delete the kind cluster (keeps the registry and your images)
```

```bash
course cluster down --all    # also delete the local registry
```

AWS (Module 9): `course aws teardown`, then `course aws leftovers` must report nothing.

## For maintainers

`course selftest all` runs every lab twice from a clean workspace: the starter must FAIL and the solution must PASS. Run `python3 tools/build_quizzes.py --check` after you edit a page. The results of the last full run are in [evaluation/self-check.md](evaluation/self-check.md).
