"""Lets every test import either the learner's starter or the reference solution.

    python -m pytest                      -> tests run against starter.py (your code)
    LAB_TARGET=solution python -m pytest  -> tests run against solution.py
"""
import importlib
import os

import pytest


@pytest.fixture
def lab(request):
    package = request.module.__name__.rsplit(".", 1)[0]
    target = os.environ.get("LAB_TARGET", "starter")
    return importlib.import_module(f"{package}.{target}")
