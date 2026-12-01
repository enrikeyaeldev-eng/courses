# Module 08 — RAG: chunking, embeddings, vector search, citations

**English** · [Español](README.es.md)

**Time:** ~7 h (three sessions) · **Steps:** 08.1 chunker (≈2.5 h) · 08.2 vector index (≈1.5 h) · 08.3 RAG service with citations (≈2.5 h)

## Warm-up

1. Where in the pipeline is usage recorded, and why there? 2. What does `EnableSensitiveData` control, and what is its safe default? 3. *Interleaved:* the model must answer from your company's 200-page policy handbook. Bigger context window, fine-tuning, or retrieval? Why?

## Why it matters

Models don't know your company's documents, and they invent answers confidently. **Retrieval-Augmented Generation (RAG)** finds the relevant passages and puts them in the prompt, so the model answers from *your* text and **cites** it. RAG shows up in roughly a quarter to two fifths of AI-engineer postings (sources disagree; [research §4](../../../research/report.md#4-what-employers-ask-for)), and the same retrieval ideas power search, support bots and agents' memory.

## Predict first

You embed "rate limit exceeded" and "too many requests per minute". Will their vectors be closer to each other than to "chocolate cake recipe"? They share no words. (Run the live test in this module to check.)

## Concepts

```mermaid
flowchart LR
  subgraph Indexing [Indexing - once]
    D[Markdown docs] --> C[Chunker] --> E1[Embedding model] --> V[(Vector index)]
  end
  subgraph Query [Per question]
    Q[Question] --> E2[Embedding model] --> S[Top-k search]
    V --> S
    S --> P[Prompt: numbered sources + question]
    P --> M[Chat model] --> A[Answer with 1 2 citations]
    A --> CV[Citation check]
  end
```

### Embeddings

An **embedding** is a vector (e.g. 384 numbers for `all-minilm`, 768+ for bigger models) that represents meaning: similar texts get vectors pointing in similar directions. **Cosine similarity** (dot product divided by the lengths) measures that direction from −1 to 1. Embedding models are small, cheap and fast compared with chat models. In MEAI they are an `IEmbeddingGenerator<string, Embedding<float>>`.

### Chunking

You embed **chunks**, not whole documents: one vector can't represent 20 pages, and you want to put only the relevant part in the prompt. Good chunks are about one thing.

- Split on **structure** first (Markdown headings), then on size.
- Keep the **heading path** with each chunk ("Policy > Rate limits"). It adds context to the embedding and makes citations readable.
- **Overlap** neighbouring windows a little, so a sentence cut at a boundary still appears whole in one chunk.
- Typical sizes: 200–1,000 tokens. Measure with your evals instead of trusting a rule.

### Vector search

Our index is a list searched by brute force: fine up to tens of thousands of chunks. Beyond that, use a vector database with an approximate-nearest-neighbour index (HNSW and similar) through **`Microsoft.Extensions.VectorData`** (GA abstractions; connectors for Qdrant, PostgreSQL/pgvector, Azure AI Search, Cosmos DB, Redis…). Many production systems use **hybrid search**: vector similarity plus keyword (BM25) scores, because exact terms such as error codes, product names and "CURP" are where embeddings are weakest.

### Grounding and citations

- Number the sources in the prompt and require `[n]` citations.
- Tell the model what to say when the sources don't contain the answer, and **don't call the model at all if retrieval finds nothing**.
- **Check citations in code**: a citation to `[7]` when you sent 4 sources is a hallucination you can detect for free.
- Retrieved text is **untrusted** (anyone who can edit a document can inject instructions). It goes inside `<untrusted_content>` tags. See `Security/InjectionScreen.cs` → `UntrustedContent.Wrap`, the worked example for this module.

## Lab

- **08.1** `Rag/MarkdownChunker.cs` — headings → sections → overlapping windows that cut at whitespace.
- **08.2** `Rag/VectorIndex.cs` — cosine similarity by hand (a test compares it with the SIMD library version), then top-k search.
- **08.3** `Rag/RagService.cs` — retrieve, build the numbered prompt, call, validate citations.

```bash
dotnet run tools/lab.cs -- check 08
```

The tests use `HashingEmbeddingGenerator`, a fake "bag of words" embedder: deterministic and offline. Real embeddings understand synonyms; the fake one only matches shared words. That's why the live test exists.

### See it live

```bash
curl -s localhost:5080/v1/rag/ask -H "Authorization: Bearer dev-key-change-me" -H "Content-Type: application/json" \
  -d '{"question":"What happens when my key exceeds the rate limit? /no_think"}'
```

When this course was built, that returned an answer citing `[1]` → `api-usage-policy.md › API Usage Policy > Rate limits`. Ask something the handbook doesn't cover, then ask in Spanish.

## Agent drill 08

Ask your agent: *"Find questions about the handbook that our RAG answers wrongly."* A good agent writes candidate questions and runs them. A weak one just reasons about the code. Turn the 2 best failures it finds into new cases in `capstone/evals/AiGateway.Evals/datasets/rag.jsonl`. They're your input for Module 09.

## Retrieval check and flashcards

- Answer the questions in [quiz.md](quiz.md) from memory before opening the answers (or use the quiz on the course website).
- Add this module's flashcards: in Anki, search `tag:m08` in the imported deck and unsuspend, or review them on the website.
- Next session, start with the warm-up questions of the next module: they revisit this one.

## Going further

- Vector stores in .NET: https://learn.microsoft.com/dotnet/ai/vector-stores/overview
- Lewis et al. (2020), the original RAG paper: https://arxiv.org/abs/2005.11401
