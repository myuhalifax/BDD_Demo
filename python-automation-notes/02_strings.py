"""02 Strings. Run me."""

name, city = "Alex", "Toronto"
assert f"User {name} from {city}" == "User Alex from Toronto"
assert f"Total: {19.9 * 3:.2f}" == "Total: 59.70"
assert f"{42:05d}" == "00042"

assert "  hello  ".strip() == "hello"
assert "a,b,c".split(",") == ["a", "b", "c"]
assert "one  two".split() == ["one", "two"]
assert ",".join(["a", "b", "c"]) == "a,b,c"
assert "error: timeout".startswith("error")
assert "report.pdf".endswith(".pdf")
assert "Status: PASS".lower() == "status: pass"
assert "hello world".replace("world", "QA") == "hello QA"
assert "abcabc".count("a") == 2
assert "key=value".partition("=") == ("key", "=", "value")
assert "42".isdigit() and int("42") == 42 and str(42) == "42"
assert len("hello") == 5 and "ell" in "hello"
assert "hello"[::-1] == "olleh"

# Immutable: methods return new strings
s = "hello"
s.upper()
assert s == "hello"

# Log parsing, QA style
line = "2026-12-27 ERROR payment timeout"
date, level, message = line.split(maxsplit=2)
assert (date, level, message) == ("2026-12-27", "ERROR", "payment timeout")
assert "timeout" in line.lower()
print(f"parsed: date={date} level={level} message={message!r}")

# Assertion message with context
status, url = 200, "https://example.com/users"
assert status == 200, f"expected 200, got {status} for {url}"

print("OK")
