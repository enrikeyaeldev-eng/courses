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
    raise NotImplementedError("p2: chunk_markdown")


def cosine(a: list[float], b: list[float]) -> float:
    """dot(a,b) / (|a|*|b|); 0.0 if either vector is all zeros; ValueError if lengths differ."""
    raise NotImplementedError("p2: cosine")


def search(index: list[tuple[Chunk, list[float]]], query: list[float], top_k: int = 4, min_score: float = 0.0) -> list[tuple[Chunk, float]]:
    """Top-k (chunk, score) by cosine similarity, best first, dropping scores below min_score."""
    raise NotImplementedError("p2: search")


def build_prompt(question: str, hits: list[tuple[Chunk, float]]) -> str:
    """One block per hit: '[n] {source} — {heading}' then the text inside
    <untrusted_content source="{chunk id}"> ... </untrusted_content>, blank line between blocks,
    then 'Question: {question}' at the end."""
    raise NotImplementedError("p2: build_prompt")


def check_citations(answer: str, source_count: int) -> tuple[list[int], list[int]]:
    """Distinct [n] numbers in order of first appearance, split into (valid 1..source_count, invalid)."""
    raise NotImplementedError("p2: check_citations")
