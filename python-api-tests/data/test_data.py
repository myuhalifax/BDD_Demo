"""Test data only. No test logic lives here.

Keeping data separate from code means a new scenario is a new data
entry, not a copy-pasted test. All values are synthetic.
"""

BASE_URL = "https://jsonplaceholder.typicode.com"

# A synthetic user payload, assembled field by field in the tests.
NEW_USER = {
    "name": "Alex Carter",
    "username": "alexcarter",
    "email": "alex.carter@example.com",
    "address": {
        "street": "100 King Street",
        "city": "Toronto",
        "zipcode": "M5H 1A1",
    },
    "company": {
        "name": "Example Labs",
    },
}

# Business rule used by the tests: a created user must come back
# with an id, and the name and email must match what we sent.
EXPECTED_CREATED_FIELDS = ["id", "name", "email"]

# Reconciliation sample: record ids from a source system and the
# ids that landed in a target system. Id 104 is missing in the
# target, id 999 is extra in the target, id 102 is duplicated.
SOURCE_IDS = [101, 102, 103, 104, 105]
TARGET_IDS = [101, 102, 102, 103, 105, 999]
