from decimal import Decimal
from types import SimpleNamespace as NS


class FakeClient:
    """Mimics openai.OpenAI().chat.completions.create without any network call."""

    def __init__(self, text="hola", usage=(10, 5), finish="stop"):
        self.calls = []
        self._text, self._usage, self._finish = text, usage, finish
        self.chat = NS(completions=NS(create=self._create))

    def _create(self, **kwargs):
        self.calls.append(kwargs)
        usage = None if self._usage is None else NS(prompt_tokens=self._usage[0], completion_tokens=self._usage[1])
        return NS(choices=[NS(message=NS(content=self._text), finish_reason=self._finish)], usage=usage)


PRICES = {"big": {"input": Decimal(3), "output": Decimal(15), "cached": Decimal("0.30")}, "Local": {"input": Decimal(0), "output": Decimal(0)}}


def test_chat_returns_text_and_usage(lab):
    client = FakeClient()
    r = lab.chat(client, "qwen3:1.7b", [{"role": "user", "content": "hi"}])
    assert (r.text, r.input_tokens, r.output_tokens, r.finish_reason) == ("hola", 10, 5, "stop")
    assert client.calls[0] == {"model": "qwen3:1.7b", "messages": [{"role": "user", "content": "hi"}], "temperature": 0.0}


def test_chat_passes_max_tokens_only_when_given(lab):
    client = FakeClient(text=None, usage=None, finish="length")
    r = lab.chat(client, "m", [], max_tokens=30)
    assert client.calls[0]["max_tokens"] == 30
    assert (r.text, r.input_tokens, r.output_tokens, r.finish_reason) == ("", 0, 0, "length")


def test_cost_input_output_and_cached(lab):
    assert lab.cost_usd(PRICES, "big", 1000, 500) == Decimal("0.0105")
    assert lab.cost_usd(PRICES, "BIG", 1000, 0, cached_tokens=800) == Decimal("0.00084")


def test_cost_unknown_model_is_none_and_local_is_zero(lab):
    assert lab.cost_usd(PRICES, "mystery", 1, 1) is None
    assert lab.cost_usd(PRICES, "local", 5000, 5000) == 0
