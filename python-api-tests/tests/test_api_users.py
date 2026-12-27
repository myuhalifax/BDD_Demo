"""API tests: assemble JSON, call REST, assert the result."""

import copy

from data.test_data import EXPECTED_CREATED_FIELDS, NEW_USER
from utils.api_client import (
    assert_field_equals,
    assert_fields_present,
    assert_status,
)


def build_user_payload(name, email, city):
    """Assemble the JSON request body field by field.

    Starting from the shared test data and overriding the fields
    a scenario cares about keeps each test short and readable.
    """
    payload = copy.deepcopy(NEW_USER)
    payload["name"] = name
    payload["email"] = email
    payload["address"]["city"] = city
    return payload


def test_create_user_returns_201_and_echoes_fields(client, fake_session):
    payload = build_user_payload("Alex Carter", "alex.carter@example.com", "Toronto")

    response = client.post("/users", payload)

    assert_status(response, 201)
    body = response.json()
    assert_fields_present(body, EXPECTED_CREATED_FIELDS)
    # Business rule: what we sent is what the system stored.
    assert_field_equals(body, "name", "Alex Carter")
    assert_field_equals(body, "email", "alex.carter@example.com")
    # Evidence check: the client really sent our JSON body.
    assert fake_session.calls[0]["json"] == payload
    assert fake_session.calls[0]["headers"]["Content-Type"] == "application/json"


def test_get_user_returns_expected_fields(client):
    response = client.get("/users/1")

    assert_status(response, 200)
    body = response.json()
    assert_fields_present(body, ["id", "name", "email"])
    assert_field_equals(body, "id", 1)


def test_get_missing_user_returns_404(client):
    # Negative scenario: a user that does not exist.
    response = client.get("/users/9999")

    assert_status(response, 404)


def test_live_create_user(live_client):
    """Same flow against the public demo API (opt-in, see conftest)."""
    payload = build_user_payload("Alex Carter", "alex.carter@example.com", "Toronto")

    response = live_client.post("/users", payload)

    assert_status(response, 201)
    assert_fields_present(response.json(), EXPECTED_CREATED_FIELDS)
