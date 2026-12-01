# Módulo 08 — RAG: chunking, embeddings, búsqueda vectorial y citas

[English](README.md) · **Español**

**Tiempo:** ~7 h (tres sesiones) · **Pasos:** 08.1 chunker (≈2.5 h) · 08.2 índice vectorial (≈1.5 h) · 08.3 servicio RAG con citas (≈2.5 h)

## Calentamiento

1. ¿En qué punto del pipeline se registra el uso y por qué ahí? 2. ¿Qué controla `EnableSensitiveData` y cuál es su valor seguro por defecto? 3. *Intercalada:* el modelo debe responder con el manual de políticas de tu empresa (200 páginas). ¿Ventana de contexto más grande, fine-tuning o recuperación? ¿Por qué?

## Por qué importa

Los modelos no conocen los documentos de tu empresa, e inventan respuestas con mucha seguridad. **RAG (Retrieval-Augmented Generation, generación aumentada con recuperación)** encuentra los pasajes relevantes y los pone en el prompt, así el modelo responde con *tu* texto y lo **cita**. RAG aparece en entre una cuarta parte y dos quintas partes de las ofertas de AI engineer (las fuentes no coinciden; [investigación §4](../../../research/report.md#4-what-employers-ask-for)), y las mismas ideas de recuperación impulsan búsqueda, bots de soporte y la memoria de los agentes.

## Predice primero

Generas embeddings de "rate limit exceeded" y de "too many requests per minute". ¿Quedarán sus vectores más cerca entre sí que de "chocolate cake recipe", aunque no comparten palabras? (Córrelo con la prueba en vivo de este módulo.)

## Conceptos

```mermaid
flowchart LR
  subgraph Indexing [Indexado - una vez]
    D[Documentos Markdown] --> C[Chunker] --> E1[Modelo de embeddings] --> V[(Índice vectorial)]
  end
  subgraph Query [Por pregunta]
    Q[Pregunta] --> E2[Modelo de embeddings] --> S[Búsqueda top-k]
    V --> S
    S --> P[Prompt: fuentes numeradas + pregunta]
    P --> M[Modelo de chat] --> A[Respuesta con citas 1 2]
    A --> CV[Verificación de citas]
  end
```

### Embeddings

Un **embedding** es un vector (por ejemplo 384 números con `all-minilm`, 768 o más con modelos grandes) que representa significado: textos parecidos producen vectores que apuntan en direcciones parecidas. La **similitud coseno** (producto punto dividido entre las longitudes) mide esa dirección de −1 a 1. Los modelos de embeddings son pequeños, baratos y rápidos comparados con los de chat. En MEAI son un `IEmbeddingGenerator<string, Embedding<float>>`.

### Chunking

Se generan embeddings de **chunks** (fragmentos), no de documentos completos: un vector no puede representar 20 páginas, y solo quieres poner en el prompt la parte relevante. Un buen chunk trata de una sola cosa.

- Divide primero por **estructura** (encabezados Markdown) y luego por tamaño.
- Guarda la **ruta de encabezados** con cada chunk ("Policy > Rate limits"). Da contexto al embedding y hace legibles las citas.
- **Solapa** un poco las ventanas vecinas, así una oración cortada en el límite aparece completa en algún chunk.
- Tamaños típicos: 200–1,000 tokens. Mídelo con tus evals en vez de confiar en una regla.

### Búsqueda vectorial

Nuestro índice es una lista recorrida por fuerza bruta: está bien hasta decenas de miles de chunks. Para más, usa una base de datos vectorial con índice de vecinos aproximados (HNSW y similares) a través de **`Microsoft.Extensions.VectorData`** (abstracciones GA; conectores para Qdrant, PostgreSQL/pgvector, Azure AI Search, Cosmos DB, Redis…). Muchos sistemas en producción usan **búsqueda híbrida**: similitud vectorial más puntuación por palabras clave (BM25), porque los términos exactos (códigos de error, nombres de producto, "CURP") son donde los embeddings fallan más.

### Respuestas fundamentadas y citas

- Numera las fuentes en el prompt y exige citas `[n]`.
- Di qué responder cuando las fuentes no tienen la respuesta, y **no llames al modelo si la búsqueda no encuentra nada**.
- **Verifica las citas en código**: citar `[7]` cuando enviaste 4 fuentes es una alucinación que detectas gratis.
- El texto recuperado **no es confiable** (cualquiera que pueda editar un documento puede inyectar instrucciones). Va dentro de etiquetas `<untrusted_content>`. Ver `Security/InjectionScreen.cs` → `UntrustedContent.Wrap`, el ejemplo resuelto de este módulo.

## Lab

- **08.1** `Rag/MarkdownChunker.cs`: encabezados → secciones → ventanas solapadas que cortan en espacios.
- **08.2** `Rag/VectorIndex.cs`: similitud coseno a mano (una prueba la compara con la versión SIMD de la librería), luego búsqueda top-k.
- **08.3** `Rag/RagService.cs`: recuperar, armar el prompt numerado, llamar y validar las citas.

```bash
dotnet run tools/lab.cs -- check 08
```

Las pruebas usan `HashingEmbeddingGenerator`, un generador de embeddings falso de "bolsa de palabras": determinista y sin conexión. Los embeddings reales entienden sinónimos; el falso solo detecta palabras compartidas. Por eso existe la prueba en vivo.

### Míralo en vivo

```bash
curl -s localhost:5080/v1/rag/ask -H "Authorization: Bearer dev-key-change-me" -H "Content-Type: application/json" \
  -d '{"question":"What happens when my key exceeds the rate limit? /no_think"}'
```

Cuando se construyó este curso, esto devolvió una respuesta que citaba `[1]` → `api-usage-policy.md › API Usage Policy > Rate limits`. Haz una pregunta que el manual no cubra, y luego pregunta en español.

## Ejercicio con agente 08

Pídele a tu agente: *"Encuentra preguntas sobre el manual que nuestro RAG responda mal."* Un buen agente escribe preguntas candidatas y las ejecuta; uno débil solo razona sobre el código. Convierte las 2 mejores fallas que encuentre en casos nuevos en `capstone/evals/AiGateway.Evals/datasets/rag.jsonl`: son tu insumo para el Módulo 09.

## Práctica de recuperación y tarjetas

- Responde las preguntas de [quiz.es.md](quiz.es.md) de memoria antes de abrir las respuestas (o usa el quiz del sitio web).
- Agrega las tarjetas de este módulo: en Anki, busca `tag:m08` y reactívalas, o repásalas en el sitio web.

## Para profundizar

- Almacenes vectoriales en .NET: https://learn.microsoft.com/dotnet/ai/vector-stores/overview
- Lewis et al. (2020), el artículo original de RAG: https://arxiv.org/abs/2005.11401
