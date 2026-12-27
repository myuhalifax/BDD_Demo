# 03 Functions

Run: `python3 03_functions.py`

## What it is

A function packages steps you repeat: build a payload, call an endpoint,
check a response. This note covers how arguments work and one famous trap.

## Syntax refresher

```python
def greet(name, city="Toronto"):        # default value
    return f"{name} from {city}"

greet("Alex")                           # uses default
greet("Alex", city="Ottawa")            # keyword argument

def total(*args):                       # any number of positional args -> tuple
    return sum(args)
total(1, 2, 3)                          # 6

def show(**kwargs):                     # any keyword args -> dict
    return kwargs
show(status=200, ok=True)               # {"status": 200, "ok": True}

def check(resp):                        # return multiple values = tuple
    return resp["status"], resp["ok"]
status, ok = check({"status": 200, "ok": True})

square = lambda n: n * n                # tiny one-line function
sorted(users, key=lambda u: u["name"])  # lambda's main job: sort keys
```

Scope basics: variables created inside a function stay inside. Reading a
global is fine; assigning creates a local unless you declare `global`
(rarely a good idea — pass values in, return values out).

## The mutable default trap

```python
def add_item(item, bucket=[]):   # BUG: same list reused every call
    bucket.append(item)
    return bucket
add_item("a")                    # ["a"]
add_item("b")                    # ["a", "b"]  <- surprise

def add_item(item, bucket=None): # fix: None sentinel, create inside
    if bucket is None:
        bucket = []
    bucket.append(item)
    return bucket
```

Defaults are evaluated once, when the function is defined — not per call.

## Common questions

**Q: `*args` vs `**kwargs`?** `*args` collects extra positional arguments
into a tuple; `**kwargs` collects extra keyword arguments into a dict.
Together they let a wrapper accept and forward anything:
`def wrapper(*args, **kwargs): return real(*args, **kwargs)`.

**Q: What does a function with no `return` give back?** `None`.

**Q: When is lambda appropriate?** Short throwaway functions, mainly
`key=` for sorting. Anything with logic or reuse gets a named `def`.

**QA angle:** helper functions are how test code stays readable —
`build_user_payload(name, city)`, `assert_status(resp, 200)`. Defaults make
the common case one argument; kwargs carry the variations.

## Try it

Write `make_payload(name, role="tester", **extra)` returning a dict that
merges name, role, and any extra fields.
