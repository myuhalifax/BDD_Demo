using Microsoft.Playwright;
using System.Threading.Tasks;
using BDD_Demo.Data;

namespace BDD_Demo.Pages
{
    /// <summary>
    /// Page Object for the checkboxes page
    /// (the-internet.herokuapp.com/checkboxes).
    /// All locators for this page live here and only here.
    /// </summary>
    public class CheckboxesPage
    {
        private readonly IPage _page;

        public CheckboxesPage(IPage page)
        {
            _page = page;
        }

        // Locators: private, visible only inside this class.
        private ILocator FirstCheckbox => _page.Locator("input[type='checkbox']").Nth(0);
        private ILocator SecondCheckbox => _page.Locator("input[type='checkbox']").Nth(1);

        public async Task GoToAsync()
        {
            await _page.GotoAsync(TestData.BaseUrl + TestData.CheckboxesPagePath);
        }

        public async Task CheckFirstAsync()
        {
            await FirstCheckbox.CheckAsync();
        }

        public async Task UncheckSecondAsync()
        {
            await SecondCheckbox.UncheckAsync();
        }

        public async Task<bool> IsFirstCheckedAsync()
        {
            return await FirstCheckbox.IsCheckedAsync();
        }

        public async Task<bool> IsSecondCheckedAsync()
        {
            return await SecondCheckbox.IsCheckedAsync();
        }
    }
}
