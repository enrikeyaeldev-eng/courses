[English](quiz.md) · **Español**

# Práctica de recuperación

Responde cada pregunta **de memoria, en voz alta o en papel**, antes de abrir la respuesta. Equivocarte primero y luego comprobar es lo que hace que se te quede.

**1. Nombra las dos interfaces centrales de Microsoft.Extensions.AI que usa el curso.**

<details><summary>Respuesta</summary>

IChatClient e IEmbeddingGenerator<string, Embedding<float>>.
</details>

**2. ¿Qué paquete debes usar para Ollama con MEAI a finales de 2026?**

- A) Microsoft.Extensions.AI.Ollama
- B) OllamaSharp
- C) Semantic Kernel

<details><summary>Respuesta</summary>

B) OllamaSharp — Microsoft.Extensions.AI.Ollama está obsoleto y recomienda OllamaSharp.
</details>

**3. En ChatClientBuilder(inner).UseA().UseB().Build(), ¿qué envoltura ve primero la petición?**

- A) A
- B) B
- C) inner

<details><summary>Respuesta</summary>

A) A — El primer Use es el más externo.
</details>

**4. ¿Cómo configuras Gateway:Providers:local:Model con una variable de entorno?**

<details><summary>Respuesta</summary>

Gateway__Providers__local__Model=… (el doble guion bajo reemplaza a ':').
</details>

**5. ¿Por qué Prices es una lista y no un diccionario indexado por id de modelo?**

- A) Las listas son más rápidas
- B) Ids como qwen3:1.7b contienen ':', el separador de rutas de la configuración
- C) JSON no soporta diccionarios

<details><summary>Respuesta</summary>

B) Ids como qwen3:1.7b contienen ':', el separador de rutas de la configuración — La clave se partiría en secciones anidadas.
</details>

**6. ¿Por qué el gateway rechaza mensajes del cliente con rol 'tool'?**

- A) Las herramientas están desactivadas
- B) El cliente podría falsificar resultados de herramientas e inyectar instrucciones
- C) El modelo no entiende ese rol

<details><summary>Respuesta</summary>

B) El cliente podría falsificar resultados de herramientas e inyectar instrucciones — Los resultados de herramientas solo los produce el gateway.
</details>

[Volver al módulo](README.es.md)
