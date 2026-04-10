
using OpenQA.Selenium;
using QAFramework.Core.Enums;

namespace QAFramework.Core.Drivers
{
    /// <summary>
    /// Manages WebDriver lifecycle using ThreadLocal for parallel test support.
    /// 
    /// Design Pattern: Singleton per thread (ThreadLocal)
    /// This allows multiple tests to run in parallel, each with its own driver.
    /// 
    /// Why ThreadLocal?
    /// In Java you used ThreadLocal too - same concept in C#
    /// Each test thread gets its own driver instance - no conflicts
    /// </summary>
    public class DriverManager
    {
        // ThreadLocal ensures each thread has its own driver instance
        // This is critical for parallel test execution
        private static readonly ThreadLocal<IWebDriver?> _driver =
            new ThreadLocal<IWebDriver?>();

        private static readonly DriverFactory _factory = new DriverFactory();

        /// <summary>
        /// Gets the current thread's WebDriver instance
        /// </summary>
        public static IWebDriver Driver {
            get {
                if (_driver.Value == null)
                    throw new InvalidOperationException(
                        "Driver has not been initialized, call InitializerDriver() first.");
                return _driver.Value;
            }
        }

        /// <summary>
        /// Checks if driver is initialized for current thread
        /// </summary>
        public static bool IsDriverInitialized => _driver.Value != null;

        /// <summary>
        /// Initializes a new WebDriver for the current thread
        /// </summary>
        public static void InitializeDriver(BrowserType browserType = BrowserType.Chrome)
        {
            if (_driver.Value != null)
            {
                QuitDriver();
            }

            _driver.Value = _factory.CreateDriver(browserType);
        }

        /// <summary>
        /// Safely quits and disposes the driver
        /// Always call this in test teardown
        /// </summary>
        public static void QuitDriver()
        {
            if (_driver.Value != null)
            {
                try
                {
                    _driver.Value.Quit();
                    _driver.Value.Dispose();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error quitting driver {ex.Message}");
                }
                finally
                {
                    _driver.Value = null;
                }
            }
        }

    }
}
