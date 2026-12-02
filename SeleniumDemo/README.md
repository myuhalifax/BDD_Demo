# Selenium Demo

Selenium WebDriver + C# + NUnit 演示, 和 BDD_Demo 用同一个测试网站
(the-internet.herokuapp.com/login), 方便对照 Playwright 的写法。

## 结构

- `Pages/LoginPage.cs` — Page Object Model: 定位器私有, 只暴露方法
- `Tests/LoginTests.cs` — 3 个测试: 登录成功、登录失败、页面加载
- `Tests/BrowserOperationsTests.cs` — 11 个常用操作: JS 滚动到底部、JS 滚动到元素、窗口切换、iframe、弹窗 Alert/Confirm/Prompt、页面 Modal、下拉框、悬停、截图
- `Tests/ExplicitWaitTests.cs` — 显式等待专项: 等元素出现、等文字变化、等元素可点击、DefaultWait 自定义轮询 (C# 版 FluentWait)

## 怎么运行（Visual Studio）

1. 打开 `SeleniumDemo.csproj`
2. Test → Run All Tests
3. Selenium 4.6+ 自带 Selenium Manager, 会自动下载匹配的 ChromeDriver, 不用手动装

## 要点

- 显式等待: `WebDriverWait` + `ExpectedConditions`, 不用 `Thread.Sleep`
- flaky 测试先查三样: 等待 → 定位器 → 测试数据
- Page Object Model: 页面结构改了只改一个类, 不用改五十个测试
