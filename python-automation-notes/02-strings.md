# 02 Strings

Run: `python3 02_strings.py`

## What it is

Strings are immutable sequences of characters. Every method returns a new
string; the original never changes. In QA work strings are log lines,
payloads, URLs, and expected messages.

## Syntax refresher

```python
name, city = "Alex", "Toronto"
msg = f"User {name} from {city}"        # f-string: the modern default
msg = f"Total: {19.9 * 3:.2f}"          # format: 2 decimals -> 59.70
msg = f"{42:05d}"                       # zero-pad -> 00042

"  hello  ".strip()                     # "hello" (also lstrip/rstrip)
"a,b,c".split(",")                      # ["a", "b", "c"]
"one two".split()                       # split on any whitespace
",".join(["a", "b", "c"])               # "a,b,c" - join takes a list
"error: timeout".startswith("error")    # True
"report.pdf".endswith(".pdf")           # True
"Status: PASS".lower() / .upper()       # case-insensitive compares
"hello world".replace("world", "QA")    # "hello QA"
"abcabc".count("a")                     # 2
"key=value".partition("=")              # ("key", "=", "value")
"42".isdigit(), int("42"), str(42)      # check, then convert
len("hello"), "ell" in "hello"          # 5, True
"hello"[::-1]                           # "olleh" (slice reverse)
```

Building JSON-ish text: prefer `json.dumps` (topic 06) over string
concatenation — it escapes quotes correctly. Use f-strings for logs and
assertion messages:

```python
assert status == 200, f"expected 200, got {status} for {url}"
```

## Common questions

**Q: Are strings mutable?** No. `s[0] = "H"` raises `TypeError`. Build a new
string instead (`"H" + s[1:]`, replace, join).

**Q: split vs partition?** `split` cuts at every separator and returns a
list; `partition` cuts at the first separator and returns a 3-tuple — handy
for `key=value` log lines.

**Q: How do you check a message contains a word, case-insensitively?**
`"timeout" in log.lower()`.

**QA angle:** parsing a log line is usually `strip` + `split`/`partition`;
building a readable failure message is an f-string. Both show up daily.

## Try it

Parse `"2026-12-27 ERROR payment timeout"` into date, level, and message
with one `split` call. (Hint: `split(maxsplit=2)`.)
