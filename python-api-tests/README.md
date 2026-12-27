# Python API Tests

Python API test automation with pytest, showing the working pattern
behind my API testing: assemble a JSON request body from test data,
call the REST endpoint, assert the status code, response fields, and
business rules, and log evidence on failure.

It also includes a data-reconciliation module: the same checks used to
prove source and target data match after a data load, expressed with
Python sets (the set version of the SQL checks: `LEFT JOIN ... WHERE
target.id IS NULL` for missing records, `GROUP BY id HAVING COUNT(*) > 1`
for duplicates).

## Structure

- `data/test_data.py` — test data only: base URL, synthetic user
  payload, reconciliation sample ids. No test logic.
- `utils/api_client.py` — small REST client (GET/POST) with request
  logging and assertion helpers (`assert_status`,
  `assert_fields_present`, `assert_field_equals`). Failures log the
  method, URL, status, request body, and response body as evidence.
- `utils/reconciliation.py` — `find_missing` (source minus target),
  `find_extra` (target minus source), `find_duplicates`, and a full
  `reconcile` report.
- `tests/test_api_users.py` — create-user flow (201 + field echo),
  get-user flow, and a 404 negative scenario.
- `tests/test_reconciliation.py` — missing, extra, and duplicate
  detection, plus a clean-data case.
- `tests/conftest.py` — shared fixtures. The default tests run
  offline against a fake session, so they pass anywhere with no
  network and no live server dependency.

## Run

```bash
cd python-api-tests
pip install -r requirements.txt
pytest -v
```

Optional: run the same create-user flow against the public demo API
(JSONPlaceholder) as a live check:

```bash
RUN_LIVE_API_TESTS=1 pytest -v
```

## Why it is built this way

- **Data separated from code** — a new scenario is a new data entry,
  not a copy-pasted test.
- **Evidence on failure** — every call logs method, URL, status, and
  elapsed time; failures also log both bodies, so a defect report
  starts from facts, not a re-run.
- **Offline by default** — a fake session proves the client assembles
  the right JSON and headers; the live check is opt-in, so CI never
  flakes on someone else's server.
- **Reconciliation as a first-class check** — row counts alone do not
  prove data landed correctly; missing, extra, and duplicate records
  each need their own check.

## Related notes

- [`../python-automation-notes/`](../python-automation-notes/) — Python
  automation notes: data structures, JSON handling, reconciliation
  patterns, and the requests/pytest working pattern behind this module.
