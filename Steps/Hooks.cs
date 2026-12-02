using Microsoft.Playwright;
using System.Threading.Tasks;
using TechTalk.SpecFlow;

namespace BDD_Demo.Steps
{
    /// <summary>
    /// Scenario lifecycle: one fresh browser per scenario.
    ///
    /// ScenarioContext is the per-scenario data box. SpecFlow creates a new
    /// ScenarioContext for every scenario, so the browser (IPlaywright,
    /// IBrowser, IBrowserContext, IPage) stored here belongs to that scenario
    /// only. Step classes read the driver from the context instead of
    /// creating their own, so all steps in one scenario share the same
    /// browser — and no state leaks into the next scenario.
    /// </summary>
    [Binding]
    public class Hooks
    {
        private readonly ScenarioContext _scenarioContext;

        public Hooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario]
        public async Task BeforeScenario()
        {
            var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();

            // The real browser object lives in the context box from here on.
            _scenarioContext.Set(playwright, "Playwright");
            _scenarioContext.Set(browser, "Browser");
            _scenarioContext.Set(context, "BrowserContext");
            _scenarioContext.Set(page, "Page");
        }

        [AfterScenario]
        public async Task AfterScenario()
        {
            // Tear down in reverse order; each scenario cleans up after itself.
            if (_scenarioContext.TryGetValue("Page", out IPage? page) && page != null)
                await page.CloseAsync();
            if (_scenarioContext.TryGetValue("BrowserContext", out IBrowserContext? context) && context != null)
                await context.CloseAsync();
            if (_scenarioContext.TryGetValue("Browser", out IBrowser? browser) && browser != null)
                await browser.CloseAsync();
            if (_scenarioContext.TryGetValue("Playwright", out IPlaywright? playwright) && playwright != null)
                playwright.Dispose();
        }
    }
}
