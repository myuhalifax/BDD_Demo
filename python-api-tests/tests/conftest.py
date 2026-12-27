"""Shared test setup.

The default tests run offline against a fake session, so they
pass anywhere with no network. Set RUN_LIVE_API_TESTS=1 to also
run the live checks against the public demo API.
"""

import json
import os
import sys

import pytest

# Make the data/ and utils/ packages importable from the tests.
sys.path.insert(0, os.path.join(os.path.dirname(__file__), ".."))

from data.test_data import BASE_URL  # noqa: E402
from utils.api_client import ApiClient  # noqa: E402


class FakeResponse:
    """Minimal stand-in for a requests Response."""

    def __init__(self, status_code, body):
        self.status_code = status_code
        self._body = body
        self.text = json.dumps(body)

    def json(self):
        return self._body


class FakeSession:
    """Records every request and returns canned responses.

    This is how we prove the client assembles the right JSON
    body and headers without depending on a live server.
    """

    def __init__(self):
        self.calls = []

    def request(self, method, url, json=None, headers=None, timeout=None):
        self.calls.append(
            {"method": method, "url": url, "json": json, "headers": headers}
        )
        if method == "POST" and url.endswith("/users"):
            created = dict(json)
            created["id"] = 11
            return FakeResponse(201, created)
        if method == "GET" and url.endswith("/users/1"):
            return FakeResponse(
                200,
                {"id": 1, "name": "Alex Carter", "email": "alex.carter@example.com"},
            )
        if method == "GET" and url.endswith("/users/9999"):
            return FakeResponse(404, {})
        return FakeResponse(500, {"error": "unexpected call"})


@pytest.fixture
def fake_session():
    return FakeSession()


@pytest.fixture
def client(fake_session):
    return ApiClient(BASE_URL, session=fake_session)


@pytest.fixture
def live_client():
    if os.environ.get("RUN_LIVE_API_TESTS") != "1":
        pytest.skip("Live API tests are off. Set RUN_LIVE_API_TESTS=1 to run.")
    return ApiClient(BASE_URL)
