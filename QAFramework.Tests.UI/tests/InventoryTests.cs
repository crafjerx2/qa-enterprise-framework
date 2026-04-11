
using QAFramework.Core.Configuration;
using QAFramework.Core.Pages;

namespace QAFramework.Tests.UI.tests
{

    public class InventoryTest: BaseTest
    {
        private LoginPage _loginPage = null!;
        private InventoryPage _inventoryPage = null!;

        [SetUp]
        public override void SetUp()
        {
            base.SetUp();
            _loginPage = new LoginPage();
            _inventoryPage = new InventoryPage();

            // Pre-condition: Login before each test
            LogStep("Pre-condition: Logging in");
            var username = ConfigurationManager.Instance
                .Settings.TestData.Username;
            var password = ConfigurationManager.Instance
                .Settings.TestData.Password;

            _loginPage.Open();
            _loginPage.LoginWith(username, password);
        }

        [Test]
        [Description("Verify inventory page loads after login")]
        public void InventoryPage_ShouldLoad_AfterLogin()
        {
            LogStep("Verifying inventory page is loaded");

            Assert.Multiple(() =>
            {
                Assert.That(_inventoryPage.IsLoaded(),
                    Is.True, "Inventory page should be loaded");
                Assert.That(_inventoryPage.GetPageTitle(),
                    Is.EqualTo("Products"),
                    "Page title should be 'Products'");
            });
        }

        [Test]
        [Description("Verify all 6 products are displayed")]
        public void InventoryPage_ShouldDisplay_SixProducts()
        {
            LogStep("Counting products on page");
            var productCount = _inventoryPage.GetProductCount();

            Assert.That(productCount,
                Is.EqualTo(6),
                "Inventory should display 6 products");
        }

        [Test]
        [Description("Verify cart count increases when adding product")]
        public void AddToCart_ShouldIncrease_CartCount()
        {
            LogStep("Verifying cart is empty initially");
            Assert.That(_inventoryPage.HasCartBadge(),
                Is.False, "Cart should be empty initially");

            LogStep("Adding first product to cart");
            _inventoryPage.AddFirstProductToCart();

            LogStep("Verifying cart count is 1");
            Assert.That(_inventoryPage.GetCartItemCount(),
                Is.EqualTo(1),
                "Cart should have 1 item");
        }

        [Test]
        [Description("Verify product names are not empty")]
        public void InventoryPage_ProductNames_ShouldNotBeEmpty()
        {
            LogStep("Getting all product names");
            var productNames = _inventoryPage.GetAllProductNames();

            LogStep("Verifying all products have names");
            Assert.Multiple(() =>
            {
                Assert.That(productNames, Is.Not.Empty,
                    "Product list should not be empty");
                Assert.That(productNames,
                    Has.All.Not.Null.And.Not.Empty,
                    "All products should have names");
            });
        }

    }
}
