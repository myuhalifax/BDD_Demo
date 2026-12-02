using TechTalk.SpecFlow;
using Microsoft.Playwright;
using System.Threading.Tasks;
using FluentAssertions;

namespace BDD_Demo.Steps
{
    [Binding]
    public class LoginSteps
    {
        private readonly ScenarioContext _scenarioContext;

        public LoginSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        // The shared browser for this scenario, taken from the context box.
        private IPage Page => _scenarioContext.Get<IPage>("Page");

        [Given(@"I navigate to the herokuapp login page")]
        public async Task GivenINavigateToTheHerokuappLoginPage()
        {
            await Page.GotoAsync("https://the-internet.herokuapp.com/login");
        }

        [When(@"I enter username '(.*)' and password '(.*)'")]
        public async Task WhenIEnterUsernameAndPassword(string username, string password)
        {
            // Test data also travels in the context box, so later steps can read it.
            _scenarioContext.Set(username, "Username");
            _scenarioContext.Set(password, "Password");

            await Page.Locator("#username").FillAsync(username);
            await Page.Locator("#password").FillAsync(password);
            await Page.Locator("button[type='submit']").ClickAsync();
        }

        [Then(@"I should (.*) the secure area")]
        public async Task ThenIShouldSeeTheSecureArea(string result)
        {
            // NOTE: check "not" first — "not see" also contains "see",
            // so testing for "see" first would send the failed-login
            // scenario down the success branch and time out.
            if (result.Contains("not"))
            {
                // Login failed
                await Page.Locator(".flash.error").WaitForAsync(new LocatorWaitForOptions { Timeout = 60000 });
                var errorMessage = await Page.TextContentAsync(".flash.error");
                errorMessage.Should().Contain("Your username is invalid!");
            }
            else
            {
                // Login succeeded
                await Page.WaitForURLAsync("**/secure", new PageWaitForURLOptions { Timeout = 60000 });
                var successMessage = await Page.Locator(".flash.success").TextContentAsync();
                successMessage.Should().Contain("You logged into a secure area!");
            }
            // No browser cleanup here — Hooks.AfterScenario closes it.
        }
    }
}
