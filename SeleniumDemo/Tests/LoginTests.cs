using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumDemo.Pages;

namespace SeleniumDemo.Tests;

// Selenium + NUnit 演示: 登录成功 / 登录失败两个测试
// 运行: 在 Visual Studio 里打开 SeleniumDemo.csproj, Test -> Run All Tests
// 注意: Selenium 4.6+ 自带 Selenium Manager, 会自动下载匹配的 ChromeDriver, 不用手动装
[TestFixture]
public class LoginTests
{
    private IWebDriver _driver = null!;
    private LoginPage _loginPage = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new"); // 无头模式, 不弹窗; 想看浏览器就删掉这行
        _driver = new ChromeDriver(options);
        _driver.Manage().Window.Maximize();
        _loginPage = new LoginPage(_driver);
        _loginPage.GoTo();
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit(); // 每个测试结束都关浏览器
    }

    [Test]
    public void SuccessfulLogin_ShowsSecureAreaMessage()
    {
        // 正确的账号密码 (the-internet.herokuapp.com 的测试账号)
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
