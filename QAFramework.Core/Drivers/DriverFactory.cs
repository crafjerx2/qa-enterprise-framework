

using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using QAFramework.Core.Configuration;
using QAFramework.Core.Enums;
using QAFramework.Core.Interfaces;

namespace QAFramework.Core.Drivers
{
    /// <summary>
    /// Factory for creating WebDriver instances.
    /// 
    /// Design Patterns applied:
    /// - Factory Pattern: Creates objects without exposing creation logic
    /// - Strategy Pattern: Different browser strategies
    /// 
    /// SOLID Principles:
    /// - Open/Closed: Add new browsers without modifying existing code
    /// - Dependency Inversion: Returns IWebDriver interface, not concrete class
    /// </summary>
    public class DriverFactory : IDriverFactory
    {
        private readonly BrowserConfiguration _browserConfig;

        public DriverFactory() 
        {
            _browserConfig = ConfigurationManager.Instance.Settings.Browser;
        }

        /// <summary>
        /// Creates a WebDriver based on browser type
        /// </summary>
        public IWebDriver CreateDriver(BrowserType browserType)
        {
            return browserType switch
            {
                BrowserType.Chrome => createChromeDriver(),
                BrowserType.Firefox => createFirefoxDriver(),
                BrowserType.Edge => CreateEdgeDriver(),
                _ => throw new ArgumentOutOfRangeException(nameof(browserType), "Browser not supported.")
            };
        }

        private IWebDriver createChromeDriver()
        {
            var options = new ChromeOptions();

            if (_browserConfig.Headless) options.AddArgument("--headless=new");

            // Professional Chrome options
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--disable-gpu");
            options.AddArgument("--window-size=1920,1080");
            options.AddArgument("--disable-extension");
            options.AddExcludedArgument("enabled-automation");
            options.AddAdditionalChromeOption("useAutomationExtension", false);

            var driver = new ChromeDriver(options);
            ConfigureDriver(driver);
            return driver;
        }

        private IWebDriver createFirefoxDriver()
        {
            var options = new FirefoxOptions();

            if (_browserConfig.Headless) options.AddArgument("--headless");

            // Professional Chrome options
            options.AddArgument("--width=1920");
            options.AddArgument("--height=1080");

            var driver = new FirefoxDriver(options);
            ConfigureDriver(driver);
            return driver;
        }

        private IWebDriver CreateEdgeDriver()
        {
            var options = new EdgeOptions();

            if (_browserConfig.Headless)
            {
                options.AddArgument("--headless=new");
            }

            options.AddArgument("--no-sandbox");
            options.AddArgument("--window-size=1920,1080");

            var driver = new EdgeDriver(options);
            ConfigureDriver(driver);
            return driver;
        }

        /// <summary>
        /// Common configuration applied to all browsers
        /// Single Responsibility: Timeouts configured in one place
        /// </summary>
        private void ConfigureDriver(IWebDriver driver)
        {
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(_browserConfig.ImplicitWait);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(_browserConfig.PageLoadTimeout);
        }
    }
}
