## Pista 1 — Empieza por el flujo de datos, no por las amenazas

Lista cada flecha en GatewayHost.cs y AgentRunner.cs: cliente→API, API→modelo, modelo→herramientas, herramientas→API de directorio, web→contexto, RAG→contexto, servidor MCP↔agente. Cada flecha que cruza de menos a más confianza es un límite de confianza.

## Pista 2 — Una amenaza por letra por límite

Recorre STRIDE en cada límite. Si te atoras en R (repudio): ¿puedes probar qué usuario causó qué llamada a herramienta? En D: ¿qué impide que un usuario gaste todos los tokens?

## Pista 3 — Mapeo

Usa LLM01:2026 para inyecciones, LLM02:2026 para fugas, LLM03:2026 para agencia excesiva, ASI03 para identidad/privilegios, ASI04 para cadena de suministro de MCP, ASI06 para memoria. Compara con labs/L01-threat-model/solution/threat-model.yaml solo cuando tu verificación esté en verde.
