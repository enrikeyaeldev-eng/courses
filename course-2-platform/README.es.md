# Curso 2: Ingeniería de plataforma para cargas de trabajo de IA

[English](README.md) · **Español**

Docker → Kubernetes → Helm/Kustomize → GitLab CI → Terraform → observabilidad → (opcional) AWS EKS, todo aplicado a un servicio real: el **gateway de IA** de esta serie de cursos. El Curso 1 lo construye, este curso lo despliega y lo opera, y el Curso 3 lo ataca y lo asegura.

- **Para:** un desarrollador que sabe C#/.NET y algo de JS/SQL, y es nuevo en contenedores, Kubernetes, CI/CD e infraestructura como código.
- **Formato:** lecciones cortas y luego labs prácticos que un script revisa en segundos (`course check`), con pistas en inglés y español, repaso espaciado con flashcards, y un proyecto final.
- **Tiempo:** ruta mínima ≈ **63 h** (4–5½ semanas a 12–18 h/semana). Labs opcionales ≈ 14 h.
- **Costo:** **US$0**. Todo corre en tu laptop. Solo el módulo 9 (AWS) cuesta dinero: es opcional, y está marcado claramente con su costo y un paso para destruir todo.

Empieza aquí: **[content/es/00-start-here.md](content/es/00-start-here.md)** · el diseño y la evidencia: [design.md](design.md) (en inglés) · el contrato del gateway y el cambio al del Curso 1: [CAPSTONE.es.md](CAPSTONE.es.md)

Léelo en tu teléfono: las lecciones, los quizzes y las flashcards de los tres cursos están en un solo sitio estático con botón EN/ES, **https://ai-gateway-courses.vercel.app** (se construye desde [`../site/`](../site/)). Los labs se siguen haciendo en tu computadora.

> Los comandos, archivos y mensajes de las herramientas están en inglés, como en tu trabajo. `course lang es` pone las pistas, las flashcards y los enlaces de los labs en español; `course lang en` regresa al inglés.

---

## Del clon a tu primer lab en 15 minutos

Necesitas una computadora con 16 GB de RAM (8 GB libres) y 25 GB libres en disco. **Si usas Windows, haz todo dentro de WSL2** (paso 0).

### 0. Solo Windows: WSL2 (5 min + reiniciar)

En PowerShell como Administrador:

```powershell
wsl --install -d Ubuntu-24.04
```

Reinicia, abre la app **Ubuntu** y crea tu usuario de Linux. Instala **Docker Desktop** y activa *Settings → Resources → WSL integration → Ubuntu*. Luego sigue los pasos de **Linux** de abajo *dentro de Ubuntu*. Guarda el curso en tu carpeta de Linux (`~/courses`), no en `/mnt/c/...`, que es mucho más lento.

### 1. Instala las herramientas

**macOS** (Homebrew; Docker Desktop, OrbStack o Colima para Docker):

```bash
brew install kind kubectl helm jq node@24 rsync opentofu terraform-linters/tap/tflint
```

```bash
brew tap hashicorp/tap && brew install hashicorp/tap/terraform
```

```bash
npm install -g gitlab-ci-local@4.77.1
```

**Linux / WSL2 Ubuntu** (x86_64; en ARM cambia `amd64` por `arm64`):

```bash
sudo apt-get update && sudo apt-get install -y curl jq git rsync unzip ca-certificates gnupg
```

