
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;
using QAFramework.Core.Configuration;

namespace QAFramework.Tests.UI.Reporting
{
    /// <summary>
    /// Manages ExtentReports lifecycle.
    /// Creates beautiful HTML test reports.
    /// 
    /// Pattern: Singleton - one report per test session
    /// This is equivalent to ExtentReports in Java Selenium projects
    /// </summary>
    public sealed class ExtentReportManager
    {
        private static readonly Lazy<ExtentReportManager> _instance =
            new Lazy<ExtentReportManager>(new ExtentReportManager());

        private ExtentReports? _extentReports;
        private readonly string _reportPath;

        private ExtentReportManager()
        {
            var config = ConfigurationManager.Instance.Settings.Reporting;
            var reportDirectory = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                config.ReportPath);

            Directory.CreateDirectory(reportDirectory);

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            _reportPath = Path.Combine(
                reportDirectory,
                $"TestReport_{timestamp}.html");
        }

        /// <summary>
        /// Initialize the report - call once per test session
        /// </summary>
        public void InitializeReport()
        {
            var htmlReporter = new ExtentSparkReporter(_reportPath);

            htmlReporter.Config.DocumentTitle = "QA Enterprise Framework";
            htmlReporter.Config.ReportName =
                ConfigurationManager.Instance.Settings.Reporting.ReportName;
            htmlReporter.Config.Theme = Theme.Dark;
            htmlReporter.Config.Encoding = "utf-8";

            _extentReports = new ExtentReports();
            _extentReports.AttachReporter(htmlReporter);

            // System info shown in report
            _extentReports.AddSystemInfo("Framework", "QA Enterprise Framework");
            _extentReports.AddSystemInfo("Author", "Carlos Pineda");
            _extentReports.AddSystemInfo("Environment", "QA");
            _extentReports.AddSystemInfo("Browser",
                ConfigurationManager.Instance.BrowserType);
            _extentReports.AddSystemInfo("OS",
                Environment.OSVersion.ToString());
            _extentReports.AddSystemInfo(".NET Version",
                Environment.Version.ToString());
        }
        /// <summary>
        /// Creates a new test entry in the report
        /// </summary>
        public ExtentTest CreateTest(string testName, string description = "")
        {
            if (_extentReports == null)
                throw new InvalidOperationException(
                    "Report not initialized. Call InitializeReport() first.");

            return _extentReports.CreateTest(testName, description);
        }
        /// <summary>
        /// Flush and save the report - call at end of test session
        /// </summary>
        public void FlushReport()
        {
            _extentReports?.Flush();
        }

        public static ExtentReportManager Instance => _instance.Value;
        public string ReportPath => _reportPath;
    }
}
