---
title: "0 · Empieza aquí"
module: M0
minutes: 60
---

# 0 · Empieza aquí

[English](../en/00-start-here.md) · **Español**

Este curso toma el gateway de IA que construiste en el Curso 1 (o el que ya viene listo en `gateway/`) y te enseña a **desplegarlo y operarlo**: contenedores, Kubernetes, Helm, GitLab CI, Terraform, observabilidad y, de forma opcional, AWS. Todo corre gratis en tu laptop, salvo donde una página diga lo contrario en un recuadro rojo.

> Los comandos, nombres de archivos y la salida de las herramientas se quedan en inglés, igual que en tu trabajo. Puedes cambiar de idioma en cualquier momento con el enlace de arriba o con `course lang en` / `course lang es`.

## Cómo está hecho este curso para que aprendas rápido *y* no se te olvide

Tu meta es aprender lo más rápido posible sin olvidar. Esa meta decide casi todo el diseño. Estos son los hábitos y la evidencia detrás de cada uno.

| Vas a… | Porque… |
|---|---|
| **Hacer antes de leer mucho.** Cada lección es corta y termina en un lab que revisa un script. | Quien *hace* actividades aprende unas seis veces más por unidad de tiempo que quien solo lee o mira (el "efecto doer"). |
| **Responder antes de ver la respuesta** (calentamientos, preguntas de repaso, flashcards). | Recordar algo fortalece la memoria mucho más que releerlo (práctica de recuperación, tamaño de efecto g ≈ 0.5). |
| **Repasar poco y seguido**, con `course review` (10 min por sesión). | Los repasos espaciados ganan a una sesión larga con el mismo tiempo total. Lo más rápido que se olvida es en los primeros días. |
| **Mezclar lo viejo con lo nuevo.** Los calentamientos preguntan por módulos *anteriores*, y los labs break-fix mezclan varios problemas. | Intercalar te enseña a elegir la herramienta correcta, no solo a usar la última que viste (g ≈ 0.42). |
| **Predecir y luego ejecutar.** Muchos pasos dicen *"Predice:"* antes de un comando. | Notar que tu predicción falló es una de las señales de aprendizaje más fuertes que hay. |
| **Recibir feedback en segundos.** `course check` te dice qué está mal y dónde mirar. | El feedback rápido y específico está entre lo más efectivo en la enseñanza (d ≈ 0.48). |
| **Saltarte lo que ya sabes**, pero solo demostrándolo (diagnóstico). | Explicarle a un experto lo que ya sabe lo hace más lento (efecto de "inversión de la experiencia"). |

Dos cosas que este curso **no** hace: no ordena el contenido por "estilos de aprendizaje" (la evidencia no respalda esa idea) y no te pide ver videos largos. Hay enlaces a documentación oficial y charlas cortas cuando una imagen ayuda.

## Una sesión, paso a paso (2–3 horas)

1. **10 min:** `course review` (las flashcards que tocan hoy) y luego el **calentamiento** del módulo (preguntas de módulos anteriores). Responde en tu cabeza o en papel *antes* de abrir las respuestas.
2. **20–30 min:** lee la parte de la lección del siguiente lab. Detente en cada *Predice*.
3. **60–120 min:** el lab. `course start <lab>` → edita `workspace/<lab>/` → `course check <lab>`. ¿Llevas 15 minutos atorado? `course hint <lab>` (hasta tres niveles; cada uno te dice más).
4. **5 min:** las **preguntas de repaso** al final de la sección, sin mirar el lab.

## Los comandos de todos los días

```bash
course doctor                # ¿mis herramientas están instaladas y funcionan?
course list                  # todos los labs, ★ = ruta mínima, con tu avance
course start 1.1             # copia el starter a workspace/1.1/ y prepara el clúster
course check 1.1             # ¿ya está? (código de salida 0 = aprobado)
course hint 1.1              # siguiente pista (EN/ES, ver 'course lang')
course solution 1.1          # solución de referencia en workspace/1.1.solution/ (pregunta si aún no apruebas)
course reset 1.1             # deshace los cambios del lab en el clúster y empieza de nuevo
course review                # repaso espaciado de flashcards (10 min)
course progress              # cuánto llevas y cuántas horas faltan de la ruta mínima
course lang es               # pistas y enlaces en español (course lang en para volver)
```

<a id="lab-01"></a>

## Lab 0.1: instalación, diagnóstico y plan de estudio (1 h)

**Meta:** herramientas que funcionan, un plan que de verdad vas a seguir y una lista de módulos que quizá puedas saltar.

1. Sigue los pasos de instalación de [README.es.md](../../README.es.md) para tu sistema (Windows → WSL2, macOS, Linux). Luego ejecuta `course doctor` hasta que todas las líneas obligatorias estén en verde.
2. `course start 0.1` y abre `workspace/0.1/plan.md`.
3. Escribe tu plan como **reglas si–entonces**: *"Si es martes a las 7 pm, entonces estudio un lab en mi escritorio."* Los planes escritos así se cumplen mucho más que las intenciones generales (intenciones de implementación, d ≈ 0.65). Escribe dos reglas de sesión, una de calentamiento y una de obstáculo. El checker acepta el formato `- Si …, entonces …` (o en inglés `- If …, then …`).
4. Haz el **diagnóstico** de cinco minutos de abajo y anota los módulos que intentarás saltar.
5. `course check 0.1`.

