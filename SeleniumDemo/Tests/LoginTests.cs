using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumDemo.Pages;

namespace SeleniumDemo.Tests;

// Selenium + NUnit demo: successful-login and failed-login tests
// Run: open SeleniumDemo.csproj in Visual Studio, Test -> Run All Tests
// Note: Selenium 4.6+ ships Selenium Manager, which downloads the matching ChromeDriver automatically — no manual install needed
[TestFixture]
public class LoginTests
{
    private IWebDriver _driver = null!;
    private LoginPage _loginPage = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new"); // Headless mode, no browser window; remove this line if you want to watch the browser
        _driver = new ChromeDriver(options);
        _driver.Manage().Window.Maximize();
        _loginPage = new LoginPage(_driver);
        _loginPage.GoTo();
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit(); // Close the browser after each test
    }

    [Test]
    public void SuccessfulLogin_ShowsSecureAreaMessage()
    {
        // Valid credentials (the test account for the-internet.herokuapp.com)
        _loginPage.Login("tomsmith", "SuperSecretPassword!");

        string message = _loginPage.GetFlashMessage();
        Assert.That(message, Does.Contain("You logged into a secure area!"));
    }

    [Test]
    public void FailedLogin_ShowsErrorMessage()
    {
        _loginPage.Login("tomsmith", "wrong-password");

        string message = _loginPage.GetFlashMessage();
        Assert.That(message, Does.Contain("Your password is invalid!"));
    }

    [Test]
    public void LoginPage_LoadsWithLoginButtonVisible()
    {
        Assert.That(_loginPage.IsLoginButtonDisplayed(), Is.True);
    }
}
