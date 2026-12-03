# Then Steps — How Verification Works (Playwright + SpecFlow)

A learning guide to the `Then` module in this repo, built around the actual
code in `Steps/LoginSteps.cs`.

## What a Then step does

A `Then` step has exactly one job: **find the key element on the page, read
the result, and assert on it**.

```
Locate element  →  Read the result  →  Assert (Assertion)
```

`Given` sets up state, `When` performs an action, `Then` proves the outcome.
`Then` never clicks buttons or fills forms — it only observes and verifies.

## 1. The most important classes and methods in Then

| Class / Method | What it does | How it is used in this repo |
|---|---|---|
| `IPage` | The page object | Operates on the current web page |
| `ILocator` | An element locator object | Locates the success or error flash message |
| `Page.Locator()` | Locates an element | Finds `.flash.success` / `.flash.error` |
| `Locator.WaitForAsync()` | Waits for an element to appear | Waits for the error flash to appear |
| `Page.WaitForURLAsync()` | Waits for the URL to change | Waits for navigation to `**/secure` |
| `Locator.TextContentAsync()` | Reads text from the page | Reads the flash message text |
| `Should().Contain()` | Assertion (FluentAssertions) | Verifies the message says "You logged into a secure area!" |
| `string.Contains()` | String check | Checks whether `result` contains `"not"` |

## 2. Walkthrough of the actual code

The `Then` step in `Steps/LoginSteps.cs`:

```csharp
[Then(@"I should (.*) the secure area")]
public async Task ThenIShouldSeeTheSecureArea(string result)
{
    if (result.Contains("not"))
    {
        // Login failed
        var errorMessage = await LoginPage.GetErrorMessageAsync();
        errorMessage.Should().Contain(TestData.InvalidUsernameMessage);
    }
    else
    {
        // Login succeeded
        await LoginPage.WaitForSecureUrlAsync();
        var successMessage = await LoginPage.GetSuccessMessageAsync();
        successMessage.Should().Contain(TestData.SuccessMessage);
    }
}
```

The step itself holds no selectors and no hardcoded data — it calls the
`LoginPage` page object (`Pages/LoginPage.cs`), which owns the locators
(`.flash.success`, `.flash.error`) and the waits, while the expected
messages live in `Data/TestData.cs`. If the page markup changes, only the
page object changes; if an expected message changes, only the data class
changes.

### Part 1: decide success or failure

`result` comes from the Feature file — it is `"see"` for the success
scenario and `"not see"` for the failure scenario:

```gherkin
Then I should see the secure area        # result = "see"
Then I should not see the secure area    # result = "not see"
```

The check for `"not"` comes **first**, on purpose. `"not see"` also contains
`"see"`, so testing for `"see"` first would send the failed-login scenario
down the success branch, where it would wait forever for `/secure` and time
out. That exact bug happened here and was fixed by reordering the check.

### Part 2: the success branch — locate, read, assert

1. **Wait:** `LoginPage.WaitForSecureUrlAsync()` — waits for the browser to
   navigate to the secure area after login (inside: `WaitForURLAsync`
   with a 60-second timeout).
2. **Locate + read:** `LoginPage.GetSuccessMessageAsync()` — finds the green
   success banner (`.flash.success`) and reads its text.
3. **Assert:** `successMessage.Should().Contain("You logged into a secure area!")`
   — FluentAssertions verifies the expected text is present.

### Part 3: the failure branch — locate, read, assert

1. **Wait + read:** `LoginPage.GetErrorMessageAsync()` — waits for the red
   error banner (`.flash.error`) to appear, then reads its text. A wrong
   login never navigates, so there is no URL to wait for.
2. **Assert:** `errorMessage.Should().Contain("Your username is invalid!")`.

Notice the symmetry: both branches follow the same three moves —
**wait → locate/read → assert**. Only the element and the expected text
change.

## 3. Two lessons from real failures

**Lesson 1 — check the negative first.** When one input string contains
another (`"not see"` contains `"see"`), test for the more specific case
(`"not"`) first. A wrong branch means waiting for something that will never
happen.

**Lesson 2 — wait for a state, never assume it.** The demo site
(`the-internet.herokuapp.com`) runs on a free tier and can be slow, so the
waits here use a 60-second timeout instead of the 30-second default. The
rule: wait for the URL or the element with an explicit timeout; never use
`Thread.Sleep` to guess when the page is ready.

## 4. Then vs Given vs When

| Step | Job | Example in this repo |
|---|---|---|
| `Given` | Set up state | Navigate to the login page |
| `When` | Perform an action | Fill in username/password, click submit |
| `Then` | Prove the outcome | Wait for the page, read the flash, assert the text |

If a step clicks or types, it belongs in `When`. If it reads and asserts, it
belongs in `Then`.

## Further reading

- [PLAYWRIGHT_QUICKSTART.md](PLAYWRIGHT_QUICKSTART.md) — core classes,
  locators, auto-waiting, assertions, timeouts
- [TROUBLESHOOTING.md](TROUBLESHOOTING.md) — the real failures behind the
  lessons above (flaky login wait, `CS0579`, missing browser)
