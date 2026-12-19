using OpenQA.Selenium;

namespace SauceDemo.Exam.De07.Pages;

/// <summary>
/// Page Object trang Giỏ hàng (/cart.html). Toàn bộ locator đặt private.
/// </summary>
public class CartPage : BasePage
{
    private readonly By _checkoutButton = By.CssSelector("[data-test='checkout']");
    private readonly By _cartItems = By.CssSelector("[data-test='inventory-item']");

    public CartPage(
        IWebDriver driver,
        int timeoutSeconds = 10,
        int stepDelayMs = 0,
        int typeCharDelayMs = 0)
        : base(driver, timeoutSeconds, stepDelayMs, typeCharDelayMs) { }

    public bool IsLoaded()
    {
        var loaded = WaitUrlContains("/cart.html")
                     && WaitVisible(_checkoutButton).Displayed;
        if (loaded)
        {
            DemoPause();
        }

        return loaded;
    }

    public int GetCartItemCount() => Driver.FindElements(_cartItems).Count;

    public void ProceedToCheckout() => Click(_checkoutButton);
}
