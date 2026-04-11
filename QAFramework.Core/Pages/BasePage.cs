
using QAFramework.Core.Configuration;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using QAFramework.Core.Drivers;

namespace QAFramework.Core.Pages
{
    /// <summary>
    /// Base class for all Page Objects.
    /// 
    /// Design Pattern: Template Method
    /// Provides common functionality that all pages inherit.
    /// 
    /// SOLID: Open/Closed - pages extend this without modifying it
    /// </summary>
    public abstract class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;
        protected readonly int _explicitWaitSeconds;

        public BasePage()
        {
            Driver = DriverManager.Driver;
            _explicitWaitSeconds = ConfigurationManager.Instance.Settings.Browser.ExplicitWait;
            Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(_explicitWaitSeconds));
        }

        /// <summary>
        /// Current page URL
        /// </summary>
        public string CurrentUrl => Driver.Url;

        /// <summary>
        /// Current page title
        /// </summary>
        public string PageTitle => Driver.Title;

        /// <summary>
        /// Navigate to a URL
        /// </summary>
        protected void NavigateTo(string url)
        {
            Driver.Navigate().GoToUrl(url);
        }

        /// <summary>
        /// Wait for element to be visible and return it
        /// Encapsulates explicit wait - no magic waits in tests
        /// </summary>
        protected IWebElement WaitForElement(By locator)
        {
            return Wait.Until(driver =>
            {
                var element = driver.FindElement(locator);
                return element.Displayed ? element : null;
            }) ?? throw new NoSuchElementException($"Element not found: {locator}");
        }

        /// <summary>
        /// Click element safely with wait
        /// </summary>
        protected void ClickElement(By locator)
        {
            WaitForElement(locator).Click();
        }

        /// <summary>
        /// Type text into element - clears first
        /// </summary>
        protected void TypeText(By locator, string text)
        {
            var element = WaitForElement(locator);
            element.Clear();
            element.SendKeys(text);
        }

        /// <summary>
        /// Get text from element
        /// </summary>
        protected string GetText(By locator)
        {
            return WaitForElement(locator).Text;
        }

        /// <summary>
        /// Check if element is displayed
        /// </summary>
        protected bool IsElementDisplayed(By locator)
        {
            try
            {
                return Driver.FindElement(locator).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

    }
}
