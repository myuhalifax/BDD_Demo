using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumDemo.Pages;

// Page Object Model: one class per page, locators are private, only methods are exposed
// Why Page Object Model is good — say exactly this: when the page structure changes, only this one class changes, not fifty tests
public class LoginPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    // Locators: private, invisible from outside, only usable through methods
    private readonly By _usernameInput = By.Id("username");
    private readonly By _passwordInput = By.Id("password");
    private readonly By _loginButton = By.CssSelector("button[type='submit']");
    private readonly By _flashMessage = By.Id("flash");

    public LoginPage(IWebDriver driver)
    {
        _driver = driver;
        // Explicit wait of 10 seconds: the standard approach is an explicit wait, not Thread.Sleep
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // Wait until the element is visible, then return it: Selenium 4 recommends the lambda style instead of ExpectedConditions
    private IWebElement WaitVisible(By locator)
    {
        return _wait.Until(d =>
        {
            var element = d.FindElement(locator);
            return element.Displayed ? element : null;
        })!;
    }

    public void GoTo()
    {
        _driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/login");
    }

    public void Login(string username, string password)
    {
        // Wait for the element to be visible before acting — that is the first step in fixing a flaky test
        WaitVisible(_usernameInput).SendKeys(username);
        _driver.FindElement(_passwordInput).SendKeys(password);
        _driver.FindElement(_loginButton).Click();
    }

    public string GetFlashMessage()
    {
        return WaitVisible(_flashMessage).Text;
    }

    public bool IsLoginButtonDisplayed()
    {
        return WaitVisible(_loginButton).Displayed;
    }
}
