import pytest

DOC = """intro

# Policy
top

## Limits
60 rpm

### Bursts
ok

## Budgets
10 USD
"""


def test_chunk_by_heading_paths(lab):
    chunks = lab.chunk_markdown("p.md", DOC)
    assert [c.heading for c in chunks] == ["", "Policy", "Policy > Limits", "Policy > Limits > Bursts", "Policy > Budgets"]
    assert [c.id for c in chunks] == [f"p.md#{i}" for i in range(5)]
    assert chunks[2].text == "60 rpm"


def test_long_sections_are_cut(lab):
    chunks = lab.chunk_markdown("x", "# A\n" + "a" * 250, max_chars=100)
    assert [len(c.text) for c in chunks] == [100, 100, 50]


def test_cosine(lab):
    assert lab.cosine([1, 2, 3], [2, 4, 6]) == pytest.approx(1.0)
    assert lab.cosine([1, 0], [0, 1]) == pytest.approx(0.0)
    assert lab.cosine([0, 0], [1, 1]) == 0.0
    with pytest.raises(ValueError):
        lab.cosine([1], [1, 2])


def test_search_top_k_and_threshold(lab):
    C = lambda i: lab.Chunk(i, "s", "", i)
    index = [(C("same"), [1, 0]), (C("close"), [0.9, 0.1]), (C("far"), [-1, 0])]
    assert [c.id for c, _ in lab.search(index, [1, 0], top_k=2)] == ["same", "close"]
    assert [c.id for c, _ in lab.search(index, [1, 0], top_k=5, min_score=0.5)] == ["same", "close"]


def test_prompt_numbers_and_wraps_sources(lab):
    hits = [(lab.Chunk("a.md#0", "a.md", "Limits", "429 when over"), 0.9)]
    p = lab.build_prompt("What happens?", hits)
    assert p.startswith("[1] a.md — Limits\n<untrusted_content source=\"a.md#0\">\n429 when over\n</untrusted_content>")
    assert p.endswith("Question: What happens?")


def test_citations_valid_and_invalid(lab):
    assert lab.check_citations("A [1]. B [2][1]. C [7] [0] [7]", 2) == ([1, 2], [7, 0])
