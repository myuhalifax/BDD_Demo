# Playwright Quick Start (C# / .NET)

A compact reference for the Playwright used in this repo. Playwright is a
browser automation library from Microsoft — it drives Chromium, Firefox, and
WebKit through one API, in C#, TypeScript, Python, or Java. This guide covers
the C# (.NET) version.

## Install

```bash
# 1. Add the package (already referenced in BDD_Demo.csproj)
dotnet add package Microsoft.Playwright

# 2. Build once, then install the browser with the generated script
dotnet build
powershell -ExecutionPolicy Bypass -File .\bin\Debug\net9.0\playwright.ps1 install chromium
```

## The object hierarchy

Everything hangs off one chain. Learn it top to bottom:

```
Playwright  →  IBrowser  →  IBrowserContext  →  IPage  →  ILocator
(entry)       (Chromium)    (isolated session)    (tab)     (element)
```

| Class | What it is |
|---|---|
| `Playwright` | Entry point. `await Playwright.CreateAsync()` starts the driver. |
| `IBrowserType` | Launches a browser: `playwright.Chromium.LaunchAsync(...)`. |
| `IBrowser` | The browser process. One per launch; can open many contexts. |
| `IBrowserContext` | An isolated session (like an incognito window): own cookies, storage, permissions. Create a fresh one per test for isolation. |
| `IPage` | One tab inside a context. Most actions run here: navigate, click, fill, read text. |
| `ILocator` | A handle to an element (or several). Locators auto-wait and re-resolve — prefer them over `IElementHandle`. |
| `IFrame` | An iframe inside a page, reached via `Page.FrameLocator(...)`. |
| `IAPIRequestContext` | HTTP client for API calls, from `Playwright.APIRequest.NewContextAsync()`. |
| `IResponse` / `IRequest` | Results of network activity; useful for asserting API calls. |

## Minimal example

```csharp
using Microsoft.Playwright;

using var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
{
    Headless = true
});
var context = await browser.NewContextAsync();
var page = await context.NewPageAsync();

await page.GotoAsync("https://the-internet.herokuapp.com/login");
await page.Locator("#username").FillAsync("tomsmith");
await page.Locator("#password").FillAsync("SuperSecretPassword!");
await page.Locator("button[type='submit']").ClickAsync();
await page.WaitForURLAsync("**/secure");
```

## Locators — how to find elements

```csharp
page.GetByRole(AriaRole.Button, new() { Name = "Login" }); // by ARIA role + name
page.GetByText("Welcome");                                 // by visible text
page.GetByLabel("Username");                               // by form label
page.GetByTestId("submit-btn");                            // by data-testid
page.Locator("#username");                                 // CSS selector
page.Locator("xpath=//button[@type='submit']");            // XPath
page.Locator("input[type='checkbox']").Nth(0);             // first match
page.Locator("input[type='checkbox']").First;              // same as Nth(0)
```

Rules of thumb: prefer `GetByRole` / `GetByLabel` / `GetByTestId` — they are
resilient to markup changes. Use CSS for structure, XPath only when nothing
else fits. Locators are strict by default: if one matches more than one
element, the action fails instead of clicking the wrong thing — use
`.First`, `.Last`, or `.Nth(n)` to narrow it down.

## Auto-waiting — the big difference from Selenium

Playwright actions wait for the element to be ready before acting: visible,
stable, enabled, receiving events. There is no need for explicit waits in
most cases.

```csharp
// Locator-first: find the element, then act on it.
// (The page-level shortcuts like page.ClickAsync(selector) still exist,
// but locator-first is the current recommended style.)
await page.Locator("button[type='submit']").ClickAsync(); // waits for the button first
await page.Locator("#username").FillAsync("tomsmith");    // waits, clears, then types
```

When an explicit wait is needed, wait for a state, not a fixed sleep:

```csharp
await page.WaitForURLAsync("**/secure");                              // URL changed
await page.Locator(".flash.success").WaitForAsync();                   // element appeared
await page.WaitForLoadStateAsync(LoadState.NetworkIdle);               // network quiet
await page.WaitForFunctionAsync("() => window.myAppReady === true");   // custom condition
```

Never use `Thread.Sleep` / `Task.Delay` to wait for the page — that is the
number-one cause of flaky tests.

## Common actions

