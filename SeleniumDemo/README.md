# Selenium Demo

Selenium WebDriver + C# + NUnit demo, using the same test site as BDD_Demo
(the-internet.herokuapp.com/login), so you can compare it with the Playwright approach.

## Structure

- `Pages/LoginPage.cs` — Page Object Model: locators are private, only methods are exposed
- `Tests/LoginTests.cs` — 3 tests: successful login, failed login, page load
- `Tests/BrowserOperationsTests.cs` — 11 common operations: JS scroll to bottom, JS scroll to element, window switching, iframe, Alert/Confirm/Prompt dialogs, in-page modal, dropdown, hover, screenshot
- `Tests/ExplicitWaitTests.cs` — explicit waits: wait for an element to appear, wait for text to change, wait for an element to be clickable, DefaultWait with custom polling (the C# version of FluentWait)

## How to run (Visual Studio)

1. Open `SeleniumDemo.csproj`
2. Test → Run All Tests
3. Selenium 4.6+ ships Selenium Manager, which downloads the matching ChromeDriver automatically — no manual install needed

## Key points

- Explicit waits: `WebDriverWait` + `ExpectedConditions`; never use `Thread.Sleep`
- For a flaky test, check three things in order: waits → locators → test data
- Page Object Model: when the page structure changes, only one class changes — not fifty tests
