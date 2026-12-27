# 04 OOP Basics (interview level)

Run: `python3 04_oop_basics.py`

## What it is

A class bundles data with the functions that use it. In test automation the
classic example is a page object or an API client: one object holds the base
URL and token, methods do the calls. You do not need deep OOP — you need to
read and write this shape confidently.

## Syntax refresher

```python
class ApiClient:
    base_url = "https://example.com"        # class variable: shared

    def __init__(self, token):              # constructor, runs on creation
        self.token = token                  # instance variable: per object
        self.calls = 0

    def get_user(self, user_id):            # method; self = this object
        self.calls += 1
        return {"id": user_id, "auth": self.token}

client = ApiClient("secret-token")
client.get_user(1)
client.calls                                # 1
```

Inheritance — reuse and extend:

```python
class AdminClient(ApiClient):               # inherits everything
    def delete_user(self, user_id):
        return {"deleted": user_id}

admin = AdminClient("admin-token")          # __init__ inherited
admin.get_user(2)                           # parent method works
```

`__str__` controls what `print(obj)` shows; `__repr__` is the developer
version. Add `__str__` when logs matter.

## Interview Q&A

**Q: What is `self`?** The object the method was called on. Python passes
it automatically; you declare it as the first parameter and use it to reach
instance data (`self.token`).

**Q: Instance variable vs class variable?** Instance variables live on one
object (`self.calls`); class variables are shared by all instances
(`base_url`). Assigning `obj.x = 1` creates an instance variable that
shadows the class one — a classic source of confusion.

**Q: What does `__init__` do?** Initializes a new object: stores the data
every method will need. It returns nothing.

**QA angle:** "I structure API tests around a small client class — base URL
and auth in the constructor, one method per endpoint, assertions in the
tests." That sentence, backed by `python-api-tests/`, answers most OOP
questions in a QA interview.

## Try it

Add a `post_user(name)` method to `ApiClient` that increments `calls` and
returns the payload it would send.
