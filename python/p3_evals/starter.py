"""E2 / lab p3 — a minimal eval harness in plain Python (mirrors Module 09)."""
import json


def contains_eval(case: dict, output: str) -> dict | None:
    """Applies when case["expect"] has "contains" and/or "not_contains" (else None).
    Pass when every 'contains' string is present and no 'not_contains' string is (case-insensitive).
    Returns {"evaluator": "contains", "passed": bool, "reason": str}."""
    raise NotImplementedError("p3: contains_eval")


def json_eval(case: dict, output: str) -> dict | None:
    """Applies when case["expect"] has "json_required" (list of keys). Pass when output (stripped) parses to a
    JSON object containing all keys (case-insensitive)."""
    raise NotImplementedError("p3: json_eval")


def judge(client, model: str, question: str, answer: str, rubric: str) -> dict:
    """Ask the model (temperature 0, response_format={"type": "json_object"}) to grade the answer against the rubric,
    replying {"pass": bool, "reason": str}. The prompt must contain rubric, question and answer.
    Anything unparseable, or without a boolean "pass", -> {"pass": False, "reason": "judge output could not be parsed"}."""
    raise NotImplementedError("p3: judge")


def run(cases: list[dict], system, evaluators) -> dict:
    """For each case: output = system(case) (exception -> failed result with "error"), apply evaluators
    (ignore None), pass = no error and >=1 score and all passed. Returns {"results": [...], "pass_rate": float}
    where each result is {"id", "output", "scores", "passed", "error"} and pass_rate is 0.0 for no cases."""
    raise NotImplementedError("p3: run")
