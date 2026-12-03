# BDD_Demo

A minimal behavior-driven (BDD) test automation demo in **C# + SpecFlow + Gherkin** — showing how business-readable scenarios map to executable test steps.

## What's inside

Five layers, top to bottom:

- `Features/` — Gherkin scenarios (Given / When / Then), business-readable
- `Steps/` — C# step definitions binding Gherkin steps to page objects
- `Pages/` — Page Objects: all locators and page methods live here, steps never touch a selector directly
- `Data/` — test data only: URLs, timeouts, expected messages — separate from business logic; `Environments.cs` holds the four environments (Dev / Test / Staging / UAT), picked with the `TEST_ENV` environment variable, default Test
- `Core/` — framework plumbing: `Hooks.cs` starts one fresh browser per scenario and tears it down afterwards

## Tech stack

- .NET 9 + C#
- SpecFlow 3.9.58 — BDD framework, Gherkin scenarios
- SpecFlow.NUnit 3.9.58 — SpecFlow runner for NUnit
- NUnit 3.14.0 — test framework
- Microsoft.Playwright 1.55.0 — browser automation (Chromium)
- FluentAssertions 6.10.0 — assertions
- Microsoft.NET.Test.Sdk 17.6.0 — test platform
- Test site: `the-internet.herokuapp.com`

## Prerequisites

Clone and run — nothing else to install by hand:

- **.NET 9 SDK** (install once from [dotnet.microsoft.com/download](https://dotnet.microsoft.com/download); check with `dotnet --version`)
- **Nothing else.** On the first build, NuGet packages (SpecFlow, Playwright, NUnit) download automatically. The Playwright browser is installed once with the command below.

You do **not** need:

- No SpecFlow Visual Studio extension (optional; only adds syntax highlighting for `.feature` files)
- No WebDriver / ChromeDriver install (SeleniumDemo downloads its driver automatically; the BDD suite uses Playwright, not Selenium)
- No Google Chrome for the BDD tests (Playwright brings its own Chromium; Chrome is only needed for the SeleniumDemo tests)

## Run locally

Clone the repo, then from the repo root:

```bash
# One time only: install the Playwright browser used by the BDD tests
dotnet tool install --global Microsoft.Playwright.CLI
playwright install chromium

# Run the BDD test suite
dotnet test
```

Works the same in Visual Studio and VS Code — both run the same `dotnet test`
command. In Visual Studio, open `BDD_Demo.csproj` (not just the folder) so
Test Explorer picks the tests up; the SpecFlow for Visual Studio 2022
extension is optional and only affects editing `.feature` files.

Practice code in this repo:

```bash
# C# language practice (console program)
dotnet run --project CSharpPractice

# Selenium practice tests (needs Chrome; ChromeDriver is downloaded automatically)
dotnet test SeleniumDemo
```

## Why this exists

Built while evaluating BDD tooling (SpecFlow / Playwright) — a compact reference for structuring Gherkin features, step bindings, and test runs in a .NET pipeline. Mirrors the BDD approach (SpecFlow / Cucumber) from my professional QA work.

## Troubleshooting

Hit a setup problem? See [TROUBLESHOOTING.md](TROUBLESHOOTING.md) — it covers
the real issues found on a fresh machine (no Build menu, no tests in Test
Explorer, CS0246/CS0579 errors, missing Playwright browser, feature steps not
linking to step definitions, flaky login waits).

## Playwright quick start

New to Playwright? See [PLAYWRIGHT_QUICKSTART.md](PLAYWRIGHT_QUICKSTART.md)
— core classes, locators, auto-waiting, assertions, timeouts, contexts,
network interception, debugging, and how it compares to Selenium.

## Then steps — how verification works

Want to understand the `Then` module? See
[THEN_STEPS_GUIDE.md](THEN_STEPS_GUIDE.md) — what a `Then` step does, the
key classes and methods, a walkthrough of the real login verification code,
and the two lessons learned from real failures.
