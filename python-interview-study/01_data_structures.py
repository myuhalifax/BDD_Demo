"""01 Data structures: list, tuple, dict, set. Run me."""

# --- list ---
ids = [101, 102, 103]
ids.append(104)
ids.extend([105, 106])
ids.remove(102)
assert ids == [101, 103, 104, 105, 106]
assert ids[0] == 101 and ids[-1] == 106
assert ids[1:3] == [103, 104]          # slice: end index excluded
assert ids[::-1] == [106, 105, 104, 103, 101]
assert 103 in ids and ids.count(103) == 1 and ids.index(104) == 2
print("list:", ids)

# --- tuple ---
point = (10, 20)
x, y = point                            # unpacking
assert (x, y) == (10, 20)
status, body = 200, {"ok": True}        # multiple values, one tuple
print("tuple:", point, "status:", status)

# --- dict (a JSON object) ---
user = {"name": "Alex", "city": "Toronto"}
assert user["name"] == "Alex"
assert user.get("email", "n/a") == "n/a"     # no KeyError
user.setdefault("role", "tester")
user.setdefault("role", "admin")             # already set: unchanged
assert user["role"] == "tester"
for key, value in user.items():
    print(f"  {key} = {value}")

# --- set ---
tags = {"smoke", "api", "smoke"}
assert tags == {"smoke", "api"}              # duplicate removed
source, target = {1, 2, 3, 4}, {2, 3, 5}
assert source - target == {1, 4}             # missing in target
assert target - source == {5}                # extra in target
assert source & target == {2, 3}             # in both
print("missing:", source - target, "extra:", target - source)

# --- comprehensions ---
assert [n * n for n in range(5)] == [0, 1, 4, 9, 16]
assert [n for n in range(10) if n % 2 == 0] == [0, 2, 4, 6, 8]
users = [{"id": 1, "name": "Alex"}, {"id": 2, "name": "Sam"}]
assert {u["id"]: u["name"] for u in users} == {1: "Alex", 2: "Sam"}
assert {n % 3 for n in range(10)} == {0, 1, 2}
names = [u["name"] for u in users]           # pull one field from every row
assert names == ["Alex", "Sam"]

# --- dedup, both ways ---
raw = [3, 1, 3, 2, 1, 4]
assert sorted(set(raw)) == [1, 2, 3, 4]      # fast, order lost
seen, ordered = set(), []
for item in raw:                             # keeps first-seen order
    if item not in seen:
        seen.add(item)
        ordered.append(item)
assert ordered == [3, 1, 2, 4]
print("dedup ordered:", ordered)

print("OK")
