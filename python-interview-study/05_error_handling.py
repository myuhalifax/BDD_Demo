"""05 Error handling. Run me."""


def safe_int(text):
    try:
        return int(text)
    except (ValueError, TypeError):
        return None


assert safe_int("42") == 42
assert safe_int("abc") is None
assert safe_int(None) is None

# else / finally
events = []
try:
    value = int("7")
except ValueError:
    events.append("except")
else:
    events.append("else")
finally:
    events.append("finally")
assert events == ["else", "finally"]

events = []
try:
    value = int("nope")
except ValueError as e:
    events.append(f"except: {e}")
finally:
    events.append("finally")
assert events[-1] == "finally" and events[0].startswith("except")

# Raising your own, and catching it (negative-test pattern)
def require_ok(status):
    if status != 200:
        raise ValueError(f"expected 200, got {status}")
    return True


assert require_ok(200) is True
raised = False
try:
    require_ok(500)
except ValueError:
    raised = True
assert raised, "require_ok(500) should have raised"

# Dict access: KeyError vs .get
user = {"name": "Alex"}
try:
    user["email"]
    raise AssertionError("should not reach here")
except KeyError:
    pass
assert user.get("email") is None

# Assert with message = readable failure
status = 200
assert status == 200, f"expected 200, got {status}"

print("OK")
