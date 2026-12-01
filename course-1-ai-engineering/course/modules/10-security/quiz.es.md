[English](quiz.md) · **Español**

# Práctica de recuperación

Responde cada pregunta **de memoria, en voz alta o en papel**, antes de abrir la respuesta. Equivocarte primero y luego comprobar es lo que hace que se te quede.

**1. ¿Inyección de prompt directa vs indirecta?**

<details><summary>Respuesta</summary>

Directa: el usuario escribe el ataque. Indirecta: el ataque se esconde en contenido que el modelo lee (páginas web, documentos, resultados de herramientas o MCP).
</details>

**2. ¿Las tres patas del "lethal trifecta"?**

<details><summary>Respuesta</summary>

Acceso a datos privados, exposición a contenido no confiable y capacidad de comunicarse hacia afuera. Quita una pata.
</details>

**3. ¿Puede un filtro de regex o un clasificador detener la inyección de prompt de forma fiable?**

- A) Sí
- B) No: la defensa tiene que ser de arquitectura (mínimo privilegio, sin trifecta, aprobación humana, salida no confiable)

<details><summary>Respuesta</summary>

B) No: la defensa tiene que ser de arquitectura (mínimo privilegio, sin trifecta, aprobación humana, salida no confiable)
</details>

**4. ¿Por qué validar con Luhn antes de ocultar números de tarjeta?**

- A) Velocidad
- B) Para no ocultar números de pedido o IDs que no son tarjetas
- C) PCI lo exige

<details><summary>Respuesta</summary>

B) Para no ocultar números de pedido o IDs que no son tarjetas
</details>

**5. ¿Qué ocupa el #1 y el #2 del OWASP Top 10 para aplicaciones LLM (edición 2026)?**

<details><summary>Respuesta</summary>

Prompt Injection y después Sensitive Information Disclosure.
</details>

**6. Un asistente lee la bandeja del usuario y puede hacer peticiones HTTP. ¿Arreglo más seguro?**

- A) Mejor system prompt
- B) Filtro de regex sobre los correos
- C) Quitar la capacidad de comunicarse hacia afuera (o exigir aprobación humana)

<details><summary>Respuesta</summary>

C) Quitar la capacidad de comunicarse hacia afuera (o exigir aprobación humana) — Corta una pata del trifecta.
</details>

[Volver al módulo](README.es.md)
