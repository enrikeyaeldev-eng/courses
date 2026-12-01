# Extensión E1 — Agentes y workflows de varios pasos con Microsoft Agent Framework

[English](README.md) · **Español**

**Tiempo:** ~6 h · **Requisito:** Módulo 04 · **Paso:** E1 (`dotnet run tools/lab.cs -- check E1`)

## Por qué (y por qué es una extensión)

La ruta principal ya enseñó el bucle de agente (Módulo 04). Esta extensión muestra el framework que Microsoft recomienda ahora para agentes en .NET y los **patrones de workflow** que más se usan en producción. Es opcional porque el framework cambia rápido: 1.0 en abril de 2026, 1.28 en diciembre.

## ¿Sigue siendo Microsoft Agent Framework la opción correcta (finales de 2026)?

Sí, para .NET:

- **Estado:** GA desde abril de 2026 (1.28.0 en NuGet al 2026-12-01). Microsoft lo presenta como el sucesor de **Semantic Kernel** y **AutoGen**, que ahora están en modo mantenimiento (solo correcciones de bugs y de seguridad).
- **Construido sobre `IChatClient`:** todos los proveedores y el middleware de la ruta principal funcionan sin cambios. Basta con `chatClient.AsAIAgent(instructions, name)`.
- **Interoperable:** herramientas MCP nativas y el protocolo A2A (agente a agente).
- **Alternativas:** MEAI con `UseFunctionInvocation()` (suficiente para un solo agente con herramientas, que es lo que hace el gateway); Semantic Kernel (solo para código existente); frameworks centrados en Python (LangGraph, etc.) si tu equipo trabaja en Python.

## Conceptos: primero workflows

El catálogo de patrones de Anthropic (*Building effective agents*), del más simple al más complejo:

| Patrón | Qué es | Ejemplo en un gateway |
|---|---|---|
| Encadenar prompts | La salida del paso 1 es la entrada del paso 2, con verificaciones en medio | esquema → borrador |
| Ruteo | Clasificar y enviar a un prompt o modelo especializado | clasificación → bot de facturación vs bot técnico |
| Paralelización | Correr llamadas independientes a la vez y unir los resultados | traducir 5 documentos |
| Orquestador-trabajadores | Una llamada planea subtareas y los trabajadores las hacen | reporte de investigación |
| **Evaluador-optimizador** | Una llamada escribe y otra critica; se repite hasta que está bien | este lab |
| Agente autónomo | El modelo decide los pasos (el bucle del Módulo 04) | agentes de código |

Usa el patrón más simple que funcione. Cada escalón cuesta previsibilidad, latencia y dinero.

```mermaid
flowchart LR
  T[Tema] --> P[agente planner] --> W[agente writer] --> R{agente reviewer}
  R -- APPROVED --> Done[Resumen]
  R -- comentarios, ronda < máx --> W
  R -- ronda = máx --> Best[Último borrador, no aprobado]
```

## Lab

`capstone/src/AiGateway/Agents/BriefingWorkflow.cs`: tres agentes y un bucle evaluador-optimizador con límite. Las pruebas usan un modelo falso que responde según qué agente le pregunta.

```bash
dotnet run tools/lab.cs -- check E1
curl -s localhost:5080/v1/agents/briefing -H "Authorization: Bearer dev-key-change-me" -H "Content-Type: application/json" -d '{"topic":"How the gateway handles rate limits"}'
```

En vivo, un modelo de 1.7B es un revisor indulgente (suele aprobar en la ronda 1). Prueba `qwen3:8b` como revisor y compara. Ese es el punto débil del evaluador-optimizador: solo es tan bueno como su evaluador.

## Para profundizar

- Documentación de Agent Framework: https://learn.microsoft.com/agent-framework/
- Workflows (orquestación con grafos, checkpoints, humano en el ciclo) en la misma documentación: el siguiente paso después de este lab.
