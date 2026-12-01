"""E2 / lab p2 — retrieval-augmented generation in plain Python (mirrors Module 08)."""
import math
import re
from dataclasses import dataclass


@dataclass(frozen=True)
class Chunk:
    id: str
    source: str
    heading: str
    text: str


def chunk_markdown(source: str, markdown: str, max_chars: int = 800) -> list[Chunk]:
    """Split on lines starting with '#'..'######' + space. Heading = path joined with ' > '.
    Section text is trimmed; empty sections are skipped; sections longer than max_chars are cut into
    consecutive pieces of at most max_chars (no overlap in this simplified version). Ids: f"{source}#{n}"."""
    chunks, path, lines, heading = [], [], [], ""

    def flush():
        text = "\n".join(lines).strip()
        lines.clear()
        for start in range(0, len(text), max_chars):
            piece = text[start:start + max_chars].strip()
            if piece:
                chunks.append(Chunk(f"{source}#{len(chunks)}", source, heading, piece))

    for line in markdown.splitlines():
        m = re.match(r"^(#{1,6}) (.*)$", line)
        if m:
            flush()
            level = len(m.group(1))
            path[:] = [p for p in path if p[0] < level] + [(level, m.group(2).strip())]
            heading = " > ".join(t for _, t in path)
        else:
            lines.append(line)
    flush()
    return chunks


def cosine(a: list[float], b: list[float]) -> float:
    """dot(a,b) / (|a|*|b|); 0.0 if either vector is all zeros; ValueError if lengths differ."""
    if len(a) != len(b):
        raise ValueError("dimension mismatch")
    dot = sum(x * y for x, y in zip(a, b))
    na, nb = math.sqrt(sum(x * x for x in a)), math.sqrt(sum(y * y for y in b))
    return 0.0 if na == 0 or nb == 0 else dot / (na * nb)


def search(index: list[tuple[Chunk, list[float]]], query: list[float], top_k: int = 4, min_score: float = 0.0) -> list[tuple[Chunk, float]]:
    """Top-k (chunk, score) by cosine similarity, best first, dropping scores below min_score."""
    scored = [(c, cosine(query, v)) for c, v in index]
    return sorted([s for s in scored if s[1] >= min_score], key=lambda s: s[1], reverse=True)[:top_k]


def build_prompt(question: str, hits: list[tuple[Chunk, float]]) -> str:
    """One block per hit: '[n] {source} — {heading}' then the text inside
    <untrusted_content source="{chunk id}"> ... </untrusted_content>, blank line between blocks,
    then 'Question: {question}' at the end."""
    blocks = [
        f"[{n}] {c.source} — {c.heading}\n<untrusted_content source=\"{c.id}\">\n{c.text}\n</untrusted_content>"
        for n, (c, _) in enumerate(hits, start=1)
    ]
    return "\n\n".join(blocks + [f"Question: {question}"])


def check_citations(answer: str, source_count: int) -> tuple[list[int], list[int]]:
    """Distinct [n] numbers in order of first appearance, split into (valid 1..source_count, invalid)."""
    valid, invalid = [], []
    for n in (int(x) for x in re.findall(r"\[(\d+)\]", answer)):
        target = valid if 1 <= n <= source_count else invalid
        if n not in target:
            target.append(n)
    return valid, invalid
