using System.Text.Json;
using NUnit.Framework;
using SauceDemo.Exam.De07.Pages;

namespace SauceDemo.Exam.De07.Tests;

public class PriceTaxCase
{
    public string CaseName { get; set; } = string.Empty;
    public string CaseType { get; set; } = "Positive";
    public string TargetCheck { get; set; } = "All";
    public List<string> Items { get; set; } = new();
    public decimal TaxRate { get; set; } = 0.08m;
    public decimal ItemTotalOffset { get; set; } = 0m;
    public decimal TotalOffset { get; set; } = 0m;
    public bool ExcludeTaxInExpectedTotal { get; set; } = false;
    public string Description { get; set; } = string.Empty;

    public override string ToString() => CaseName;
}

public class LegacyPriceTaxTests : BaseTest
{
    private const decimal ValidTaxRate = 0.08m;

    public static IEnumerable<TestCaseData> GetPriceTaxCases()
    {
        var jsonPath = Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "TestData",
            "price_tax_cases.json");

        var json = File.ReadAllText(jsonPath);
        var cases = JsonSerializer.Deserialize<List<PriceTaxCase>>(json)
                    ?? throw new InvalidOperationException("Không thể đọc dữ liệu từ price_tax_cases.json.");

        foreach (var testCase in cases)
        {
            yield return new TestCaseData(testCase).SetName($"VerifyPriceAndTax_{testCase.CaseName}");
        }
    }

    [TestCaseSource(nameof(GetPriceTaxCases))]
    public void VerifyPriceAndTaxCalculation(PriceTaxCase testCase)
    {
        var stepDelay = Settings.Headless ? 0 : Settings.DemoStepDelayMs;
        var typeDelay = Settings.Headless ? 0 : Settings.DemoTypeCharDelayMs;

        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds, stepDelay, typeDelay);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds, stepDelay, typeDelay);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds, stepDelay, typeDelay);
        var checkoutInfoPage = new CheckoutInfoPage(Driver, Settings.TimeoutSeconds, stepDelay, typeDelay);
        var checkoutOverviewPage = new CheckoutOverviewPage(Driver, Settings.TimeoutSeconds, stepDelay, typeDelay);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(Settings.StandardUser, Settings.StandardPassword);
        Assert.That(inventoryPage.IsLoaded(), Is.True, "Trang Inventory chưa tải xong.");

        var trueItemTotal = inventoryPage.AddItemsToCartAndComputeExpectedSubtotal(testCase.Items);

        inventoryPage.OpenCart();
        Assert.That(cartPage.IsLoaded(), Is.True, "Trang Cart chưa tải xong.");
        cartPage.ProceedToCheckout();

        Assert.That(checkoutInfoPage.IsLoaded(), Is.True, "Trang Checkout Step One chưa tải xong.");
        checkoutInfoPage.FillAndContinue(
            Settings.CheckoutFirstName,
            Settings.CheckoutLastName,
            Settings.CheckoutPostalCode);

        Assert.That(checkoutOverviewPage.IsLoaded(), Is.True, "Trang Checkout Overview chưa tải xong.");

        var actualItemTotal = checkoutOverviewPage.GetItemTotal();
        var actualTax = checkoutOverviewPage.GetTax();
        var actualTotal = checkoutOverviewPage.GetTotal();

        var trueTax = CheckoutOverviewPage.ComputeExpectedTax(trueItemTotal);
        var trueTotal = trueItemTotal + trueTax;

        var expectedItemTotal = trueItemTotal + testCase.ItemTotalOffset;
        var expectedTax = Math.Round(trueItemTotal * testCase.TaxRate, 2, MidpointRounding.AwayFromZero);
        var expectedTotal = (testCase.ExcludeTaxInExpectedTotal ? trueItemTotal : trueTotal) + testCase.TotalOffset;

        TestContext.Progress.WriteLine($"  CaseType: {testCase.CaseType} | Target: {testCase.TargetCheck} | {testCase.Description}");
        TestContext.Progress.WriteLine(
            $"  True     -> ItemTotal: ${trueItemTotal:F2}, Tax: ${trueTax:F2}, Total: ${trueTotal:F2}");
        TestContext.Progress.WriteLine(
            $"  Expected -> ItemTotal: ${expectedItemTotal:F2}, Tax: ${expectedTax:F2}, Total: ${expectedTotal:F2}");
        TestContext.Progress.WriteLine(
            $"  Actual   -> ItemTotal: ${actualItemTotal:F2}, Tax: ${actualTax:F2}, Total: ${actualTotal:F2}");

        if (string.Equals(testCase.CaseType, "Positive", StringComparison.OrdinalIgnoreCase))
        {
            Assert.Multiple(() =>
            {
                Assert.That(actualItemTotal, Is.EqualTo(expectedItemTotal),
                    $"[{testCase.CaseName}] Item total không khớp tổng giá sản phẩm đã thêm.");
                Assert.That(actualTax, Is.EqualTo(expectedTax),
                    $"[{testCase.CaseName}] Tax 8% không khớp công thức làm tròn AwayFromZero.");
                Assert.That(actualTotal, Is.EqualTo(actualItemTotal + actualTax),
                    $"[{testCase.CaseName}] Total phải bằng chính xác Item total + Tax.");
                Assert.That(actualTotal, Is.EqualTo(expectedTotal),
                    $"[{testCase.CaseName}] Total không khớp giá trị kỳ vọng.");
            });
        }
        else
        {
            Assert.Multiple(() =>
            {
                // Đảm bảo dữ liệu thực tế trên trang vẫn tuân theo nghiệp vụ chuẩn
                Assert.That(actualItemTotal, Is.EqualTo(trueItemTotal),
                    $"[{testCase.CaseName}] Item total thực tế trên web bị sai.");
                Assert.That(actualTax, Is.EqualTo(trueTax),
                    $"[{testCase.CaseName}] Tax 8% thực tế trên web bị sai.");
                Assert.That(actualTotal, Is.EqualTo(trueTotal),
                    $"[{testCase.CaseName}] Total thực tế trên web bị sai.");

                // Đảm bảo giá trị sai bị phát hiện đúng theo TargetCheck
                switch (testCase.TargetCheck)
                {
                    case "ItemTotal":
                        Assert.That(actualItemTotal, Is.Not.EqualTo(expectedItemTotal),
                            $"[{testCase.CaseName}] Kỳ vọng sai ItemTotal phải khác giá trị thực tế.");
                        break;
                    case "Tax":
                        Assert.That(actualTax, Is.Not.EqualTo(expectedTax),
                            $"[{testCase.CaseName}] Kỳ vọng sai Tax phải khác giá trị thực tế.");
                        break;
                    case "Total":
                        Assert.That(actualTotal, Is.Not.EqualTo(expectedTotal),
                            $"[{testCase.CaseName}] Kỳ vọng sai Total phải khác giá trị thực tế.");
                        break;
                    default:
                        throw new InvalidOperationException($"TargetCheck không hợp lệ: {testCase.TargetCheck}");
                }
            });
        }
    }
}
