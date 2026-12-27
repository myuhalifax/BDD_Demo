# 05 Error Handling

Run: `python3 05_error_handling.py`

## What it is

Errors are information. In testing you catch the expected ones (a 404, a
timeout), let the unexpected ones fail loudly, and always clean up.

## Syntax refresher

```python
try:
    value = int("42")
except ValueError as e:          # specific error, named e
    print(f"bad number: {e}")
else:
    print("no error")            # runs only if try succeeded
finally:
    print("always runs")         # cleanup: close file, release lock

raise ValueError("status must be 200")   # raise your own

assert status == 200, f"got {status}"    # assert with a message
```

Common exceptions to recognize: `KeyError` (dict key), `IndexError` (list
position), `TypeError` (wrong type), `ValueError` (right type, bad value),
`FileNotFoundError`, `ZeroDivisionError`.

Catch specific exceptions, not bare `except:` — a bare catch hides real bugs,
including typos in your own test code.

## Common questions

**Q: try/except/else/finally — when does each run?** `try` always;
`except` only on a matching error; `else` only when no error; `finally`
always, even on `return`. Use `finally` (or `with`, topic 06) for cleanup.

**Q: assert vs raise?** `assert` checks a condition you believe is true —
the backbone of test verification. `raise` signals an error to the caller.
In pytest, a failed assert is a failed test with your message attached.

**Q: How do you test that code raises?** In pytest:
`with pytest.raises(ValueError): do_bad_thing()`. Without pytest, try/except
and assert the exception happened (shown in the `.py` file).

**QA angle:** negative testing is error handling on purpose — send the bad
payload, assert the 400 and the error message, and make sure the test itself
does not swallow the failure it was looking for.

## Try it

Write `safe_int(text)` returning the int, or `None` if conversion fails.
