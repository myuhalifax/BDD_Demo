using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace SeleniumDemo.Tests;

// Demo of common browser operations: JS scrolling, window switching, iframes, dialogs, dropdowns, hover, screenshots
// Each test opens its own page; tests are independent of each other
// Run: open SeleniumDemo.csproj in Visual Studio, Test -> Run All Tests
[TestFixture]
public class BrowserOperationsTests
{
    private IWebDriver _driver = null!;
    private const string BaseUrl = "https://the-internet.herokuapp.com";

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new"); // Headless mode; remove this line if you want to watch the browser
        _driver = new ChromeDriver(options);
        _driver.Manage().Window.Maximize();
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit();
    }

    // ---------- 1. JavaScript scrolling ----------
    // IJavaScriptExecutor: hand scrolling to JS when Selenium cannot do it
    [Test]
    public void JsScroll_ScrollToBottom_LoadsMoreContent()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/infinite_scroll");
        var js = (IJavaScriptExecutor)_driver;

        int before = _driver.FindElements(By.ClassName("jscroll-added")).Count;
        // Scroll to the bottom with JS: window.scrollTo(0, document.body.scrollHeight)
        js.ExecuteScript("window.scrollTo(0, document.body.scrollHeight);");
        Thread.Sleep(2000); // Wait for new content to load (demo only; use an explicit wait in real code)

        int after = _driver.FindElements(By.ClassName("jscroll-added")).Count;
        Assert.That(after, Is.GreaterThan(before));
    }

    [Test]
    public void JsScroll_ScrollElementIntoView()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/large");
        var js = (IJavaScriptExecutor)_driver;

        // Scroll the element at the bottom of the page into view: scrollIntoView
        var target = _driver.FindElement(By.Id("large-table"));
        js.ExecuteScript("arguments[0].scrollIntoView(true);", target);

        Assert.That(target.Displayed, Is.True);
    }

    // ---------- 2. Window / tab switching ----------
    [Test]
    public void WindowSwitch_NewWindowOpensAndSwitchBack()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/windows");
        string originalWindow = _driver.CurrentWindowHandle;

        _driver.FindElement(By.LinkText("Click Here")).Click();

        // Wait for the new window to appear, then switch to it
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

        // Switch back to the original window and close the new one
        _driver.Close();
        _driver.SwitchTo().Window(originalWindow);
        Assert.That(_driver.Title, Does.Contain("The Internet"));
    }

    // ---------- 3. iframe switching ----------
    [Test]
    public void Iframe_SwitchIntoFrameAndType()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/iframe");

        // Switch into the iframe first, then act on the elements inside
        _driver.SwitchTo().Frame("mce_0_ifr");
        var editor = _driver.FindElement(By.Id("tinymce"));
        editor.Clear();
        editor.SendKeys("Hello from Selenium!");

        // Switch back to the main page
        _driver.SwitchTo().DefaultContent();
        Assert.That(_driver.FindElement(By.TagName("h3")).Text, Does.Contain("iFrame"));
    }

    // ---------- 4. Alert dialog ----------
    [Test]
    public void Alert_AcceptJsAlert_ShowsResult()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/javascript_alerts");

        _driver.FindElement(By.XPath("//button[text()='Click for JS Alert']")).Click();

        // Switch to the alert and accept it
        IAlert alert = _driver.SwitchTo().Alert();
        Assert.That(alert.Text, Is.EqualTo("I am a JS Alert"));
        alert.Accept();

        string result = _driver.FindElement(By.Id("result")).Text;
        Assert.That(result, Is.EqualTo("You successfully clicked an alert"));
    }

    // ---------- 4b. Confirm dialog: click Cancel ----------
    [Test]
    public void Alert_DismissJsConfirm_ShowsCancel()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/javascript_alerts");

        _driver.FindElement(By.XPath("//button[text()='Click for JS Confirm']")).Click();

        IAlert alert = _driver.SwitchTo().Alert();
        Assert.That(alert.Text, Is.EqualTo("I am a JS Confirm"));
        alert.Dismiss(); // Click Cancel, not OK

        string result = _driver.FindElement(By.Id("result")).Text;
        Assert.That(result, Is.EqualTo("You clicked: Cancel"));
    }

    // ---------- 4c. Prompt dialog: type text ----------
    [Test]
    public void Alert_TypeIntoJsPrompt_ShowsEnteredText()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/javascript_alerts");

        _driver.FindElement(By.XPath("//button[text()='Click for JS Prompt']")).Click();

        IAlert alert = _driver.SwitchTo().Alert();
        alert.SendKeys("Selenium test"); // Type text into the prompt
        alert.Accept();

        string result = _driver.FindElement(By.Id("result")).Text;
        Assert.That(result, Is.EqualTo("You entered: Selenium test"));
    }

    // ---------- 4d. In-page modal: entry ad ----------
    [Test]
    public void Modal_CloseEntryAd()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/entry_ad");

        // The modal is a div on the page, not a browser Alert: wait for it to appear, then close it
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        var modal = wait.Until(d => d.FindElement(By.ClassName("modal")));
        Assert.That(modal.Displayed, Is.True);

        _driver.FindElement(By.XPath("//p[text()='Close']")).Click();

        wait.Until(d => !d.FindElement(By.ClassName("modal")).Displayed);
    }

    // ---------- 5. Dropdown (Select) ----------
    [Test]
    public void Dropdown_SelectByText()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/dropdown");

        var select = new SelectElement(_driver.FindElement(By.Id("dropdown")));
        select.SelectByText("Option 2");

        Assert.That(select.SelectedOption.Text, Is.EqualTo("Option 2"));
    }

    // ---------- 6. Mouse hover (Actions) ----------
    [Test]
    public void Hover_MouseOverAvatar_ShowsCaption()
    {
        _driver.Navigate().GoToUrl($"{BaseUrl}/hovers");

        var avatar = _driver.FindElement(By.CssSelector(".figure:nth-child(3) img"));
        new Actions(_driver).MoveToElement(avatar).Perform();

        var caption = _driver.FindElement(By.CssSelector(".figure:nth-child(3) .figcaption h5"));
        Assert.That(caption.Text, Does.Contain("user1"));
    }

    // ---------- 7. Screenshot ----------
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
