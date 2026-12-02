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

            await Page.FillAsync("#username", username);
            await Page.FillAsync("#password", password);
            await Page.ClickAsync("button[type='submit']");
        }

        [Then(@"I should (.*) the secure area")]
        public async Task ThenIShouldSeeTheSecureArea(string result)
        {
            if (result.Contains("see"))
            {
                // 登录成功
                await Page.WaitForURLAsync("**/secure");
                var successMessage = await Page.TextContentAsync(".flash.success");
                successMessage.Should().Contain("You logged into a secure area!");
            }
            else if (result.Contains("not"))
            {
                // 登录失败
                var errorMessage = await Page.TextContentAsync(".flash.error");
                errorMessage.Should().Contain("Your username is invalid!");
            }
            // No browser cleanup here — Hooks.AfterScenario closes it.
        }
    }
}
