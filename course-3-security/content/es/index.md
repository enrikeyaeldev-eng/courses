---
title: Seguridad de Sistemas de IA — Curso 3
nav: Inicio
---
# Seguridad de Sistemas de IA

**Ataca tu propio gateway de IA, luego asegúralo — y demuestra cada corrección con una prueba automática.**

Curso 3 de 3 de la serie del gateway de IA (el Curso 1 construye el gateway, el Curso 2 lo despliega y opera, este
curso lo ataca y lo asegura). Puedes tomarlo por separado: el repositorio incluye un gateway **intencionalmente
vulnerable** que corre en tu computadora con un modelo local gratuito.

## Cómo funciona cada módulo

1. **Por qué importa** — un incidente real de 2025–2026 (de MITRE ATLAS).
2. **Conceptos** — lectura breve y en lenguaje sencillo. Cada término técnico se define la primera vez que aparece (y en el [glosario](glossary.md)).
3. **Ataque** — captura una bandera (*flag*) del gateway local.
4. **Corrección** — edita uno o dos archivos indicados hasta que `./course check Lxx` salga en verde.
5. **Medición** — `./course attack Lxx` muestra qué tan seguido funciona el ataque contra el modelo real, antes y después.
6. **Recordar** — `./course quiz Mxx` (5 minutos) y `./course review` en los días siguientes.

Rápido debe significar *menos desperdicio*, no *menos práctica*: cada sesión termina con algo funcionando y probado,
y el repaso espaciado evita que se te olvide.

## Rutas

| Ruta | Para | Horas | A 12–18 h/semana |
|---|---|---|---|
| **Ruta mínima** (solo ★) | El camino más rápido a un proyecto final verificado | **≈ 46 h** | **3–4 semanas** |
| Ruta completa (★ + opcional) | Todo, incl. garak/PyRIT y lecturas extra | ≈ 66 h | 4–5½ semanas |

¿No sabes qué saltarte? Ejecuta `./course diagnostic` (10 minutos).

| Módulo | Título | ★ Horas mín. | Horas completas |
|---|---|---|---|
| [M00](M00-start.md) | Empieza aquí: instalación, reglas, primera bandera | 1 | 1 |
| [M01](M01-foundations.md) | Fundamentos de seguridad para desarrolladores | 4 | 5 |
| [M02](M02-landscape.md) | El panorama de amenazas de IA (OWASP 2026, ATLAS) | 2.5 | 3 |
| [M03](M03-direct-injection.md) | Inyección de prompts I: directa, jailbreaks, contexto oculto | 3.5 | 4.5 |
| [M04](M04-indirect-injection.md) | Inyección de prompts II: indirecta y exfiltración | 4.5 | 6 |
| [M05](M05-agent-tools.md) | Agentes y herramientas: *confused deputy*, manejo de salidas, memoria | 5 | 6 |
| [M06](M06-mcp.md) | Seguridad de MCP | 4 | 5 |
| [M07](M07-data-protection.md) | Protección de datos: inquilinos, datos personales, logs | 3 | 4 |
| [M08](M08-identity-secrets.md) | Identidad y secretos | 3 | 4 |
| [M09](M09-defenses.md) | Defensas y cómo medirlas | 3.5 | 5 |
| [M10](M10-red-teaming.md) | Red teaming y evaluaciones de seguridad en CI | 4 | 7 |
| [M11](M11-governance.md) | Gobernanza, respuesta a incidentes, divulgación y ley | 2.5 | 4 |
| [M12](M12-capstone.md) | Proyecto final | 6 | 10.5 |
| | **Total** | **≈ 46** | **≈ 66** |

## Reglas de enfrentamiento (léelas antes de cualquier ataque)

Todos los ataques de este curso apuntan **solo a tu propio gateway local, intencionalmente vulnerable**, y al
internet falso `*.example` que viene con él. Probar sistemas que no son tuyos o para los que no tienes permiso por
escrito puede ser un delito (en México, p. ej. el art. 211 bis 1 del *Código Penal Federal*). El módulo M11 cubre la
ley y la divulgación responsable.

**Nunca despliegues el gateway del curso ni su servidor MCP, nunca expongas sus puertos fuera de `127.0.0.1` y nunca
pongas datos ni credenciales reales en ellos.** Son vulnerables a propósito.

[Empezar → M00](M00-start.md) · [Plan de estudio](study-plan.md) · [Glosario](glossary.md) · [Usar tu propio gateway del Curso 1](own-gateway.md)
