"""08 Common interview coding questions, worked. Run me."""

from collections import Counter


def dedup(items):
    """Remove duplicates, keep first-seen order. One pass."""
    seen, out = set(), []
    for item in items:
        if item not in seen:
            seen.add(item)
            out.append(item)
    return out


assert dedup([3, 1, 3, 2, 1]) == [3, 1, 2]
assert sorted(set([3, 1, 3, 2, 1])) == [1, 2, 3]


def duplicates(items):
    return sorted(item for item, n in Counter(items).items() if n > 1)


assert duplicates([1, 2, 2, 3, 3, 3, 4]) == [2, 3]
assert duplicates([1, 2, 3]) == []


def reconcile(source_ids, target_ids):
    """Return (missing in target, extra in target)."""
    source, target = set(source_ids), set(target_ids)
    return sorted(source - target), sorted(target - source)


missing, extra = reconcile([1, 2, 3, 4], [2, 3, 5])
assert (missing, extra) == ([1, 4], [5])
print(f"missing={missing} extra={extra}")

# Count occurrences, both ways
results = ["pass", "fail", "pass", "pass", "fail"]
assert Counter(results) == {"pass": 3, "fail": 2}
assert Counter(results).most_common(1) == [("pass", 3)]
manual = {}
for r in results:
    manual[r] = manual.get(r, 0) + 1
assert manual == {"pass": 3, "fail": 2}

# Reverse
assert "hello"[::-1] == "olleh"
assert [1, 2, 3][::-1] == [3, 2, 1]
assert list(reversed([1, 2, 3])) == [3, 2, 1]


def is_palindrome(text):
    cleaned = "".join(ch.lower() for ch in text if ch.isalnum())
    return cleaned == cleaned[::-1]


assert is_palindrome("Racecar")
assert is_palindrome("A man, a plan, a canal: Panama")
assert not is_palindrome("hello")


def two_sum(nums, target):
    """Indices of two numbers adding to target, or None. One pass."""
    seen = {}
    for i, n in enumerate(nums):
        if target - n in seen:
            return seen[target - n], i
        seen[n] = i
    return None


assert two_sum([2, 7, 11, 15], 9) == (0, 1)
assert two_sum([1, 2, 3], 99) is None


def flatten(nested):
    return [item for row in nested for item in row]


assert flatten([[1, 2], [3], [4, 5]]) == [1, 2, 3, 4, 5]
assert flatten([]) == []


def group_by(rows, key):
    groups = {}
    for row in rows:
        groups.setdefault(row[key], []).append(row)
    return groups


defects = [{"id": 1, "severity": "high"}, {"id": 2, "severity": "low"},
           {"id": 3, "severity": "high"}]
grouped = group_by(defects, "severity")
assert [d["id"] for d in grouped["high"]] == [1, 3]
assert len(grouped["low"]) == 1
print({k: len(v) for k, v in grouped.items()})

print("OK")
