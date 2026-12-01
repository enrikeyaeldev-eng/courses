# Cursos: serie de Ingeniería de IA en .NET

[English](README.md) · **Español**

Tres cursos a tu ritmo que comparten un proyecto final: un **AI gateway** construido en .NET.
El Curso 1 lo construye, el Curso 2 lo despliega y opera, el Curso 3 lo ataca y lo asegura.

## Leer en línea

Los tres cursos son un solo sitio, en inglés y español, hecho para leerse en el teléfono:

**→ [https://ai-gateway-courses.vercel.app](https://ai-gateway-courses.vercel.app)** — los tres cursos, en inglés y español, hecho para el teléfono.

Se redespliega con cada push a `main`. El código está en [`site/`](site/); constrúyelo con `cd site && npm ci && npm test`.

Ahí están las lecciones, los quizzes, las tarjetas, el glosario y las pistas de los labs.
Los labs mismos corren en tu propia máquina.

## Los tres cursos

| Curso | Carpeta | Estado | Ruta mínima |
|---|---|---|---|
| 1 — Ingeniería de IA en .NET: construye el gateway | [`course-1-ai-engineering/`](course-1-ai-engineering/README.es.md) | Listo: 12 módulos + 3 extensiones, labs calificados, CI | ≈ 53 h · unas 4 semanas a 12–18 h/semana |
| 2 — Ingeniería de plataforma: despliégalo y opéralo | [`course-2-platform/`](course-2-platform/README.es.md) | Contenido completo: 13 módulos, 43 labs, lecciones, quizzes y tarjetas bilingües | ≈ 63 h · 3.5–5 semanas a 12–18 h/semana |
| 3 — Seguridad en sistemas de IA: atácalo y asegúralo | [`course-3-security/`](course-3-security/README.es.md) | Listo: 13 módulos, 12 labs, pruebas de seguridad deterministas, CI | ≈ 46 h · 3–4 semanas a 12–18 h/semana |

La revisión independiente de los tres está en [`evaluation/`](evaluation/independent-review.md).

## Empieza con el Curso 1

```bash
git clone https://github.com/enrikeyaeldev-eng/courses.git
```

```bash
cd courses/course-1-ai-engineering
```

```bash
dotnet run tools/lab.cs -- doctor
```

Luego sigue [`course-1-ai-engineering/README.es.md`](course-1-ai-engineering/README.es.md).

## Costo

Gratis. Todo corre localmente con modelos locales gratuitos (Ollama). Los únicos pasos de pago
son opcionales, están marcados y traen un estimado de costo: la extensión E3 del Curso 1
(AWS Bedrock, ≈ US$0.05–0.50) y el módulo M9 del Curso 2 (AWS, ≈ US$1–2), que todavía no existe.

> Quédate en la rama `main`. Las ramas `claude/...` son trabajo en progreso y tienen archivos distintos.
