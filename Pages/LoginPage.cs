using OpenQA.Selenium;

namespace SauceDemo.Exam.De07.Pages;

/// <summary>
/// Page Object trang đăng nhập SauceDemo. Toàn bộ locator đặt private.
/// </summary>
public class LoginPage : BasePage
{
    private readonly By _usernameInput = By.CssSelector("[data-test='username']");
    private readonly By _passwordInput = By.CssSelector("[data-test='password']");
    private readonly By _loginButton = By.CssSelector("[data-test='login-button']");
    private readonly By _errorBanner = By.CssSelector("[data-test='error']");

    public LoginPage(
        IWebDriver driver,
        int timeoutSeconds = 10,
        int stepDelayMs = 0,
        int typeCharDelayMs = 0)
        : base(driver, timeoutSeconds, stepDelayMs, typeCharDelayMs) { }

    public void Open(string baseUrl)
    {
        Driver.Navigate().GoToUrl(baseUrl);
        WaitVisible(_loginButton);
        DemoPause();
    }

    public void Login(string username, string password)
    {
        Type(_usernameInput, username);
        Type(_passwordInput, password);
        Click(_loginButton);
    }

    public string GetErrorMessage() => GetText(_errorBanner);
}
