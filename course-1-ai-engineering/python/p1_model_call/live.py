"""Live run against Ollama's OpenAI-compatible endpoint (free, local).

    python -m p1_model_call.live                     # uses your starter.py
    LAB_TARGET=solution python -m p1_model_call.live
"""
import importlib
import os

from openai import OpenAI

lab = importlib.import_module(f"p1_model_call.{os.environ.get('LAB_TARGET', 'starter')}")
client = OpenAI(base_url=os.environ.get("OLLAMA_OPENAI_URL", "http://localhost:11434/v1"), api_key="ollama")  # Ollama ignores the key
result = lab.chat(client, os.environ.get("CHAT_MODEL", "qwen3:1.7b"), [{"role": "user", "content": "Name one Mexican state."}])
# qwen3 "thinks" first, so this takes a few seconds and uses ~200 output tokens. Module 01 shows how to turn thinking off.
print(result)
