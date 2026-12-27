# Python Interview Study Library

A practical refresher for a QA engineer who already writes Python for API
testing (assembling JSON, calling REST APIs, validating responses) but wants
the everyday syntax and the common interview questions back at fingertip
level. Every topic pairs a short note with a runnable `.py` file.

Companion code: [`../python-api-tests/`](../python-api-tests/) — the pytest
API test module this library supports.

## How to study

Read the `.md`, then run the matching `.py`, then change one value and run it
again. Each file ends with interview Q&A and a "Try it" exercise. Answers are
in the notes — cover them, say your answer out loud, then check.

Suggested order (interview priority first):

| Order | Topic | Why it matters |
|---|---|---|
| 1 | [01 Data structures](01-data-structures.md) | Asked in almost every Python interview; core of data validation |
| 2 | [08 Coding questions](08-coding-questions.md) | The classic whiteboard set, QA-flavoured |
| 3 | [09 API testing Python](09-api-testing-python.md) | Your day job, in interview words |
| 4 | [02 Strings](02-strings.md) | Log parsing, payload building |
| 5 | [03 Functions](03-functions.md) | args/kwargs and the mutable-default trap |
| 6 | [06 Files and JSON](06-files-and-json.md) | Test data in, evidence out |
| 7 | [05 Error handling](05-error-handling.md) | try/except, assert, raising |
| 8 | [07 Iterators and sorting](07-iterators-and-sorting.md) | enumerate, zip, generators, key= |
| 9 | [04 OOP basics](04-oop-basics.md) | Light, interview level only |
| — | [CHEATSHEET](CHEATSHEET.md) | One page of most-forgotten syntax; review the morning of |

A one-week pace: days 1–2 topics 01+08, day 3 topic 09, day 4 topics 02+03,
day 5 topics 06+05, day 6 topics 07+04, day 7 cheat sheet + redo 08 from
memory.

## Run everything

```bash
cd python-interview-study
for f in 0*.py; do echo "== $f"; python3 "$f" || break; done
```

Each script prints what it demonstrates and asserts its own results, so a
clean run ends with `OK`. No network needed; the one live API call is
opt-in (see topic 09).

## Ground rules used in this library

- Synthetic data only (Alex, Toronto, example.com).
- Plain-words complexity ("checks each item once") before Big-O notation.
- Every claim is backed by code you can run.