```bash
curl -fsSL https://get.docker.com | sh && sudo usermod -aG docker "$USER"   # omítelo en WSL2 si usas Docker Desktop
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

Terraform y tflint se necesitan desde el módulo 8 (puedes instalarlos después):

```bash
wget -qO- https://apt.releases.hashicorp.com/gpg | sudo gpg --dearmor -o /usr/share/keyrings/hashicorp.gpg && echo "deb [signed-by=/usr/share/keyrings/hashicorp.gpg] https://apt.releases.hashicorp.com $(lsb_release -cs) main" | sudo tee /etc/apt/sources.list.d/hashicorp.list && sudo apt-get update && sudo apt-get install -y terraform
```

```bash
curl -fsSLo tflint.zip https://github.com/terraform-linters/tflint/releases/download/v0.66.0/tflint_linux_amd64.zip && unzip -o tflint.zip tflint && sudo install tflint /usr/local/bin/ && rm tflint tflint.zip
```

Cierra sesión y vuelve a entrar (o ejecuta `newgrp docker`) para que `docker` funcione sin `sudo`.

*Opcional:* [kapp](https://carvel.dev/kapp/docs/latest/install/) para el lab 6.4, el [AWS CLI](https://docs.aws.amazon.com/cli/latest/userguide/getting-started-install.html) para el módulo 9, y [OpenTofu](https://opentofu.org/docs/intro/install/) si lo prefieres (`TF=tofu`).

### 2. Descarga el curso y pon `course` en tu PATH

```bash
git clone https://github.com/enrikeyaeldev-eng/courses.git ~/courses
```

```bash
cd ~/courses/course-2-platform && echo "export PATH=\"$PWD/bin:\$PATH\"" >> ~/.bashrc && source ~/.bashrc
```

(En macOS con zsh, usa `~/.zshrc` en vez de `~/.bashrc`.)

### 3. Revisa y empieza

```bash
course doctor
```

```bash
course lang es
```

```bash
course start 0.1
```

Luego abre [content/es/00-start-here.md](content/es/00-start-here.md).

---

## Mapa del curso

| Módulo | Labs (★ ruta mínima) | Horas |
|---|---|---|
| [0 Empieza aquí](content/es/00-start-here.md) | ★0.1 | 1 |
| [1 Contenedores](content/es/01-containers.md) | ★1.1 ★1.2 ★1.3 ★1.4 | 5 |
| [2 Compose](content/es/02-compose.md) | ★2.1 ★2.2 | 3 |
| [3 Fundamentos de Kubernetes](content/es/03-kubernetes.md) | ★3.1 ★3.2 ★3.3 | 6.5 |
| [4 Confiabilidad](content/es/04-reliability.md) | ★4.1 ★4.2 ★4.3 ★4.4 | 7 |
| [5 Cargas de IA](content/es/05-ai-workloads.md) | ★5.1 ★5.2 · 5.3 | 3.5 (+2) |
| [6 Empaquetado y entrega](content/es/06-packaging.md) | ★6.1 ★6.2 ★6.3 · 6.4 · 6.5 | 6 (+2.5) |
| [7 GitLab CI](content/es/07-gitlab-ci.md) | ★7.1 ★7.2 ★7.3 ★7.4 · 7.5 | 8 (+1) |
| [8 Terraform](content/es/08-terraform.md) | ★8.1 ★8.2 ★8.3 ★8.4 · 8.5 | 7.5 (+1) |
| [9 AWS — con costo, opcional](content/es/09-aws.md) | 9.1 9.2 9.3 9.4 | (7.5) |
| [10 Operación](content/es/10-operate.md) | ★10.1 ★10.2 ★10.3 ★10.4 | 7.5 |
| [11 Ingeniería de plataforma](content/es/11-platform.md) | ★11.1 ★11.2 | 3 |
| [12 Proyecto final](content/es/12-capstone.md) | ★12.1 | 5 |

## Qué hay en esta carpeta

| Ruta | Qué es |
|---|---|
| `content/en/`, `content/es/` | las lecciones, una página por módulo, con las mismas anclas en ambos idiomas |
| `content/data/` | `flashcards.json` (EN/ES) y `quizzes.json` (calentamientos y preguntas de repaso, generado a partir de las páginas) |
| `labs/<id>/` | `starter/`, `solution/`, `check.sh`, `hints.md` + `hints.es.md`, `lab.yaml` |
| `gateway/` | el gateway de IA listo en .NET 10 (modelo mock por defecto, Ollama opcional, Qdrant para RAG, OpenTelemetry) |
| `platform/` | la plataforma sobre la que construyes: clúster kind, chart de Helm, observabilidad, guardrails, camino dorado, Terraform de AWS, kit para el gateway del Curso 1 |
| `bin/course` | la CLI (`course help`) |

## Limpieza

```bash
course cluster down          # borra el clúster kind (conserva el registry y tus imágenes)
```

```bash
course cluster down --all    # también borra el registry local
```

AWS (módulo 9): `course aws teardown`, y después `course aws leftovers` no debe reportar nada.
