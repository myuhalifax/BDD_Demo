"""A small REST API client used by the tests.

The pattern mirrors real API test work:
1. Assemble a JSON request body from test data.
2. Call the REST endpoint.
3. Assert the status code, response fields, and business rules.
4. On failure, log enough evidence (method, URL, status, body)
   to reproduce the problem without re-running blindly.
"""

import json
import logging
import time

import requests

logger = logging.getLogger("api_tests")


class ApiClient:
    """Thin wrapper around a requests session.

    A session can be injected, which is how the unit tests run
    offline with a fake session instead of the real network.
    """

    def __init__(self, base_url, session=None, timeout=10):
        self.base_url = base_url.rstrip("/")
        self.session = session or requests.Session()
        self.timeout = timeout

    def _call(self, method, path, payload=None, headers=None):
        url = self.base_url + path
        start = time.time()
        response = self.session.request(
            method,
            url,
            json=payload,
            headers=headers or {"Content-Type": "application/json"},
            timeout=self.timeout,
        )
        elapsed_ms = round((time.time() - start) * 1000)
        # Evidence on every call: what we sent and what came back.
        logger.info(
            "%s %s -> %s (%s ms)", method, url, response.status_code, elapsed_ms
        )
        if response.status_code >= 400:
            logger.error("Request body: %s", json.dumps(payload))
            logger.error("Response body: %s", response.text[:500])
        return response

    def get(self, path):
        return self._call("GET", path)

    def post(self, path, payload):
        return self._call("POST", path, payload=payload)


def assert_status(response, expected):
    """Assert the HTTP status code, with the body as evidence."""
    assert response.status_code == expected, (
        f"Expected status {expected}, got {response.status_code}. "
        f"Body: {response.text[:500]}"
    )


def assert_fields_present(body, fields):
    """Assert every required field exists and is not empty."""
    for field in fields:
        assert field in body, f"Missing field '{field}' in {body}"
        assert body[field] not in (None, ""), f"Field '{field}' is empty"


def assert_field_equals(body, field, expected):
    """Assert one field matches the business expectation."""
    actual = body.get(field)
    assert actual == expected, (
        f"Field '{field}': expected {expected!r}, got {actual!r}"
    )
