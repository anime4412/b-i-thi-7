using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace SauceDemo.Exam.De07.Config;

public class TestSettings
{
    public string BaseUrl { get; set; } = "https://www.saucedemo.com/";
    public string Browser { get; set; } = "Chrome";
    public bool Headless { get; set; } = false;
    public int TimeoutSeconds { get; set; } = 10;
    public string WindowSize { get; set; } = "1920,1080";
    public string StandardUser { get; set; } = "standard_user";
    public string StandardPassword { get; set; } = "secret_sauce";
    public string CheckoutFirstName { get; set; } = "Test";
    public string CheckoutLastName { get; set; } = "User";
    public string CheckoutPostalCode { get; set; } = "10000";
    public int DemoStepDelayMs { get; set; } = 0;
    public int DemoTypeCharDelayMs { get; set; } = 0;
    public bool IncludeFailDemo { get; set; } = false;

    public static TestSettings Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(TestContext.CurrentContext.TestDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var settings = new TestSettings();
        config.Bind(settings);

        // Hỗ trợ override trên CI (GitHub Actions) bằng biến môi trường HEADLESS=true
        var envHeadless = Environment.GetEnvironmentVariable("HEADLESS");
        if (bool.TryParse(envHeadless, out var isHeadless))
        {
            settings.Headless = isHeadless;
        }

        // Hỗ trợ override INCLUDE_FAIL_DEMO qua biến môi trường
        var envIncludeFailDemo = Environment.GetEnvironmentVariable("INCLUDE_FAIL_DEMO");
        if (bool.TryParse(envIncludeFailDemo, out var includeFailDemo))
        {
            settings.IncludeFailDemo = includeFailDemo;
        }

        return settings;
    }
}
