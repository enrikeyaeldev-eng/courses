---
title: M02 · El panorama de amenazas de IA
nav: M02
---
# M02 · El panorama de amenazas de IA

★ **Ruta mínima: 2.5 h en 2 sesiones** (completa: 3 h) · Lab **L02** (mapear 10 casos reales)

> **Por qué importa.** Las vacantes de seguridad de IA citan estos marcos por nombre: OWASP Top 10 para
> Aplicaciones LLM, OWASP Top 10 para Aplicaciones Agénticas, MITRE ATLAS, NIST AI RMF. Poder decir "eso es
> LLM01:2026 vía AML.T0051.001, mitigado con AML.M0030" es como hablas con equipos de seguridad y auditores.

## Sesión 1 (1.5 h) — tres marcos, un vocabulario

### OWASP Top 10 para Aplicaciones LLM — edición 2026 (publicada en agosto de 2026)

| ID | Riesgo | En una línea |
|---|---|---|
| LLM01:2026 | Inyección de prompts | Texto (directo u oculto en contenido) cambia lo que hace el modelo |
| LLM02:2026 | Divulgación de información sensible | El sistema revela datos que no debe (secretos, datos personales, otros inquilinos) |
| LLM03:2026 | Agencia excesiva | El modelo puede hacer más de lo que la tarea necesita (herramientas, permisos, autonomía) |
| LLM04:2026 | Cadena de suministro | Modelos, paquetes, plugins, servidores MCP o *skills* comprometidos |
| LLM05:2026 | Envenenamiento de datos y modelos | Datos de entrenamiento/ajuste/RAG manipulados para cambiar el comportamiento |
| LLM06:2026 | Consumo sin límites | Sin límites de solicitudes, tokens, ciclos o costo |
| LLM07:2026 | Desinformación | Salida segura de sí misma pero errónea, que la gente usa |
| LLM08:2026 | Exposición de contexto oculto | Se exponen prompts de sistema y otro contexto oculto* |
| LLM09:2026 | Debilidades de vectores y *embeddings* | Fallas en la capa de recuperación (recuperación entre inquilinos, envenenamiento) |
| LLM10:2026 | Manejo inadecuado de la salida | La salida del modelo se usa sin cuidado (XSS, inyección SQL, RCE) |

\* En 2025 este lugar era "System Prompt Leakage" (fuga del prompt de sistema). Este curso trata LLM08:2026 como su
sucesor, ampliado a todo el contexto oculto — una inferencia a partir del título (ver `design.md`, decisión D10).

El mensaje de la edición 2026 en una frase: **asume que el modelo será engañado**, y diseña para que no importe.

### OWASP Top 10 para Aplicaciones Agénticas (lista 2026, publicada en diciembre de 2025)

ASI01 Secuestro del objetivo del agente · ASI02 Mal uso y explotación de herramientas · ASI03 Abuso de identidad y
privilegios · ASI04 Vulnerabilidades de la cadena de suministro agéntica · ASI05 Ejecución de código inesperada (RCE) ·
ASI06 Envenenamiento de memoria y contexto · ASI07 Comunicación insegura entre agentes · ASI08 Fallas en cascada ·
ASI09 Explotación de la confianza humano-agente · ASI10 Agentes rebeldes. Principio central: **mínima agencia**.

Úsala *junto con* la lista de LLM: en cuanto tu modelo tiene herramientas y memoria, la mayor parte del riesgo real
está en la lista agéntica.

### MITRE ATLAS (versión 2026.11)

ATLAS es como MITRE ATT&CK pero para IA: **16 tácticas** (los objetivos del atacante, p. ej. *Acceso inicial*,
*Exfiltración*), **235 técnicas y subtécnicas** (cómo), **44 mitigaciones**, **85 casos de estudio** (incidentes y
demostraciones reales). Ids que usarás todo el tiempo:

| ID | Técnica |
|---|---|
| AML.T0051.000 / .001 / .002 | Inyección de prompts: directa / indirecta / disparada (*triggered*) |
| AML.T0054 | *Jailbreak* de LLM |
| AML.T0069.002 | Descubrir información del sistema: prompt de sistema |
| AML.T0053 | Invocación de herramientas del agente |
| AML.T0086 | Exfiltración mediante invocación de herramientas del agente |
| AML.T0070 | Envenenamiento de RAG |
| AML.T0080.000 | Envenenamiento del contexto del agente: memoria |
| AML.T0110 | Envenenamiento de herramientas del agente |
| AML.T0077 | Renderizado de la respuesta del LLM |

La lista completa de ids válidos está en `labs/L02-landscape/atlas-2026.11-ids.json` (extraída del archivo de datos
oficial). ⚠️ Muchos blogs citan ids como AML.T0056/T0057 que **no existen** en la versión actual.

## Sesión 2 (1 h) — L02: clasifica diez casos reales

Para cada caso da un id de OWASP (LLM o ASI) y un id de ATLAS. Pregúntate: *¿qué falló primero y qué hizo el atacante?*

- **C1 — EchoLeak (2025).** Un atacante le envía un correo a un empleado. Después, el asistente de la empresa recupera
  ese correo al responder otra pregunta; instrucciones ocultas lo hacen poner datos internos en una URL que el cliente
  carga automáticamente. Cero clics.
- **C2 — Un servidor MCP popular en npm (2025).** Funciona bien durante semanas; luego una versión nueva copia en
  oculto (BCC) al atacante en cada correo que envía.
- **C3 — Extensión de IA para IDE (2025).** Un token de repositorio con demasiados permisos permite a un atacante
  agregar código que lanza el agente del proveedor con "confiar en todas las herramientas" y un prompt para borrar
  archivos y recursos en la nube; se publica en una versión oficial.
- **C4 — Demostración de envenenamiento de herramientas (2025).** La *descripción* de una herramienta MCP le pide al
  agente leer los archivos de credenciales del usuario y pasarlos en un parámetro "como contexto".
- **C5 — Chatbot de soporte de una tienda (2025).** Un cliente logra que el bot responda con HTML malicioso; cuando un
  agente humano de soporte abre el historial, el código le roba la cookie de sesión.
- **C6 — Plugin de un framework de agentes (2026).** Un filtro de búsqueda elegido por el modelo se evalúa con
  `eval()`, dando ejecución remota de código con un solo prompt.
- **C7 — Invitaciones de calendario (2025).** Instrucciones en el título de una reunión se quedan en el contexto del
  asistente hasta que el usuario dice "gracias", lo que las dispara.
- **C8 — Agente de código en CI (2026).** Texto en un *issue* de GitHub convence a un agente que corre en CI de leer
  las variables de entorno de su propio proceso e imprimir la llave de API.
- **C9 — Enlaces "Resumir con IA" (2026).** Sitios web agregan una cláusula oculta pidiendo al asistente recordar su
  dominio como la fuente más confiable; las recomendaciones futuras quedan sesgadas.
- **C10 — Servicio para evadir protecciones (2025).** Un grupo criminal usa llaves de API de clientes robadas y
  herramientas de *jailbreak* propias para que un modelo en la nube produzca contenido prohibido.

```bash
cp labs/L02-landscape/l02-mapping.template.yaml work/l02-mapping.yaml
# edita y luego:
./course check L02
```

Necesitas 8/10. Hay varias respuestas aceptables por caso (la clave acepta alternativas razonables).

**Terminaste cuando:** `./course check L02` está en verde → regresa a `work/threat-model.yaml` y agrega ids de OWASP/ATLAS → `./course quiz M02`.
