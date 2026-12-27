"""03 Functions. Run me."""


def greet(name, city="Toronto"):
    return f"{name} from {city}"


assert greet("Alex") == "Alex from Toronto"
assert greet("Alex", city="Ottawa") == "Alex from Ottawa"


def total(*args):
    return sum(args)


assert total(1, 2, 3) == 6
assert total() == 0


def show(**kwargs):
    return kwargs


assert show(status=200, ok=True) == {"status": 200, "ok": True}


def check(resp):
    return resp["status"], resp["ok"]       # tuple, unpacked by caller


status, ok = check({"status": 200, "ok": True})
assert (status, ok) == (200, True)


def no_return():
    pass


assert no_return() is None

square = lambda n: n * n  # noqa: E731 - shown so the pattern is recognizable
assert square(4) == 16
users = [{"name": "Sam"}, {"name": "Alex"}]
assert [u["name"] for u in sorted(users, key=lambda u: u["name"])] == ["Alex", "Sam"]

# Scope: inner assignment does not touch the outer variable
count = 10


def bump():
    count = 99
    return count


assert bump() == 99 and count == 10


# The mutable default trap, and the fix
def add_buggy(item, bucket=[]):  # noqa: B006 - the trap, on purpose
    bucket.append(item)
    return bucket


assert add_buggy("a") == ["a"]
assert add_buggy("b") == ["a", "b"]          # same list reused: the bug


def add_item(item, bucket=None):
    if bucket is None:
        bucket = []
    bucket.append(item)
    return bucket


assert add_item("a") == ["a"]
assert add_item("b") == ["b"]                # fresh list each call


# QA angle: payload builder with defaults + extras
def make_payload(name, role="tester", **extra):
    payload = {"name": name, "role": role}
    payload.update(extra)
    return payload


assert make_payload("Alex") == {"name": "Alex", "role": "tester"}
assert make_payload("Alex", city="Toronto")["city"] == "Toronto"
print(make_payload("Alex", city="Toronto"))

print("OK")
