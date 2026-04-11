
using AventStack.ExtentReports;
using QAFramework.Core.Drivers;
using QAFramework.Core.Enums;
using QAFramework.Core.Logging;
using QAFramework.Core.Utilities;
using QAFramework.Tests.UI.Reporting;

namespace QAFramework.Tests.UI.tests
{
    /// <summary>
    /// Base class for all UI tests.
    /// Handles driver lifecycle - tests never manage driver directly.
    /// 
    /// Pattern: Template Method
    /// SetUp and TearDown define the algorithm skeleton
    /// </summary>

    public abstract class BaseTest
    {
        protected ExtentTest? ExtentTest;

        // One-time setup for the entire test session
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            TestLogger.Initialize();
            ExtentReportManager.Instance.InitializeReport();
            TestLogger.Info($"Test Suite Started: {GetType().Name}");
        }

        // One-time teardown - saves the HTML report
        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            ExtentReportManager.Instance.FlushReport();
            TestLogger.Info($"Test Suite Finished: {GetType().Name}");
            TestLogger.Info(
                $"Report saved at: {ExtentReportManager.Instance.ReportPath}");
        }

        [SetUp]
        public virtual void SetUp() 
        {
            var testName = TestContext.CurrentContext.Test.Name;
            var description = TestContext.CurrentContext.Test
                .Properties.Get("Description")?.ToString() ?? "";

            // Create test node in report
            ExtentTest = ExtentReportManager.Instance
                .CreateTest(testName, description);

            // Log test start
            TestLogger.TestStart(testName);

            // Initialize browser
            DriverManager.InitializeDriver(BrowserType.Chrome);
            TestLogger.TestStep("Browser initialized");
        }

        [TearDown]
        public virtual void TearDown()
        {
            var testName = TestContext.CurrentContext.Test.Name;
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            var errorMessage = TestContext.CurrentContext.Result.Message;

            switch (status)
            {
                case NUnit.Framework.Interfaces.TestStatus.Passed:
                    ExtentTest?.Pass("Test passed");
                    TestLogger.TestPass(testName);
                    break;

                case NUnit.Framework.Interfaces.TestStatus.Failed:
                    // Capture screenshot on failure
                    var screenshotBase64 =
                        ScreenshotHelper.CaptureScreenshotAsBase64(testName);

                    // Add screenshot to report
                    if (!string.IsNullOrEmpty(screenshotBase64))
                    {
                        ExtentTest?.Fail("Test failed",
                            MediaEntityBuilder
                                .CreateScreenCaptureFromBase64String(
                                    screenshotBase64, "Failure Screenshot")
                                .Build());
                    }
                    else
                    {
                        ExtentTest?.Fail($"Test failed: {errorMessage}");
                    }

                    TestLogger.TestFail(testName, errorMessage ?? "Unknown error");
                    break;

                case NUnit.Framework.Interfaces.TestStatus.Skipped:
                    ExtentTest?.Skip("Test skipped");
                    TestLogger.Warning($"TEST SKIPPED: {testName}");
                    break;
            }

            // Always quit driver
            DriverManager.QuitDriver();
            TestLogger.TestStep("Browser closed");
        }

        /// <summary>
        /// Helper to log steps inside tests
        /// Usage: LogStep("Entering username");
        /// </summary>
        protected void LogStep(string stepDescription)
        {
            ExtentTest?.Info($" -> {stepDescription}");
            TestLogger.TestStep(stepDescription);
        }
    }
}
