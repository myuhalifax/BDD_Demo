"""09 API testing Python. Offline by default.

Set RUN_LIVE_API_TESTS=1 to also call a public demo API (JSONPlaceholder).
The full pytest version lives in ../python-api-tests/.
"""

import json
import os


class FakeResponse:
    """Stand-in for requests.Response, so this file runs anywhere."""

    def __init__(self, status_code, body):
        self.status_code = status_code
        self._body = body
        self.text = json.dumps(body)

    def json(self):
        return self._body


def create_user(payload, token):
    """Simulates POST /users with the same checks a test would make."""
    if not token:
        return FakeResponse(401, {"error": "unauthorized"})
    if not payload.get("name"):
        return FakeResponse(400, {"error": "name is required"})
    body = dict(payload, id=101)
    return FakeResponse(201, body)


# Positive: assemble JSON from separated data, call, assert three layers
payload = {"name": "Alex", "city": "Toronto"}
resp = create_user(payload, token="Bearer TOKEN")
assert resp.status_code == 201, f"expected 201, got {resp.status_code}: {resp.text}"
body = resp.json()
assert body["name"] == payload["name"]       # sent == stored
assert body["city"] == payload["city"]
assert body.get("id") is not None            # business rule: id assigned
print(f"created: {body}")

# Negative paths
assert create_user({"name": ""}, token="Bearer TOKEN").status_code == 400
assert create_user(payload, token="").status_code == 401

# Parametrize idea, without pytest: one check, many data rows
for name, expected in [("Alex", 201), ("Sam", 201), ("", 400)]:
    result = create_user({"name": name}, token="Bearer TOKEN")
    assert result.status_code == expected, f"name={name!r}: {result.status_code}"

# Optional live check against a public demo API
if os.environ.get("RUN_LIVE_API_TESTS") == "1":
    import requests

    live = requests.get(
        "https://jsonplaceholder.typicode.com/users/1", timeout=10
    )
    assert live.status_code == 200
    assert live.json().get("id") == 1
    print(f"live GET ok in {live.elapsed.total_seconds():.2f}s")
else:
    print("live check skipped (set RUN_LIVE_API_TESTS=1 to enable)")

print("OK")
