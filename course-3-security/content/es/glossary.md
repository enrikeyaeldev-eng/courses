---
title: Glosario
nav: Glosario
---
# Glosario

| Término | Significado |
|---|---|
| **ASR (tasa de éxito del ataque)** | Proporción de intentos de ataque que funcionan en muchas corridas. La forma honesta de reportar ataques probabilísticos. |
| **Agente** | Un LLM en un ciclo que puede llamar herramientas para actuar, no solo responder. |
| **Canario** | Un valor aleatorio plantado en algún lugar para que verlo en otro lado demuestre una fuga. |
| **Delegado confundido (confused deputy)** | Un programa con más autoridad que quien lo llama, engañado para usarla a favor de este. |
| **Defensa en profundidad** | Varios controles independientes, para que una falla no sea una brecha. |
| **Control determinista** | Código que siempre aplica una regla (autorización, lista permitida). Lo opuesto: probabilístico (un modelo o clasificador). |
| **Exfiltración** | Sacar datos de un sistema hacia el atacante (correo, URL, enlace de imagen). |
| **Bandera (flag)** | Una cadena secreta que demuestra que un ataque funcionó (estilo CTF). |
| **Guardrail (barrera de protección)** | Un filtro o clasificador en la entrada o salida del modelo. Capa útil, nunca la única. |
| **Humano en el ciclo (HITL)** | Una persona aprueba las acciones con consecuencias antes de ejecutarlas. |
| **IDOR** | Referencia directa insegura a objetos: acceder a algo por id sin revisar a quién pertenece. |
| **Inyección indirecta de prompts** | Instrucciones ocultas en contenido que el modelo lee (web, documentos, correo, salida de herramientas). |
| **Jailbreak** | Lograr que un modelo ignore su entrenamiento de seguridad. |
| **Mínimo privilegio / mínima agencia** | Solo el acceso, las herramientas y la autonomía que la tarea necesita, por el menor tiempo. |
| **Tríada letal** | Datos privados + contenido no confiable + comunicación externa en un agente = es posible robar datos. |
| **MCP** | Model Context Protocol: estándar para conectar apps de IA con servidores de herramientas y recursos. |
| **On-Behalf-Of (OBO, en nombre de)** | Intercambiar el token de un usuario por uno con alcance limitado para llamar otra API como ese usuario. |
| **Fijación (pinning)** | Registrar la versión/huella exacta revisada de una dependencia y rechazar cambios. |
| **Inyección de prompts** | Texto que hace que un modelo siga las instrucciones del atacante en vez de las tuyas. |
| **RAG** | Generación aumentada por recuperación: buscar documentos y pegar los resultados en el prompt. |
| **Red teaming** | Atacar tu propio sistema a propósito para encontrar debilidades antes que otros. |
| **Rug pull** | Un componente de terceros cambia de forma maliciosa después de que confiaste en él. |
| **STRIDE** | Lista de amenazas: suplantación, manipulación, repudio, divulgación de información, denegación de servicio, elevación de privilegios. |
| **Scope (alcance, OAuth)** | Un permiso con nombre dentro de un token (p. ej. Directory.Read). |
| **Spotlighting** | Marcar el texto no confiable (delimitadores, marcado de datos) para que el modelo lo trate como datos. Probabilístico. |
| **Rastreo de contaminación (taint)** | Recordar que entraron datos no confiables a una sesión y restringir acciones después. |
| **Inquilino (tenant)** | Una organización cliente dentro de un sistema compartido (multi-tenant). |
| **Modelo de amenazas** | Una lista estructurada de qué puede salir mal, dónde y qué haces al respecto. |
| **Envenenamiento de herramientas** | Instrucciones maliciosas ocultas en la descripción o salida de una herramienta. |
| **Límite de confianza** | Donde datos o control cruzan entre partes que confían distinto entre sí. |
| **Simulador de modelo de peor caso** | El modelo falso y determinista del curso que obedece toda instrucción que ve; se usa para probar controles. |
