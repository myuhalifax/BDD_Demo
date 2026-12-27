"""06 Files and JSON. Run me. Uses a temp folder, cleans up after itself."""

import csv
import json
import tempfile
from pathlib import Path

payload = {"name": "Alex", "city": "Toronto", "tags": ["smoke", "api"],
           "active": True, "score": None}

# String pair: dumps / loads (s = string)
text = json.dumps(payload)
assert isinstance(text, str)
assert json.loads(text) == payload
pretty = json.dumps(payload, indent=2)
print(pretty)

with tempfile.TemporaryDirectory() as tmp:
    folder = Path(tmp)

    # File pair: dump / load
    json_path = folder / "user.json"
    with open(json_path, "w", encoding="utf-8") as f:
        json.dump(payload, f, indent=2)
    with open(json_path, encoding="utf-8") as f:
        assert json.load(f) == payload

    # Plain text: write, read, iterate lines
    txt_path = folder / "log.txt"
    with open(txt_path, "w", encoding="utf-8") as f:
        f.write("line one\nline two\n")
    with open(txt_path, encoding="utf-8") as f:
        lines = [line.strip() for line in f]
    assert lines == ["line one", "line two"]

    # Append mode
    with open(txt_path, "a", encoding="utf-8") as f:
        f.write("line three\n")
    assert txt_path.read_text(encoding="utf-8").count("\n") == 3

    # CSV round trip
    csv_path = folder / "users.csv"
    rows = [{"name": "Alex", "city": "Toronto"},
            {"name": "Sam", "city": "Ottawa"}]
    with open(csv_path, "w", newline="", encoding="utf-8") as f:
        writer = csv.DictWriter(f, fieldnames=["name", "city"])
        writer.writeheader()
        writer.writerows(rows)
    with open(csv_path, newline="", encoding="utf-8") as f:
        assert list(csv.DictReader(f)) == rows

print("OK")
