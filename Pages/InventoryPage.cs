using OpenQA.Selenium;

namespace SauceDemo.Exam.De07.Pages;

/// <summary>
/// Page Object trang danh sách sản phẩm (/inventory.html).
/// Tự động đọc giá thực tế của từng sản phẩm được thêm vào giỏ để không hardcode giá.
/// </summary>
public class InventoryPage : BasePage
{
    private readonly By _inventoryContainer = By.CssSelector("[data-test='inventory-container']");
    private readonly By _inventoryItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _itemPrice = By.CssSelector("[data-test='inventory-item-price']");
    private readonly By _cartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");

    public InventoryPage(
        IWebDriver driver,
        int timeoutSeconds = 10,
        int stepDelayMs = 0,
        int typeCharDelayMs = 0)
        : base(driver, timeoutSeconds, stepDelayMs, typeCharDelayMs) { }

    public bool IsLoaded()
    {
        var loaded = WaitUrlContains("/inventory.html")
                     && WaitVisible(_inventoryContainer).Displayed;
        if (loaded)
        {
            DemoPause();
        }

        return loaded;
    }

    public decimal AddItemsToCartAndComputeExpectedSubtotal(IEnumerable<string> itemSlugs)
    {
        decimal expectedSubtotal = 0m;
        var addedCount = 0;

        foreach (var slug in itemSlugs)
        {
            var price = AddSingleItemAndGetPrice(slug);
            expectedSubtotal += price;
            addedCount++;
            WaitCartBadgeCount(addedCount);
        }

        return expectedSubtotal;
    }

    public decimal AddSingleItemAndGetPrice(string itemSlug)
    {
        var addBtnLocator = By.Id($"add-to-cart-{itemSlug}");
        var cards = Driver.FindElements(_inventoryItems);

        foreach (var card in cards)
        {
            var matchingButtons = card.FindElements(addBtnLocator);
            if (matchingButtons.Count == 0)
            {
                continue;
            }

            var priceText = card.FindElement(_itemPrice).Text;
            var price = ParseDollarAmount(priceText);

            ScrollIntoView(matchingButtons[0]);
            Click(addBtnLocator);
            return price;
        }

        throw new NoSuchElementException($"Không tìm thấy sản phẩm với slug '{itemSlug}' trên trang Inventory.");
    }

    public void OpenCart() => Click(_cartLink);

    private void WaitCartBadgeCount(int expectedCount)
    {
        Wait.Until(d =>
        {
            var badges = d.FindElements(_cartBadge);
            return badges.Count > 0
                   && string.Equals(badges[0].Text.Trim(), expectedCount.ToString(), StringComparison.Ordinal);
        });
    }

    private void ScrollIntoView(IWebElement element)
    {
        ((IJavaScriptExecutor)Driver)
            .ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
    }
}
