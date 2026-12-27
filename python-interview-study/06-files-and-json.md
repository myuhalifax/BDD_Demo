# 06 Files and JSON

Run: `python3 06_files_and_json.py`

## What it is

Test data comes from files; evidence goes back to files. JSON is the API
world's native format, and Python dicts/lists map onto it directly.

## Syntax refresher

```python
with open("data.txt", encoding="utf-8") as f:   # with = auto-close
    text = f.read()                             # whole file
    # or: lines = f.readlines()                 # list of lines
    # or: for line in f: ...                    # one line at a time

with open("out.txt", "w", encoding="utf-8") as f:
    f.write("hello\n")
# modes: "r" read, "w" write (overwrite), "a" append
```

JSON — four functions, two pairs:

```python
import json
text = json.dumps({"name": "Alex"})   # dict -> JSON string
data = json.loads(text)               # JSON string -> dict
json.dump(data, open_file)            # dict -> file
data = json.load(open_file)           # file -> dict
json.dumps(data, indent=2)            # pretty-print for evidence/logs
```

Memory hook: the **s** means **string** (`dumps`/`loads`); no s means file.

Type mapping: JSON object <-> dict, array <-> list, string <-> str,
number <-> int/float, true/false <-> True/False, null <-> None.

CSV basics:

```python
import csv
with open("users.csv", newline="", encoding="utf-8") as f:
    rows = list(csv.DictReader(f))    # [{"name": "Alex", "city": "Toronto"}]
with open("users.csv", "w", newline="", encoding="utf-8") as f:
    writer = csv.DictWriter(f, fieldnames=["name", "city"])
    writer.writeheader()
    writer.writerows(rows)
```

## Interview Q&A

**Q: Why `with open(...)`?** It closes the file even if an error occurs
inside the block. Forgetting to close leaks handles and can lose buffered
writes.

**Q: `json.load` vs `json.loads`?** `load` reads from a file object,
`loads` parses a string (the s). Same pair for `dump`/`dumps`.

**Q: A response body is a string — how do you check a field?**
`data = json.loads(resp.text)` then `data["status"]`. With requests,
`resp.json()` does both steps (topic 09).

**QA angle:** load expected data from JSON, keep it separate from test code;
dump the actual response with `indent=2` into the failure evidence. That
separation is a sentence interviewers like to hear.

## Try it

Save `{"name": "Alex", "tags": ["smoke", "api"]}` to a file with indent=2,
read it back, and assert the tags survived the round trip.
