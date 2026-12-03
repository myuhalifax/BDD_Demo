using TechTalk.SpecFlow;
using Microsoft.Playwright;
using System.Threading.Tasks;
using FluentAssertions;
using BDD_Demo.Data;
using BDD_Demo.Pages;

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

        // The page object for this feature. Steps talk to the page object,
        // never to selectors directly.
        private LoginPage LoginPage => new LoginPage(Page);

        [Given(@"I navigate to the herokuapp login page")]
        public async Task GivenINavigateToTheHerokuappLoginPage()
        {
            await LoginPage.GoToAsync();
        }

        [When(@"I enter username '(.*)' and password '(.*)'")]
        public async Task WhenIEnterUsernameAndPassword(string username, string password)
        {
            // Test data also travels in the context box, so later steps can read it.
            _scenarioContext.Set(username, "Username");
            _scenarioContext.Set(password, "Password");

            await LoginPage.LoginAsync(username, password);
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
            // No browser cleanup here — Hooks.AfterScenario closes it.
        }
    }
}
