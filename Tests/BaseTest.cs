using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De07.Config;

namespace SauceDemo.Exam.De07.Tests;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;

    [SetUp]
    public void BaseSetUp()
    {
        Settings = TestSettings.Load();
        Driver = CreateDriver(Settings);
        TestContext.Progress.WriteLine(
            $"[START] {TestContext.CurrentContext.Test.Name} | Browser={Settings.Browser} | Headless={Settings.Headless} | BaseUrl={Settings.BaseUrl} | Timeout={Settings.TimeoutSeconds}s | WindowSize={Settings.WindowSize}");
    }

    private static IWebDriver CreateDriver(TestSettings settings)
    {
        if (string.Equals(settings.Browser, "Chrome", StringComparison.OrdinalIgnoreCase))
        {
            var options = new ChromeOptions();

            if (settings.Headless)
            {
                options.AddArgument("--headless=new");
            }

            options.AddArgument($"--window-size={settings.WindowSize}");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");

            return new ChromeDriver(options);
        }

        throw new NotSupportedException($"Browser '{settings.Browser}' is not supported. Supported value: Chrome.");
    }

    [TearDown]
    public void BaseTearDown()
    {
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        TestContext.Progress.WriteLine($"[END]   {TestContext.CurrentContext.Test.Name} | Status={outcome}");

        Driver?.Quit();
        Driver?.Dispose();
    }
}
