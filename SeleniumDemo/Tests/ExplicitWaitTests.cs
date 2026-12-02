using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SeleniumDemo.Tests;

// 显式等待 Explicit Wait 专项演示
// 核心规则: 用 WebDriverWait 等条件成立, 绝不用 Thread.Sleep 硬等
// 和隐式等待的区别: 显式等待只针对某一个条件, 超时时间自己定, 更稳、更快
[TestFixture]
public class ExplicitWaitTests
{
    private IWebDriver _driver = null!;
    private WebDriverWait _wait = null!;
    private const string BaseUrl = "https://the-internet.herokuapp.com";

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new");
        _driver = new ChromeDriver(options);
        _driver.Manage().Window.Maximize();
        // 显式等待 10 秒, 每 500 毫秒检查一次条件
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
        {
            PollingInterval = TimeSpan.FromMilliseconds(500)
        };
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit();
    }

    // ---------- 1. 等元素出现 (最常用) ----------
    [Test]
    public void WaitForElementToAppear_DynamicLoading()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/dynamic_loading/1");
        _driver.FindElement(By.XPath("//button[text()='Start']")).Click();

        // 等 #finish 里面的 h4 出现再断言, 不用 Sleep
        var hello = _wait.Until(d =>
        {
            var element = d.FindElement(By.CssSelector("#finish h4"));
            return element.Displayed ? element : null;
        });

        Assert.That(hello!.Text, Is.EqualTo("Hello World!"));
    }

    // ---------- 2. 等文字变成目标值 ----------
    [Test]
    public void WaitForTextToChange_DynamicControls()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/dynamic_controls");

        _driver.FindElement(By.XPath("//button[text()='Remove']")).Click();

        // 等提示文字变成 "It's gone!", 条件是 lambda 返回 true
        bool gone = _wait.Until(d =>
            d.FindElement(By.Id("message")).Text == "It's gone!");
        Assert.That(gone, Is.True);

        // 再点 Add, 等 checkbox 重新出现
        _driver.FindElement(By.XPath("//button[text()='Add']")).Click();
        var checkbox = _wait.Until(d =>
        {
            var element = d.FindElement(By.Id("checkbox"));
            return element.Displayed ? element : null;
        });
        Assert.That(checkbox!.Displayed, Is.True);
    }

    // ---------- 3. 等元素可点击 ----------
    [Test]
    public void WaitForElementClickable()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/dynamic_loading/2");
        _driver.FindElement(By.XPath("//button[text()='Start']")).Click();

        // 等元素可见且可用 (Enabled), 再去点它或读它
        var hello = _wait.Until(d =>
        {
            var element = d.FindElement(By.CssSelector("#finish h4"));
            return element.Displayed && element.Enabled ? element : null;
        });

        Assert.That(hello!.Text, Is.EqualTo("Hello World!"));
    }

    // ---------- 4. 自定义等待: 忽略特定异常 (FluentWait 的 C# 写法) ----------
    [Test]
    public void CustomWait_IgnoreNotFoundException()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/dynamic_loading/1");
        _driver.FindElement(By.XPath("//button[text()='Start']")).Click();

        // DefaultWait 就是 C# 版的 FluentWait: 自己定轮询间隔, 忽略找不到元素的异常
        var fluentWait = new DefaultWait<IWebDriver>(_driver)
        {
            Timeout = TimeSpan.FromSeconds(10),
            PollingInterval = TimeSpan.FromMilliseconds(300)
        };
        fluentWait.IgnoreExceptionTypes(typeof(NoSuchElementException));

        var hello = fluentWait.Until(d => d.FindElement(By.CssSelector("#finish h4")).Text);
        Assert.That(hello, Is.EqualTo("Hello World!"));
    }
}
