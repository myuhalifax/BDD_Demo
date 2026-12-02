using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumDemo.Pages;

// Page Object Model: 一个页面一个类, 定位器私有, 对外只暴露方法
// 面试问 "Page Object Model 为什么好" 就答这个: 页面结构改了只改这一个类, 不用改五十个测试
public class LoginPage
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    // 定位器: 私有, 外面看不到, 只能通过方法操作
    private readonly By _usernameInput = By.Id("username");
    private readonly By _passwordInput = By.Id("password");
    private readonly By _loginButton = By.CssSelector("button[type='submit']");
    private readonly By _flashMessage = By.Id("flash");

    public LoginPage(IWebDriver driver)
    {
        _driver = driver;
        // 显式等待 10 秒: 面试标准答案 - 用 explicit wait, 不用 Thread.Sleep
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // 等元素可见再返回: Selenium 4 推荐用 lambda 写法, 不用 ExpectedConditions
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
        // 先等元素可见再操作, 这就是处理 flaky 测试的第一步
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
