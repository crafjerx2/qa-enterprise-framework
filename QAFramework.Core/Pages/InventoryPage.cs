
using OpenQA.Selenium;
using QAFramework.Core.Logging;
using QAFramework.Core.Pages;

namespace QAFramework.Tests.UI.tests
{
    /// <summary>
    /// Page Object for SauceDemo Inventory/Products page.
    /// This page appears after successful login.
    /// 
    /// Demonstrates: Component-level interactions
    /// and returning data from pages for assertions
    /// </summary>
    public class InventoryPage : BasePage
    {
        // Locators
        private readonly By _pageTitle =
            By.CssSelector(".title");
        private readonly By _productItems =
            By.CssSelector(".inventory_item");
        private readonly By _productNames =
            By.CssSelector(".inventory_item_name");
        private readonly By _addToCartButtons =
            By.CssSelector("[data-test^='add-to-cart']");
        private readonly By _cartIcon =
            By.CssSelector(".shopping_cart_link");
        private readonly By _cartBadge =
            By.CssSelector(".shopping_cart_badge");
        private readonly By _sortDropdown =
            By.CssSelector("[data-test='product-sort-container']");
        private readonly By _hamburgerMenu =
            By.Id("react-burger-menu-btn");
        private readonly By _logoutLink =
            By.Id("logout_sidebar_link");

        // --- Verifications ---
        public bool IsLoaded() =>
            IsElementDisplayed(_pageTitle);

        public string GetPageTitle() =>
            GetText(_pageTitle);

        public int GetProductCount() =>
            Driver.FindElements(_productItems).Count;

        public List<string> GetAllProductNames()
        {
            return Driver.FindElements(_productNames)
                .Select(e => e.Text)
                .ToList();
        }

        public bool HasCartBadge() =>
            IsElementDisplayed(_cartBadge);

        public int GetCartItemCount()
        {
            if (!HasCartBadge()) return 0;
            return int.Parse(GetText(_cartBadge));
        }

        public InventoryPage AddFirstProductToCart()
        {
            var buttons = Driver.FindElements(_addToCartButtons);
            if (buttons.Count > 0)
            {
                buttons[0].Click();
                LogStep("Added first product to cart");
            }
            return this;
        }

        public InventoryPage AddProductToCartByIndex(int index)
        {
            var buttons = Driver.FindElements(_addToCartButtons);
            if (index < buttons.Count)
            {
                buttons[index].Click();
                LogStep($"Added product at index {index} to cart");
            }
            return this;
        }

        public void ClickCart() =>
            ClickElement(_cartIcon);

        public void Logout()
        {
            ClickElement(_hamburgerMenu);
            WaitForElement(_logoutLink);
            ClickElement(_logoutLink);
            LogStep("Logged out successfully");
        }

        // Private helper for logging from page
        private void LogStep(string step) =>
            TestLogger.TestStep(step);
    }
}

