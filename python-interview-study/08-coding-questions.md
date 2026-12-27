# 08 Common Interview Coding Questions

Run: `python3 08_coding_questions.py`

Each solution: approach in plain words, code, and how the work grows.
"Checks each item once" = linear, O(n). "For each item, scans all items" =
quadratic, O(n^2) — fine for 100 rows, painful for 100,000.

## 1. Remove duplicates, keep order

Approach: walk once, remember seen values in a set, keep first sightings.
Checks each item once.

```python
def dedup(items):
    seen, out = set(), []
    for item in items:
        if item not in seen:
            seen.add(item)
            out.append(item)
    return out
```

Order does not matter? `list(set(items))` is the one-liner.

## 2. Find duplicates

Approach: count occurrences; anything counted more than once is a duplicate.
`collections.Counter` does the counting.

```python
from collections import Counter
def duplicates(items):
    return [item for item, n in Counter(items).items() if n > 1]
```

## 3. Reconciliation: missing and extra (the data-validation classic)

Approach: sets subtract. Source minus target = missing; target minus
source = extra. Same logic as SQL LEFT JOIN both ways.

```python
def reconcile(source_ids, target_ids):
    source, target = set(source_ids), set(target_ids)
    return sorted(source - target), sorted(target - source)
```

## 4. Count occurrences

```python
Counter(["pass", "fail", "pass"])        # Counter({"pass": 2, "fail": 1})
Counter(words).most_common(1)            # the most frequent, with count
```

Manual version (if asked to avoid Counter): dict with `.get(k, 0) + 1`.

## 5. Reverse a string / list

```python
"hello"[::-1]        # "olleh"
[1, 2, 3][::-1]      # [3, 2, 1]
list(reversed([1, 2, 3]))
```

## 6. Palindrome check

Approach: normalize (lowercase, keep letters/digits), compare with reverse.

```python
def is_palindrome(text):
    cleaned = "".join(ch.lower() for ch in text if ch.isalnum())
    return cleaned == cleaned[::-1]
```

## 7. Two-sum basics

Find two numbers that add to a target. Approach: remember values seen so
far in a dict; for each number, ask "have I seen target minus this?"
Checks each item once, instead of trying every pair.

```python
def two_sum(nums, target):
    seen = {}
    for i, n in enumerate(nums):
        if target - n in seen:
            return seen[target - n], i
        seen[n] = i
    return None
```

## 8. Flatten a nested list

```python
def flatten(nested):
    return [item for row in nested for item in row]
# [[1, 2], [3], [4, 5]] -> [1, 2, 3, 4, 5]
```

Read the comprehension left to right: for each row, for each item in row.

## 9. Group by key

Approach: dict of lists; `setdefault` creates the bucket on first sight.

```python
def group_by(rows, key):
    groups = {}
    for row in rows:
        groups.setdefault(row[key], []).append(row)
    return groups
```

QA angle: group test results by status, defects by severity, rows by city —
then counts per group fall out with `len`.

## Interview Q&A

**Q: Your dedup is O(n) — why?** One pass, and set lookup does not slow
down as the set grows, so total work grows in step with the input.

**Q: When would you sort instead of using a set?** When order matters in
the output, or duplicates must be counted, not just detected. Sorting
costs a bit more (O(n log n)) but lines duplicates up next to each other.

## Try it

Redo questions 1, 3, and 9 from memory, out loud, as if explaining to an
interviewer. Those three carry the most QA weight.
