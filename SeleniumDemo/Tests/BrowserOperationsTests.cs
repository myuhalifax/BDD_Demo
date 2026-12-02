using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace SeleniumDemo.Tests;

// 浏览器常用操作演示: JS 滚动、窗口切换、iframe、弹窗、下拉框、悬停、截图
// 每个测试自己打开对应的页面, 互不依赖
// 运行: Visual Studio 里打开 SeleniumDemo.csproj, Test -> Run All Tests
[TestFixture]
public class BrowserOperationsTests
{
    private IWebDriver _driver = null!;
    private const string BaseUrl = "https://the-internet.herokuapp.com";

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new"); // 无头模式; 想看浏览器就删掉这行
        _driver = new ChromeDriver(options);
        _driver.Manage().Window.Maximize();
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit();
    }

    // ---------- 1. JavaScript 滚动 ----------
    // IJavaScriptExecutor: Selenium 搞不定的滚动就交给 JS
    [Test]
    public void JsScroll_ScrollToBottom_LoadsMoreContent()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/infinite_scroll");
        var js = (IJavaScriptExecutor)_driver;

        int before = _driver.FindElements(By.ClassName("jscroll-added")).Count;
        // JS 滚到底部: window.scrollTo(0, document.body.scrollHeight)
        js.ExecuteScript("window.scrollTo(0, document.body.scrollHeight);");
        Thread.Sleep(2000); // 等新内容加载 (演示用; 正式代码用显式等待)

        int after = _driver.FindElements(By.ClassName("jscroll-added")).Count;
        Assert.That(after, Is.GreaterThan(before));
    }

    [Test]
    public void JsScroll_ScrollElementIntoView()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/large");
        var js = (IJavaScriptExecutor)_driver;

        // 把页面底部的元素滚到可见位置: scrollIntoView
        var target = _driver.FindElement(By.Id("large-table"));
        js.ExecuteScript("arguments[0].scrollIntoView(true);", target);

        Assert.That(target.Displayed, Is.True);
    }

    // ---------- 2. 窗口 / 标签页切换 ----------
    [Test]
    public void WindowSwitch_NewWindowOpensAndSwitchBack()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/windows");
        string originalWindow = _driver.CurrentWindowHandle;

        _driver.FindElement(By.LinkText("Click Here")).Click();

        // 等新窗口出现, 再切过去
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        wait.Until(d => d.WindowHandles.Count == 2);

        foreach (string handle in _driver.WindowHandles)
        {
            if (handle != originalWindow)
            {
                _driver.SwitchTo().Window(handle);
                break;
            }
        }

        Assert.That(_driver.FindElement(By.TagName("h3")).Text, Is.EqualTo("New Window"));

        // 切回原来的窗口, 关掉新窗口
        _driver.Close();
        _driver.SwitchTo().Window(originalWindow);
        Assert.That(_driver.Title, Does.Contain("The Internet"));
    }

    // ---------- 3. iframe 切换 ----------
    [Test]
    public void Iframe_SwitchIntoFrameAndType()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/iframe");

        // 先切进 iframe, 再操作里面的元素
        _driver.SwitchTo().Frame("mce_0_ifr");
        var editor = _driver.FindElement(By.Id("tinymce"));
        editor.Clear();
        editor.SendKeys("Hello from Selenium!");

        // 切回主页面
        _driver.SwitchTo().DefaultContent();
        Assert.That(_driver.FindElement(By.TagName("h3")).Text, Does.Contain("iFrame"));
    }

    // ---------- 4. 弹窗 Alert ----------
    [Test]
    public void Alert_AcceptJsAlert_ShowsResult()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/javascript_alerts");

        _driver.FindElement(By.XPath("//button[text()='Click for JS Alert']")).Click();

        // 切到弹窗上, 点确定
        IAlert alert = _driver.SwitchTo().Alert();
        Assert.That(alert.Text, Is.EqualTo("I am a JS Alert"));
        alert.Accept();

        string result = _driver.FindElement(By.Id("result")).Text;
        Assert.That(result, Is.EqualTo("You successfully clicked an alert"));
    }

    // ---------- 4b. 弹窗 Confirm: 点取消 ----------
    [Test]
    public void Alert_DismissJsConfirm_ShowsCancel()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/javascript_alerts");

        _driver.FindElement(By.XPath("//button[text()='Click for JS Confirm']")).Click();

        IAlert alert = _driver.SwitchTo().Alert();
        Assert.That(alert.Text, Is.EqualTo("I am a JS Confirm"));
        alert.Dismiss(); // 点取消, 不是确定

        string result = _driver.FindElement(By.Id("result")).Text;
        Assert.That(result, Is.EqualTo("You clicked: Cancel"));
    }

    // ---------- 4c. 弹窗 Prompt: 输入文字 ----------
    [Test]
    public void Alert_TypeIntoJsPrompt_ShowsEnteredText()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/javascript_alerts");

        _driver.FindElement(By.XPath("//button[text()='Click for JS Prompt']")).Click();

        IAlert alert = _driver.SwitchTo().Alert();
        alert.SendKeys("Selenium test"); // 弹窗里输入文字
        alert.Accept();

        string result = _driver.FindElement(By.Id("result")).Text;
        Assert.That(result, Is.EqualTo("You entered: Selenium test"));
    }

    // ---------- 4d. 页面弹窗 Modal: 入场广告 ----------
    [Test]
    public void Modal_CloseEntryAd()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/entry_ad");

        // 弹窗是页面里的 div, 不是浏览器 Alert: 等它出现再关
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        var modal = wait.Until(d => d.FindElement(By.ClassName("modal")));
        Assert.That(modal.Displayed, Is.True);

        _driver.FindElement(By.XPath("//p[text()='Close']")).Click();

        wait.Until(d => !d.FindElement(By.ClassName("modal")).Displayed);
    }

    // ---------- 5. 下拉框 Select ----------
    [Test]
    public void Dropdown_SelectByText()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/dropdown");

        var select = new SelectElement(_driver.FindElement(By.Id("dropdown")));
        select.SelectByText("Option 2");

        Assert.That(select.SelectedOption.Text, Is.EqualTo("Option 2"));
    }

    // ---------- 6. 鼠标悬停 Actions ----------
    [Test]
    public void Hover_MouseOverAvatar_ShowsCaption()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/hovers");

        var avatar = _driver.FindElement(By.CssSelector(".figure:nth-child(3) img"));
        new Actions(_driver).MoveToElement(avatar).Perform();

        var caption = _driver.FindElement(By.CssSelector(".figure:nth-child(3) .figcaption h5"));
        Assert.That(caption.Text, Does.Contain("user1"));
    }

    // ---------- 7. 截图 ----------
    [Test]
    public void Screenshot_SavePngToFile()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/");

        var screenshot = ((ITakesScreenshot)_driver).GetScreenshot();
        string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "homepage.png");
        screenshot.SaveAsFile(path);

        Assert.That(File.Exists(path), Is.True);
    }
}
