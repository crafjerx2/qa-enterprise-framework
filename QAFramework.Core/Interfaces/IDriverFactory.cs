
using OpenQA.Selenium;
using QAFramework.Core.Enums;

namespace QAFramework.Core.Interfaces
{
    /// <summary>
    /// Contract for creating WebDriver instances.
    /// Following Interface Segregation and Dependency Inversion principles.
    /// </summary>
    public interface IDriverFactory
    {
        /// <summary>
        /// Creates a WebDriver instance for the specified browser
        /// </summary>
        /// <param name="browserType">Type of browser to instantiate</param>
        /// <returns>Configured WebDriver instance</returns>
        IWebDriver CreateDriver(BrowserType browserType);
    }
}
