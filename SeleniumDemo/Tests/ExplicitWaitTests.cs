using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SeleniumDemo.Tests;

// Explicit Wait deep dive
// Core rule: use WebDriverWait until a condition is true — never hard-wait with Thread.Sleep
// Difference from implicit waits: an explicit wait targets one specific condition, with a timeout you choose — more stable and faster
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
        // Explicit wait of 10 seconds, checking the condition every 500 ms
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

    // ---------- 1. Wait for an element to appear (most common) ----------
    [Test]
    public void WaitForElementToAppear_DynamicLoading()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/dynamic_loading/1");
        _driver.FindElement(By.XPath("//button[text()='Start']")).Click();

        // Wait for the h4 inside #finish to appear before asserting — no Sleep
        var hello = _wait.Until(d =>
        {
            var element = d.FindElement(By.CssSelector("#finish h4"));
            return element.Displayed ? element : null;
        });

        Assert.That(hello!.Text, Is.EqualTo("Hello World!"));
    }

    // ---------- 2. Wait for text to become the expected value ----------
    [Test]
    public void WaitForTextToChange_DynamicControls()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/dynamic_controls");

        _driver.FindElement(By.XPath("//button[text()='Remove']")).Click();

        // Wait for the message text to become "It's gone!"; the condition is a lambda returning true
        bool gone = _wait.Until(d =>
            d.FindElement(By.Id("message")).Text == "It's gone!");
        Assert.That(gone, Is.True);

        // Click Add again and wait for the checkbox to reappear
        _driver.FindElement(By.XPath("//button[text()='Add']")).Click();
        var checkbox = _wait.Until(d =>
        {
            var element = d.FindElement(By.Id("checkbox"));
            return element.Displayed ? element : null;
        });
        Assert.That(checkbox!.Displayed, Is.True);
    }

    // ---------- 3. Wait for an element to be clickable ----------
    [Test]
    public void WaitForElementClickable()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/dynamic_loading/2");
        _driver.FindElement(By.XPath("//button[text()='Start']")).Click();

        // Wait until the element is visible and enabled, then click it or read it
        var hello = _wait.Until(d =>
        {
            var element = d.FindElement(By.CssSelector("#finish h4"));
            return element.Displayed && element.Enabled ? element : null;
        });

        Assert.That(hello!.Text, Is.EqualTo("Hello World!"));
    }

    // ---------- 4. Custom wait: ignore specific exceptions (FluentWait in C#) ----------
    [Test]
    public void CustomWait_IgnoreNotFoundException()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/dynamic_loading/1");
        _driver.FindElement(By.XPath("//button[text()='Start']")).Click();

        // DefaultWait is the C# version of FluentWait: set your own polling interval and ignore element-not-found exceptions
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
