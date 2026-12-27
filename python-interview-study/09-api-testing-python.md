# 09 API Testing Python (requests + pytest)

Run: `python3 09_api_testing_python.py` — offline by default; set
`RUN_LIVE_API_TESTS=1` to also call a public demo API.

Working code lives in [`../python-api-tests/`](../python-api-tests/); this
note is the interview-words version.

## What it is

The pattern: assemble a JSON body from separated test data, call the REST
endpoint, assert status code + response fields + the business rule, and log
enough evidence that a failure explains itself.

## Syntax refresher

```python
import requests

resp = requests.get("https://example.com/users/1",
                    headers={"Authorization": "Bearer TOKEN"}, timeout=10)
resp.status_code          # 200
resp.json()               # parsed body -> dict/list
resp.text                 # raw body string
resp.elapsed.total_seconds()

payload = {"name": "Alex", "city": "Toronto"}
resp = requests.post("https://example.com/users", json=payload, timeout=10)
# json= serializes the dict AND sets Content-Type: application/json

assert resp.status_code == 201, f"expected 201, got {resp.status_code}: {resp.text}"
body = resp.json()
assert body["name"] == payload["name"]        # what I sent is what was stored
assert body.get("id") is not None             # server assigned an id
```

Always pass `timeout=` — a hung call without one hangs the whole suite.
Negative tests assert the error path: bad payload -> 400, unknown id -> 404,
no token -> 401.

pytest basics:

```python
# test_users.py  - file and function names start with test_
import pytest

@pytest.fixture
def client():
    return make_client()          # setup shared by tests that ask for it

def test_create_user(client):
    resp = client.post_user({"name": "Alex"})
    assert resp.status_code == 201

@pytest.mark.parametrize("name,expected", [("Alex", 201), ("", 400)])
def test_create_user_cases(client, name, expected):
    assert client.post_user({"name": name}).status_code == expected
```

Run with `pytest -v`. Fixtures inject setup; parametrize runs one test body
over many data rows — positive, negative, and boundary cases in one place.

## Interview Q&A

**Q: How do you validate a response?** Three layers: status code first,
then field-by-field against what was sent, then the business rule (totals
add up, state moved correctly). Failures log request and response bodies.

**Q: How do you handle auth tokens?** Token from config/environment, sent
as `Authorization: Bearer ...` header, refreshed when it expires — never
hard-coded in test code, never committed to Git.

**Q: Tests hitting a real server are flaky — what do you do?** Keep the
suite runnable offline against a fake/stubbed session, make the live check
opt-in, and set timeouts. CI should not fail because someone else's server
had a bad minute. (That is exactly how `python-api-tests/` is built.)

**QA angle:** say the pattern out loud — data separated, JSON assembled,
call, assert three layers, evidence logged. It maps one-to-one onto the
code in this repo.

## Try it

Open `../python-api-tests/tests/test_api_users.py` and narrate each test in
one sentence, as if an interviewer asked "walk me through this file."
