[English](quiz.md) · **Español**

# Práctica de recuperación

Responde cada pregunta **de memoria, en voz alta o en papel**, antes de abrir la respuesta. Equivocarte primero y luego comprobar es lo que hace que se te quede.

**1. El proveedor A devuelve HTTP 400. ¿Pasas al proveedor B?**

- A) Sí
- B) No: los errores del cliente fallan en todas partes; solo hay fallback en errores transitorios (sin conexión, 408, 429, 5xx, timeouts)

<details><summary>Respuesta</summary>

B) No: los errores del cliente fallan en todas partes; solo hay fallback en errores transitorios (sin conexión, 408, 429, 5xx, timeouts) — Reintentar solo multiplica el costo.
</details>

**2. ¿Cuándo es seguro el fallback en una respuesta en streaming?**

- A) En cualquier momento
- B) Solo antes de enviar el primer fragmento al cliente
- C) Nunca

<details><summary>Respuesta</summary>

B) Solo antes de enviar el primer fragmento al cliente — Después, el cliente ya vio parte de una respuesta.
</details>

**3. ¿Cómo limita peticiones un token bucket?**

<details><summary>Respuesta</summary>

Tiene N fichas (tamaño de ráfaga); cada petición toma una; se rellenan a ritmo constante (el límite promedio). Vacío → 429 con Retry-After.
</details>

**4. ¿Cuatro reglas para guardar en caché una respuesta aquí?**

<details><summary>Respuesta</summary>

Temperatura exactamente 0, sin herramientas, mensajes solo de texto y sin bandera de exclusión. Además: clave por cliente.
</details>

**5. Dos clientes hacen la misma pregunta con temperatura 0. ¿Puede el cliente B recibir la respuesta en caché de A?**

- A) Sí, ahorra dinero
- B) No, la caché está separada por cliente para evitar fugas

<details><summary>Respuesta</summary>

B) No, la caché está separada por cliente para evitar fugas — Las cachés compartidas entre clientes filtran datos.
</details>

[Volver al módulo](README.es.md)
