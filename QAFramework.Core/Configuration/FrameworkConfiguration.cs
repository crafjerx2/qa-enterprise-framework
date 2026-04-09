namespace QAFramework.Core.Configuration
{
    /// <summary>
    /// Strongly-typed configuration models.
    /// Each class maps directly to a section in appsettings.json
    /// </summary>
    public class FrameworkConfiguration
    {
        public BrowserConfiguration Browser { get; set; } = new();
        public ApplicationConfiguration Application { get; set; } = new();
        public TestDataConfiguration TestData { get; set; } = new();
        public LoggingConfiguration Logging { get; set; } = new();
        public ReportingConfiguration Reporting { get; set; } = new();

    }

    public class BrowserConfiguration
    {
        public string Type { get; set; } = "Chrome";
        public bool Headless { get; set; } = false;
        public int ImplicitWait { get; set; } = 10;
        public int ExplicitWait { get; set; } = 20;
        public int PageLoadTimeout { get; set; } = 30;
    }

    public class ApplicationConfiguration
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string ApiBaseUrl { get; set; } = string.Empty;
    }

    public class TestDataConfiguration
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoggingConfiguration
    {
        public string LogLevel { get; set; } = "Debug";
        public string logFilePath { get; set; } = "logs/test-execution.log";
    }

    public class ReportingConfiguration
    {
        public string ReportPath { get; set; } = "Report";
        public string ReportName { get; set; } = "QA Framework Report";
    }



    }
