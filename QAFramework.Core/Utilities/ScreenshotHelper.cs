
using OpenQA.Selenium;
using QAFramework.Core.Drivers;
using QAFramework.Core.Logging;

namespace QAFramework.Core.Utilities
{
    /// <summary>
    /// Captures screenshots during test execution.
    /// Automatically called on test failure.
    /// 
    /// Single Responsibility: Only handles screenshot capture and storage
    /// </summary>
    public static class ScreenshotHelper
    {
        private static readonly string ScreenshotBasePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "screenshots");

        /// <summary>
        /// Captures a screenshot and saves it with a timestamped name
        /// </summary>
        /// <param name="testName">Name of the test - used in filename</param>
        /// <returns>Full path to the saved screenshot</returns>
        public static string CaptureScreenshot(string testName) 
        {
            try
            {
                if (!DriverManager.IsDriverInitialized)
                    TestLogger.Warning("Cannot capture screenshot - driver not initialized");
                    return string.Empty;

                // Create screenshots directory
                string fullPath = getFullPath(testName);

                // Take screenshot
                takeScreenshot(fullPath);

                TestLogger.Info($"Screensot saved: {fullPath}");
                return fullPath;
            }
            catch (Exception ex) 
            {
                TestLogger.Error("Failed to capture screenshot", ex);
                return string.Empty;
            }
        }

        /// <summary>
        /// Gets the screenshot as base64 string (for embedding in HTML reports)
        /// </summary>
        public static string CaptureScreenshotAsBase64(string testName)
        {
            try
            {
                if (!DriverManager.IsDriverInitialized)
                    return string.Empty;

                var screenshot = ((ITakesScreenshot)DriverManager.Driver)
                        .GetScreenshot();

                TestLogger.Debug($"Screenshot captured for: {testName}");
                return screenshot.AsBase64EncodedString;
            }
            catch (Exception ex)
            {
                TestLogger.Error("Failed to capture screenshot as base64", ex);
                return string.Empty;
            }
        }

        private static void takeScreenshot(string pathFile)
        {
            var screenshot = ((ITakesScreenshot)DriverManager.Driver)
                        .GetScreenshot();
            screenshot.SaveAsFile(pathFile);
        }

        private static string getFullPath(string testName)
        {
            Directory.CreateDirectory(ScreenshotBasePath);

            // Clean test name for filename (remove special chars)
            var cleanTestName = string.Join("_",
                testName.Split(Path.GetInvalidFileNameChars()));

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            var fileName = $"{cleanTestName}_{timestamp}.png";
            var fullPath = Path.Combine(ScreenshotBasePath, fileName);

            return fullPath;
        }
    }
}
