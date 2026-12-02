using TechTalk.SpecFlow;
using Microsoft.Playwright;
using System.Threading.Tasks;
using FluentAssertions;

namespace BDD_Demo.Steps
{
    [Binding]
    public class CheckboxesSteps
    {
        private readonly ScenarioContext _scenarioContext;

        public CheckboxesSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        // The shared browser for this scenario, taken from the context box.
        private IPage Page => _scenarioContext.Get<IPage>("Page");

        [Given(@"I navigate to the herokuapp checkboxes page")]
        public async Task GivenINavigateToTheHerokuappCheckboxesPage()
        {
            await Page.GotoAsync("https://the-internet.herokuapp.com/checkboxes");
        }

        [When(@"I check the first checkbox")]
        public async Task WhenICheckTheFirstCheckbox()
        {
            await Page.Locator("input[type='checkbox']").Nth(0).CheckAsync();
        }

        [Then(@"the first checkbox should be checked")]
        public async Task ThenTheFirstCheckboxShouldBeChecked()
        {
            var isChecked = await Page.Locator("input[type='checkbox']").Nth(0).IsCheckedAsync();
            isChecked.Should().BeTrue();
        }

        [When(@"I uncheck the second checkbox")]
        public async Task WhenIUncheckTheSecondCheckbox()
        {
            await Page.Locator("input[type='checkbox']").Nth(1).UncheckAsync();
        }

        [Then(@"the second checkbox should not be checked")]
        public async Task ThenTheSecondCheckboxShouldNotBeChecked()
        {
            var isChecked = await Page.Locator("input[type='checkbox']").Nth(1).IsCheckedAsync();
            isChecked.Should().BeFalse();
        }
    }
}
