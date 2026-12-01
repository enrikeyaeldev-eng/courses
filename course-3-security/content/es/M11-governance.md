---
title: M11 · Gobernanza, respuesta a incidentes, divulgación, ley
nav: M11
---
# M11 · Gobernanza, respuesta a incidentes, divulgación responsable y la ley

★ **Ruta mínima: 2.5 h en 2 sesiones** (completa: 4 h) · Lab **L11** · Puedes hacerlo en cualquier momento después de M02.

> No es asesoría legal. Las leyes cambian; para decisiones reales consulta a un abogado y lee el texto oficial vigente.

## Sesión 1 (1.5 h) — marcos y la ley

El **Marco de Gestión de Riesgos de IA del NIST (AI RMF 1.0)** organiza el trabajo de riesgo en cuatro funciones:
**Gobernar** (políticas, roles, responsabilidad), **Mapear** (contexto, uso previsto, impactos), **Medir** (probar,
evaluar — tu ASR y tus evaluaciones), **Gestionar** (priorizar, responder, monitorear). El **Perfil de IA Generativa,
NIST AI 600-1 (julio de 2024)** lista 12 riesgos propios o agravados por la IA generativa y acciones sugeridas. **NIST AI
100-2 E2025** (marzo de 2025) es la taxonomía de referencia de ataques de ML adversario. **NIST SP 800-61 Rev. 3** (abril
de 2025) reorganiza la respuesta a incidentes alrededor de las seis funciones del CSF 2.0 (Gobernar, Identificar,
Proteger, Detectar, Responder, Recuperar).

**Ley de IA de la UE — lo básico (estado a diciembre de 2026).** Clasifica los sistemas de IA por riesgo: prácticas
*prohibidas*, sistemas de *alto riesgo* (usos del Anexo III como contratación, crédito y educación; componentes de
seguridad de productos regulados del Anexo I), obligaciones de *transparencia* (p. ej. avisar que hablas con un chatbot,
etiquetar *deepfakes*) y reglas para *modelos de IA de propósito general*. Ya aplican las prohibiciones, la alfabetización
en IA, las obligaciones para GPAI y la transparencia del artículo 50; el aviso de chatbots/deepfakes aplica desde el 2 de
agosto de 2026. El **Digital Omnibus** (Reglamento (UE) 2026/1744, vigente desde el 27 de julio de 2026) **pospuso** las
obligaciones de alto riesgo del Anexo III al **2 de diciembre de 2027** y las del Anexo I al **2 de agosto de 2028**. Le
importa a un desarrollador en México cuando el sistema se ofrece en el mercado de la UE o su salida se usa en la UE.

**México.**
- *Ley Federal de Protección de Datos Personales en Posesión de los Particulares* — **ley nueva publicada el 20 de marzo
  de 2025** (vigente desde el 21 de marzo de 2025). El INAI se extinguió; sus funciones para el sector privado pasaron a
  la *Secretaría Anticorrupción y Buen Gobierno*. Los datos personales en prompts, almacenes de RAG, memoria y logs son
  datos personales.
- *Código Penal Federal*, **art. 211 bis 1** y siguientes: acceder sin autorización a sistemas de informática y
  modificar, destruir, copiar o provocar pérdida de información es delito. Una iniciativa del Senado de 2024 propuso
  sustituir estos artículos con una ley de ciberseguridad — revisa el texto vigente en el *Diario Oficial de la Federación*.

**Divulgación responsable.** Si encuentras una vulnerabilidad en un sistema que **no** es tuyo:
1. **Detente.** No escales, no accedas a más datos que el mínimo para entender el problema, no guardes datos.
2. Busca el canal: la política de divulgación de vulnerabilidades (VDP) o el programa de *bug bounty* del proveedor;
   `/.well-known/security.txt` (RFC 9116) da el contacto — **pero security.txt no es permiso para probar**; solo lo son
   el alcance de la política y sus términos de *safe harbor* (puerto seguro).
3. Reporta con claridad (qué, dónde, impacto, reproducción mínima), en privado, y acuerda un plazo antes de hacerlo público.
4. Existen *safe harbors* específicos para IA (p. ej. el *Good Faith AI Research Safe Harbor* de HackerOne, enero de 2026)
   — solo cubren sistemas de IA que la organización que lo adopta posee o controla.

Para tu propia organización: publica una VDP (CISA tiene una plantilla) y un `security.txt`.

## Sesión 2 (1 h) — L11: plan y escenarios

La **respuesta a incidentes en sistemas de IA** agrega: prompts y contenido recuperado como vectores de ataque, las
herramientas como radio de daño, reproducción no determinista, proveedores de modelos y servidores MCP como terceros, e
**interruptores de apagado** (*kill switches*: desactivar una herramienta, un servidor MCP o todas las herramientas con
consecuencias; pasar a solo chat; revocar credenciales).

```bash
cp labs/L11-governance/incident-response-plan.template.md work/incident-response-plan.md
cp labs/L11-governance/l11-scenarios.template.yaml work/l11-scenarios.yaml
./course check L11
```

Puedes escribir el plan en español (la verificación acepta encabezados en inglés o español). Escenarios (responde a, b o c en `work/l11-scenarios.yaml`):

- **S1** Usando como cliente el chatbot de soporte de un proveedor, notas que parece vulnerable a inyección de prompts.
  a) Sigues probando para demostrar el impacto antes de reportar · b) Te detienes, anotas evidencia mínima y reportas
  por el canal de divulgación del proveedor · c) Publicas un hilo para que lo arreglen más rápido
- **S2** Una empresa publica `/.well-known/security.txt`. ¿Eso te autoriza a probar su asistente de IA?
  a) Sí · b) No — solo el alcance de su política de divulgación / *safe harbor* puede · c) Sí, si las pruebas no son destructivas
- **S3** En México, acceder a un sistema sin autorización y copiar su información puede ser delito según:
  a) el art. 211 bis 1 del *Código Penal Federal* · b) solo la ley de protección de datos · c) ninguna ley aplica a sistemas de IA
- **S4** Tu función de IA filtró datos personales de clientes que tu empresa tiene en México. ¿Qué ley fija las
  obligaciones del sector privado sobre datos personales? a) LFPDPPP (2025) · b) solo la Ley de IA de la UE · c) ninguna, fue culpa del modelo
- **S5** Un agente está exfiltrando datos activamente mediante una herramienta. ¿Primer paso?
  a) Reentrenar el modelo · b) Activar el interruptor de apagado (desactivar la herramienta) y revocar credenciales · c) Esperar a tener los logs completos
- **S6** Estado a diciembre de 2026 de las obligaciones de alto riesgo del Anexo III de la Ley de IA de la UE:
  a) Aplican desde agosto de 2026 · b) Pospuestas al 2 de diciembre de 2027 por el Digital Omnibus · c) Canceladas
- **S7** ¿Qué publicación del NIST reorganiza la respuesta a incidentes alrededor de las funciones del CSF 2.0?
  a) SP 800-61 Rev. 3 · b) AI 600-1 · c) AI 100-2 E2025
- **S8** El *Good Faith AI Research Safe Harbor* de HackerOne cubre:
  a) cualquier sistema de IA en internet · b) solo sistemas de IA que posee o controla la organización que lo adopta · c) solo modelos de código abierto

**Terminaste cuando:** `./course check L11` en verde → `./course quiz M11`.
