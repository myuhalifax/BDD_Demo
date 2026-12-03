using Microsoft.Playwright;
using System.Threading.Tasks;

namespace BDD_Demo.Pages
{
    /// <summary>
    /// Page Object for the login page (the-internet.herokuapp.com/login).
    /// All locators for this page live here and only here. Steps never touch
    /// a selector directly — they call these methods instead. If the page
    /// markup changes, only this class changes.
    /// </summary>
    public class LoginPage
    {
        private readonly IPage _page;

        public LoginPage(IPage page)
        {
            _page = page;
        }

        // Locators: private, visible only inside this class.
        private ILocator UsernameInput => _page.Locator("#username");
        private ILocator PasswordInput => _page.Locator("#password");
        private ILocator LoginButton => _page.Locator("button[type='submit']");
        private ILocator SuccessFlash => _page.Locator(".flash.success");
        private ILocator ErrorFlash => _page.Locator(".flash.error");

        public async Task GoToAsync()
        {
            await _page.GotoAsync("https://the-internet.herokuapp.com/login");
        }

        public async Task LoginAsync(string username, string password)
        {
            await UsernameInput.FillAsync(username);
            await PasswordInput.FillAsync(password);
            await LoginButton.ClickAsync();
        }

        public async Task WaitForSecureUrlAsync()
        {
            await _page.WaitForURLAsync("**/secure", new PageWaitForURLOptions { Timeout = 60000 });
        }

        public async Task<string?> GetSuccessMessageAsync()
        {
            return await SuccessFlash.TextContentAsync();
        }

        public async Task<string?> GetErrorMessageAsync()
        {
            await ErrorFlash.WaitForAsync(new LocatorWaitForOptions { Timeout = 60000 });
            return await _page.TextContentAsync(".flash.error");
        }
    }
}
