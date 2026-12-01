from types import SimpleNamespace as NS

import pytest


class FakeJudge:
    def __init__(self, reply):
        self.reply, self.calls = reply, []
        self.chat = NS(completions=NS(create=self._create))

    def _create(self, **kwargs):
        self.calls.append(kwargs)
        return NS(choices=[NS(message=NS(content=self.reply))])


def test_contains(lab):
    case = {"id": "c", "expect": {"contains": ["HTTP 429"], "not_contains": ["500"]}}
    assert lab.contains_eval(case, "you get http 429")["passed"] is True
    assert lab.contains_eval(case, "500 and 429")["passed"] is False
    assert lab.contains_eval({"id": "c", "expect": {}}, "x") is None


@pytest.mark.parametrize("output,ok", [(' {"Category":1,"priority":2} ', True), ('{"category":1}', False), ("[1]", False), ("nope", False)])
def test_json(lab, output, ok):
    assert lab.json_eval({"id": "c", "expect": {"json_required": ["category", "priority"]}}, output)["passed"] is ok


def test_judge_prompt_and_verdict(lab):
    fake = FakeJudge('{"pass": true, "reason": "mentions 429"}')
    v = lab.judge(fake, "m", "What happens?", "You get 429.", "Must mention 429.")
    assert v == {"pass": True, "reason": "mentions 429"}
    call = fake.calls[0]
    assert call["temperature"] == 0
    text = call["messages"][-1]["content"]
    assert "Must mention 429." in text and "What happens?" in text and "You get 429." in text


@pytest.mark.parametrize("reply", ["Looks good!", '{"pass": "yes"}', '{"reason": "x"}'])
def test_judge_fails_closed(lab, reply):
    assert lab.judge(FakeJudge(reply), "m", "q", "a", "r") == {"pass": False, "reason": "judge output could not be parsed"}


def test_run(lab):
    cases = [
        {"id": "pass", "expect": {"contains": ["ok"]}},
        {"id": "fail", "expect": {"contains": ["ok"]}},
        {"id": "error", "expect": {"contains": ["ok"]}},
        {"id": "unchecked", "expect": {}},
    ]

    def system(case):
        if case["id"] == "error":
            raise RuntimeError("timeout")
        return "ok!" if case["id"] == "pass" else "nope"

    report = lab.run(cases, system, [lab.contains_eval, lab.json_eval])
    assert [r["passed"] for r in report["results"]] == [True, False, False, False]
    assert report["results"][2]["error"] == "timeout"
    assert report["pass_rate"] == 0.25
    assert lab.run([], system, [])["pass_rate"] == 0.0
