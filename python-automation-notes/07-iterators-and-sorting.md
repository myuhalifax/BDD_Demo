# 07 Iterators, Generators, Sorting

Run: `python3 07_iterators_and_sorting.py`

## What it is

The loop helpers that make Python code short: `enumerate`, `zip`, `range`,
generators with `yield`, and sorting with `key=`.

## Syntax refresher

```python
for i, name in enumerate(["Alex", "Sam"], start=1):
    print(i, name)                       # 1 Alex / 2 Sam

names, cities = ["Alex", "Sam"], ["Toronto", "Ottawa"]
for name, city in zip(names, cities):    # walk two lists together
    print(name, city)
dict(zip(names, cities))                 # {"Alex": "Toronto", ...}

range(5)          # 0 1 2 3 4
range(1, 6)       # 1 2 3 4 5   (stop excluded)
range(0, 10, 2)   # 0 2 4 6 8   (step)

sum(n * n for n in range(5))             # generator expression, no list built
any(u["active"] for u in users)          # True if at least one
all(u["id"] > 0 for u in users)          # True only if every one

def count_up(limit):                     # generator function
    n = 1
    while n <= limit:
        yield n                          # pause here, resume next call
        n += 1
list(count_up(3))                        # [1, 2, 3]
```

Sorting:

```python
sorted([3, 1, 2])                        # [1, 2, 3], new list
nums.sort()                              # in place, returns None
sorted(users, key=lambda u: u["name"])   # by field
sorted(users, key=lambda u: u["score"], reverse=True)   # descending
sorted(words, key=len)                   # by length
sorted(rows, key=lambda r: (r["city"], r["name"]))      # two keys
```

## Common questions

**Q: `sorted()` vs `.sort()`?** `sorted` returns a new list and works on any
iterable; `.sort()` rearranges the list in place and returns `None` — the
classic bug is `x = nums.sort()` leaving `x` as `None`.

**Q: What is a generator?** A function with `yield` that produces values one
at a time, pausing between them. Memory stays flat, so it suits large files
and result sets: process row by row instead of loading everything.

**Q: enumerate vs range(len(...))?** `enumerate` gives index and value
together; `range(len(x))` with `x[i]` is the older, clumsier spelling.
The difference matters in real code.

**QA angle:** `zip(expected, actual)` to compare row by row, `any`/`all`
for "at least one error" / "every status is 200", `sorted(..., key=)` to
line up two result sets before comparing.

## Try it

Sort `[{"name": "Sam", "score": 80}, {"name": "Alex", "score": 95}]` by
score descending, then check with `all` that every score is at least 50.
