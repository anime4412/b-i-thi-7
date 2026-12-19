using OpenQA.Selenium;

namespace SauceDemo.Exam.De07.Pages;

/// <summary>
/// Page Object trang Checkout Overview (/checkout-step-two.html):
/// đọc giá trị Item total, Tax (8%) và Total hiển thị trên giao diện.
/// </summary>
public class CheckoutOverviewPage : BasePage
{
    private readonly By _itemTotalLabel = By.CssSelector("[data-test='subtotal-label']");
    private readonly By _taxLabel = By.CssSelector("[data-test='tax-label']");
    private readonly By _totalLabel = By.CssSelector("[data-test='total-label']");
    private readonly By _finishButton = By.CssSelector("[data-test='finish']");

    public CheckoutOverviewPage(
        IWebDriver driver,
        int timeoutSeconds = 10,
        int stepDelayMs = 0,
        int typeCharDelayMs = 0)
        : base(driver, timeoutSeconds, stepDelayMs, typeCharDelayMs) { }

    public bool IsLoaded()
    {
        var loaded = WaitUrlContains("/checkout-step-two.html")
                     && WaitVisible(_itemTotalLabel).Displayed
                     && WaitVisible(_taxLabel).Displayed
                     && WaitVisible(_totalLabel).Displayed
                     && WaitVisible(_finishButton).Displayed;
        if (loaded)
        {
            DemoPause();
        }

        return loaded;
    }

    public decimal GetItemTotal() => ParseDollarAmount(GetText(_itemTotalLabel));

    public decimal GetTax() => ParseDollarAmount(GetText(_taxLabel));

    public decimal GetTotal() => ParseDollarAmount(GetText(_totalLabel));

    public static decimal ComputeExpectedTax(decimal itemTotal)
        => Math.Round(itemTotal * 0.08m, 2, MidpointRounding.AwayFromZero);
}