```csharp
await page.GotoAsync(url);
await page.Locator("button[type='submit']").ClickAsync();
await page.Locator("button[type='submit']").DblClickAsync();
await page.Locator("#username").FillAsync("text");              // input / textarea
await page.Locator("input[type='checkbox']").CheckAsync();      // checkbox / radio
await page.Locator("input[type='checkbox']").UncheckAsync();
await page.Locator("#dropdown").SelectOptionAsync("Option 2");  // <select> dropdown
await page.Locator("#username").PressAsync("Enter");
await page.Locator(".figure img").HoverAsync();
await page.ScreenshotAsync(new() { Path = "shot.png" });

string text = await page.Locator(selector).TextContentAsync();
string value = await page.Locator(selector).GetAttributeAsync("value");
bool checked_ = await page.Locator(selector).IsCheckedAsync();
bool visible = await page.Locator(selector).IsVisibleAsync();
```

## Assertions

```csharp
using Microsoft.Playwright; // Expect lives here

await Expect(page).ToHaveTitleAsync("The Internet");
await Expect(page).ToHaveURLAsync("**/secure");
await Expect(page.Locator(".flash.success")).ToBeVisibleAsync();
await Expect(page.Locator(".flash.success")).ToContainTextAsync("You logged into a secure area!");
await Expect(page.Locator("#username")).ToHaveValueAsync("tomsmith");
```

`Expect` assertions auto-retry until they pass or time out (default 5 s, or
set `Timeout` per assertion). This is the correct way to assert on anything
that appears after an action.

## Timeouts

| Setting | Default | What it covers |
|---|---|---|
| Action timeout | 30 s | One action (`ClickAsync`, `FillAsync`, …) |
| Navigation timeout | 30 s | `GotoAsync` |
| Expect timeout | 5 s | One `Expect(...)` assertion |
| Test timeout | none (NUnit) | The whole test — set it in your runner |

Override per call when the site is slow:

```csharp
await page.WaitForURLAsync("**/secure", new PageWaitForURLOptions { Timeout = 60000 });
await Expect(page.Locator(".flash")).ToBeVisibleAsync(new() { Timeout = 10000 });
```

## Browser contexts — isolation

A new context per test means no shared cookies, local storage, or login
state between tests. That is how `Steps/Hooks.cs` in this repo works: one
context and one page per scenario, closed in `[AfterScenario]`.

```csharp
var context = await browser.NewContextAsync(new BrowserNewContextOptions
{
    ViewportSize = new ViewportSize { Width = 1280, Height = 720 }
});
var page = await context.NewPageAsync();
```

## Network interception

```csharp
// Block images to speed up a run
await page.RouteAsync("**/*.{png,jpg,jpeg}", route => route.AbortAsync());

// Mock an API response
await page.RouteAsync("**/api/user", route => route.FulfillAsync(new RouteFulfillOptions
{
    Status = 200,
    Body = "{\"name\": \"Alex\"}"
}));
```

## Debugging

```csharp
// Slow every action down so you can watch it
await playwright.Chromium.LaunchAsync(new() { Headless = false, SlowMo = 500 });

// Trace: record everything, open it in the Trace Viewer afterwards
await context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true });
// ... run the test ...
await context.Tracing.StopAsync(new() { Path = "trace.zip" });
```

Other options: `PWDEBUG=1` environment variable opens the Playwright
Inspector; `page.PauseAsync()` drops a breakpoint in the Inspector;
`Video` recording can be enabled per context.

## Playwright vs Selenium (30-second version)

| | Playwright | Selenium WebDriver |
|---|---|---|
| Waits | Auto-waiting built in | Manual `WebDriverWait` needed |
| Driver setup | Browser downloaded by one command | ChromeDriver must match the browser version |
| Browsers | Chromium, Firefox, WebKit | Any, via drivers |
| Speed | Faster (single protocol, no HTTP round-trips) | Slower (HTTP-based protocol) |
| Locators | Role/text/label/testid + CSS/XPath | Mostly CSS/XPath |
| Network | Route/mock built in | Needs a proxy or extra tooling |
| Language runners | No official test runner for C# — use NUnit/MSTest | Same story: NUnit/MSTest/xUnit |

## C# notes

- There is **no official Playwright Test runner for C#** (unlike
  TypeScript). Use NUnit (this repo), MSTest, or xUnit, and manage the
  browser lifecycle in setup/teardown — see `Steps/Hooks.cs`.
- The API is fully async: every action returns a `Task`, so `await` it.
- `IPage` is the workhorse — most code touches the page and its locators,
  not the browser or context directly.
- Strict mode is on by default: a locator matching multiple elements throws
  instead of guessing. Narrow it with `.First`, `.Last`, or `.Nth(n)`.