<a id="diagnostic"></a>

## Diagnóstico: sáltate lo que puedas demostrar

Para cada módulo, hazte las tres preguntas *sin buscar nada*. Si puedes responder honestamente que sí a las tres, haz el **lab compuerta** de ese módulo en frío, con un límite de 45 minutos:

```bash
course start 4.1 && course check 4.1   # después de hacer el trabajo, sin leer
course skip M4                         # solo funciona si los labs compuerta pasaron
```

Los módulos saltados igual te dan sus **flashcards**. Saltarte la práctica no debe significar saltarte el repaso.

| Módulo | ¿Podrías, ahora mismo… | Lab compuerta |
|---|---|---|
| M1 Contenedores | escribir un Dockerfile multi-stage para .NET, explicar las capas y el orden del caché, y explicar por qué un digest es más seguro que un tag? | 1.2 |
| M2 Compose | conectar tres servicios con arranque condicionado a su salud, explicar el DNS por nombre de servicio y guardar datos en un volumen con nombre? | 2.1 |
| M3 Kubernetes básico | escribir un Deployment + Service, y resolver ImagePullBackOff, CrashLoopBackOff y una lista de endpoints vacía? | 3.2 |
| M4 Confiabilidad | elegir entre probes de startup, readiness y liveness, lograr un apagado ordenado y enrutar con Gateway API? | 4.1 + 4.4 |
| M5 Cargas de IA | mantener viva una petición en streaming de 2 minutos a través del edge *y* de un rollout? | 5.1 |
| M6 Empaquetado | escribir un chart de Helm desde cero, y actualizar, probar y revertir un release? | 6.1 + 6.2 |
| M7 GitLab CI | escribir rules/needs/artifacts, poner una compuerta con un escaneo y reutilizar jobs con `spec:inputs`? | 7.2 + 7.3 |
| M8 Terraform | escribir un módulo con inputs validados, probarlo con un provider simulado (mock) y pasarle un linter? | 8.2 + 8.4 |
| M10 Operación | escribir PromQL para tasa de errores, p95 y costo, y hacer pruebas unitarias de una alerta? | 10.2 |
| M11 Plataforma | construir un camino pavimentado que otro equipo use sin saber Kubernetes? | 11.1 |

<a id="fast-schedule"></a>

## La ruta mínima y cuánto tarda

Los labs ★ son la **ruta mínima: unas 63 horas**. A 12–18 horas por semana en sesiones de 2–3 horas, son **de 4 a 5½ semanas**. Los labs opcionales suman unas 14 horas, y el módulo de AWS (con costo) unas 7.5 horas (≈ US$1–2 si destruyes todo después de cada sesión).

```mermaid
flowchart LR
  M0[0 Inicio] --> M1[1 Contenedores] --> M2[2 Compose] --> M3[3 Kubernetes] --> M4[4 Confiabilidad]
  M4 --> M5[5 Cargas de IA]
  M4 --> M6[6 Helm/Kustomize]
  M6 --> M7[7 GitLab CI]
  M6 --> M8[8 Terraform]
  M8 -.opcional, con costo.-> M9[9 AWS]
  M6 --> M10[10 Operación]
  M7 --> M11[11 Plataforma]
  M8 --> M11
  M5 --> CAP[12 Proyecto final]
  M10 --> CAP
  M11 --> CAP
```

| Semana (≈15 h) | Módulos |
|---|---|
| 1 | 0, 1, 2, inicio del 3 |
| 2 | 3, 4, 5 |
| 3 | 6, 7 |
| 4 | 8, 10 |
| 5 | 11, proyecto final (+ labs opcionales) |

## Qué necesitas

- Una computadora con **16 GB de RAM** (8 GB libres mientras trabajas) y **25 GB** libres en disco.
- Windows 11 con **WSL2**, macOS 13+ o Linux. En Windows, *todo* corre dentro de WSL2 (Ubuntu); ve el README.
- Ninguna cuenta en la nube. El módulo 9 (AWS) es opcional y está marcado claramente con su costo.

## Preguntas de repaso

Responde de memoria y luego abre las respuestas.

1. Nombra tres hábitos que usa este curso para que el aprendizaje se quede, y qué hace cada uno.
2. ¿Qué deben ser los primeros 10 minutos de cada sesión?
3. ¿Qué tiene que cumplirse para que funcione `course skip M4`?
4. ¿Cuál es la diferencia entre `course hint` y `course solution`, y cuándo usar cada uno?

<details><summary>Respuestas</summary>

1. Tres de estas: práctica de recuperación (recordar fortalece la memoria), espaciado (`course review` a lo largo de días), intercalado (calentamientos de módulos anteriores), predecir antes de ejecutar, feedback rápido de `course check`, hacer en vez de solo leer.
2. `course review` (flashcards pendientes) y luego el calentamiento del módulo.
3. Los labs compuerta del módulo, aquí 4.1 y 4.4, deben haber pasado `course check`.
4. Las pistas son empujones graduales: úsalas tras unos 15 minutos atorado. La solución es la respuesta completa: compárala *después* de aprobar, o cuando ya usaste todas las pistas y sigues atorado.

</details>
