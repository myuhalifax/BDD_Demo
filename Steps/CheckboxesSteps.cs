using TechTalk.SpecFlow;
using Microsoft.Playwright;
using System.Threading.Tasks;
using FluentAssertions;
using BDD_Demo.Pages;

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

        // The page object for this feature. Steps talk to the page object,
        // never to selectors directly.
        private CheckboxesPage CheckboxesPage => new CheckboxesPage(Page);

        [Given(@"I navigate to the herokuapp checkboxes page")]
        public async Task GivenINavigateToTheHerokuappCheckboxesPage()
        {
            await CheckboxesPage.GoToAsync();
        }

        [When(@"I check the first checkbox")]
        public async Task WhenICheckTheFirstCheckbox()
        {
            await CheckboxesPage.CheckFirstAsync();
        }

        [Then(@"the first checkbox should be checked")]
        public async Task ThenTheFirstCheckboxShouldBeChecked()
        {
            var isChecked = await CheckboxesPage.IsFirstCheckedAsync();
            isChecked.Should().BeTrue();
        }

        [When(@"I uncheck the second checkbox")]
        public async Task WhenIUncheckTheSecondCheckbox()
        {
            await CheckboxesPage.UncheckSecondAsync();
        }

        [Then(@"the second checkbox should not be checked")]
        public async Task ThenTheSecondCheckboxShouldNotBeChecked()
        {
            var isChecked = await CheckboxesPage.IsSecondCheckedAsync();
            isChecked.Should().BeFalse();
        }
    }
}
