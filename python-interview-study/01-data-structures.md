# 01 Data Structures: list, tuple, dict, set

Run: `python3 01_data_structures.py`

## What it is

Four containers cover almost everything in QA Python:

| Type | Ordered? | Changeable? | Duplicates? | Typical QA use |
|---|---|---|---|---|
| `list` | yes | yes | yes | test cases, rows, IDs in order |
| `tuple` | yes | no | yes | fixed record, multiple return values, dict key |
| `dict` | yes (insertion) | yes | keys unique | JSON objects, config, expected vs actual |
| `set` | no | yes | no | dedup, missing/extra reconciliation |

## Syntax refresher

```python
ids = [101, 102, 103]              # list
ids.append(104); ids.extend([105, 106]); ids.remove(102)
ids[0], ids[-1], ids[1:3]          # first, last, slice (end excluded)
len(ids), 103 in ids, ids.count(103), ids.index(103)

point = (10, 20)                   # tuple: unpack it
x, y = point

user = {"name": "Alex", "city": "Toronto"}   # dict, like a JSON object
user["name"]                       # KeyError if missing
user.get("email", "n/a")           # safe: default instead of crash
user.setdefault("role", "tester")  # set only if absent
user.keys(), user.values(), user.items()

tags = {"smoke", "api", "smoke"}   # set: duplicates vanish -> {"smoke", "api"}
a - b   # in a, not in b (missing)     a & b  # in both
a | b   # in either                    a ^ b  # in exactly one
```

Comprehensions — build a collection in one line:

```python
squares = [n * n for n in range(5)]              # [0, 1, 4, 9, 16]
evens   = [n for n in range(10) if n % 2 == 0]   # filter with if
by_id   = {u["id"]: u["name"] for u in users}    # dict comprehension
unique  = {n % 3 for n in range(10)}             # set comprehension {0, 1, 2}
```

Slicing: `seq[start:stop:step]`, stop excluded. `seq[::-1]` reverses,
`seq[:3]` first three, `seq[-3:]` last three, `seq[::2]` every second.

Dedup, both ways interviewers ask for:

```python
list(set(ids))                     # fast, but order is lost
seen, out = set(), []
for i in ids:                      # keeps first-seen order
    if i not in seen:
        seen.add(i); out.append(i)
```

## Interview Q&A

**Q: list vs tuple?** List is mutable (append, sort in place); tuple is
immutable, so it can be a dict key / set member and signals "fixed record".

**Q: Why is `x in some_set` faster than `x in some_list`?** A set hashes the
value and jumps straight to its slot; a list scans item by item. With
10,000 IDs that is the difference between instant and a visible pause.

**Q: How do you find records in source but missing in target?**
`set(source) - set(target)`. Same idea as SQL `LEFT JOIN ... WHERE
target.id IS NULL`. Reverse it for extra records. See topic 08.

**Q: `dict["k"]` vs `dict.get("k")`?** Brackets raise `KeyError` when the
key is absent — good when absence is a bug. `.get` returns `None` (or your
default) — good when absence is expected, e.g. optional JSON fields.

**QA angle:** an API response is a dict of lists of dicts. Fluency here —
`.get` with defaults, comprehensions to pull one field out of every row,
sets to compare ID lists — is most of response validation.

## Try it

Given `expected = [1, 2, 3, 4]` and `actual = [2, 3, 3, 5]`, write code that
prints missing, extra, and duplicated IDs. (Answer pattern: topic 08.)
