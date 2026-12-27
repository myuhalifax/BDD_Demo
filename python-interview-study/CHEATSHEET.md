# Python Cheat Sheet — most-forgotten syntax

One page. Review the morning of the interview.

## Collections

```python
lst = [1, 2, 3]; lst.append(4); lst.extend([5]); lst.remove(2); lst.pop()
lst[0], lst[-1], lst[1:3], lst[::-1], len(lst), 2 in lst
tpl = (1, 2); a, b = tpl
d = {"k": "v"}; d["k"]; d.get("x", "default"); d.setdefault("x", [])
d.keys(); d.values(); d.items(); d.update({"a": 1})
s = {1, 2, 2}; s.add(3); a - b; a & b; a | b
[x * 2 for x in lst if x > 1]              # list comprehension
{k: v for k, v in d.items()}               # dict comprehension
sorted(lst); sorted(rows, key=lambda r: r["name"], reverse=True)
```

## Strings

```python
f"{name} scored {score:.1f}"               # f-string + format
"a,b".split(","); ",".join(lst); " x ".strip()
s.startswith("err"); s.endswith(".pdf"); s.lower(); s.replace("a", "b")
"key=value".partition("=")                 # ("key", "=", "value")
```

## Functions

```python
def f(a, b=1, *args, **kwargs): return a + b
lambda x: x * 2                            # mainly for key=
def g(): return 1, 2                       # tuple; unpack: a, b = g()
# mutable default trap: def f(x, bucket=None): bucket = bucket or []
```

## Loops and helpers

```python
for i, v in enumerate(lst, start=1): ...
for a, b in zip(list_a, list_b): ...
range(5); range(1, 6); range(0, 10, 2)
sum(x for x in lst); any(...); all(...); min(lst); max(lst)
from collections import Counter; Counter(lst).most_common(1)
```

## Errors, files, JSON

```python
try: ... except ValueError as e: ... finally: ...
raise ValueError("msg"); assert cond, "message"
with open("f.txt", encoding="utf-8") as f: text = f.read()
import json
json.dumps(data, indent=2); json.loads(text)     # s = string
json.dump(data, f); json.load(f)                 # file versions
```

## Classes

```python
class Client:
    def __init__(self, token): self.token = token
    def get(self, id): return {"id": id, "auth": self.token}
class Admin(Client): ...                   # inheritance
```

## API testing

```python
import requests
r = requests.get(url, headers={"Authorization": "Bearer T"}, timeout=10)
r = requests.post(url, json=payload, timeout=10)
r.status_code; r.json(); r.text
assert r.status_code == 201, f"got {r.status_code}: {r.text}"
# pytest: def test_x(): ...  @pytest.fixture  @pytest.mark.parametrize(...)
```

## Interview one-liners

- Dedup keep order: seen-set walk. Order-free: `list(set(x))`.
- Missing/extra: `set(source) - set(target)` and the reverse.
- Duplicates: `[k for k, n in Counter(x).items() if n > 1]`.
- Group by: `groups.setdefault(row[key], []).append(row)`.
- Flatten: `[item for row in nested for item in row]`.
- Palindrome: clean it, compare with `[::-1]`.
