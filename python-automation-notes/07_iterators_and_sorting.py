"""07 Iterators, generators, sorting. Run me."""

numbered = [f"{i}:{name}" for i, name in enumerate(["Alex", "Sam"], start=1)]
assert numbered == ["1:Alex", "2:Sam"]

names, cities = ["Alex", "Sam"], ["Toronto", "Ottawa"]
assert dict(zip(names, cities)) == {"Alex": "Toronto", "Sam": "Ottawa"}
pairs = [(n, c) for n, c in zip(names, cities)]
assert pairs[0] == ("Alex", "Toronto")

assert list(range(5)) == [0, 1, 2, 3, 4]
assert list(range(1, 6)) == [1, 2, 3, 4, 5]
assert list(range(0, 10, 2)) == [0, 2, 4, 6, 8]

assert sum(n * n for n in range(5)) == 30
users = [{"name": "Alex", "active": True, "id": 1},
         {"name": "Sam", "active": False, "id": 2}]
assert any(u["active"] for u in users)
assert all(u["id"] > 0 for u in users)


def count_up(limit):
    n = 1
    while n <= limit:
        yield n
        n += 1


assert list(count_up(3)) == [1, 2, 3]
gen = count_up(2)
assert next(gen) == 1 and next(gen) == 2

# Sorting
assert sorted([3, 1, 2]) == [1, 2, 3]
nums = [3, 1, 2]
assert nums.sort() is None               # in place, returns None
assert nums == [1, 2, 3]

scored = [{"name": "Sam", "score": 80}, {"name": "Alex", "score": 95}]
by_score = sorted(scored, key=lambda u: u["score"], reverse=True)
assert [u["name"] for u in by_score] == ["Alex", "Sam"]
assert all(u["score"] >= 50 for u in scored)
assert sorted(["bbb", "a", "cc"], key=len) == ["a", "cc", "bbb"]

rows = [{"city": "Ottawa", "name": "Sam"}, {"city": "Ottawa", "name": "Alex"},
        {"city": "Toronto", "name": "Kim"}]
ordered = sorted(rows, key=lambda r: (r["city"], r["name"]))
assert [r["name"] for r in ordered] == ["Alex", "Sam", "Kim"]

# QA angle: compare expected vs actual row by row
expected, actual = [200, 201, 404], [200, 201, 404]
assert all(e == a for e, a in zip(expected, actual))

print("OK")
