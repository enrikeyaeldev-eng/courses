"""E2 / lab p1 — call a chat model through the OpenAI-compatible API and price the call (mirrors Modules 01–02)."""
from dataclasses import dataclass
from decimal import Decimal


@dataclass
class ChatResult:
    text: str
    input_tokens: int
    output_tokens: int
    finish_reason: str | None


def chat(client, model: str, messages: list[dict], temperature: float = 0.0, max_tokens: int | None = None) -> ChatResult:
    """Call client.chat.completions.create and return a ChatResult.

    - Pass model, messages and temperature; pass max_tokens only when it is not None.
    - Text is the first choice's message content ("" if None).
    - Token counts come from response.usage (prompt_tokens / completion_tokens); missing usage -> 0.
    """
    raise NotImplementedError("p1: chat")


def cost_usd(prices: dict, model: str, input_tokens: int, output_tokens: int, cached_tokens: int = 0) -> Decimal | None:
    """Cost in USD rounded to 6 places, or None if the model has no price (lookup is case-insensitive).

    prices = {"model": {"input": Decimal per million, "output": Decimal per million, "cached": optional Decimal}}
    cached_tokens are part of input_tokens and use the "cached" price (or "input" if absent).
    """
    raise NotImplementedError("p1: cost_usd")
