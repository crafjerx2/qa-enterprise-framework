using Serilog;
using Serilog.Events;
using QAFramework.Core.Configuration;


namespace QAFramework.Core.Logging
{
    /// <summary>
    /// Centralized logging for the framework using Serilog.
    /// 
    /// SOLID - Single Responsibility: Only handles logging
    /// Pattern: Facade - simplifies Serilog's complex API
    /// 
    /// Why Serilog?
    /// - Structured logging (key-value pairs, not just strings)
    /// - Multiple outputs simultaneously (console + file)
    /// - Same concept as Log4j in Java but more modern
    /// </summary>
    public class TestLogger
    {
        private static ILogger? _logger;
        private static readonly object _lock = new object();

        /// <summary>
        /// Initialize logger - call once at test session start
        /// </summary>
        public static void Initialize()
        {
            if (_logger != null) return;

            var config = ConfigurationManager.Instance.Settings.Logging;
            var logPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    config.logFilePath);

            // Create logs directory if it doesn't exist
            var logDirectory = Path.GetDirectoryName(logPath);
            if (!string.IsNullOrEmpty(logDirectory))
                Directory.CreateDirectory(logDirectory);

            _logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(
                    outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}",
                    restrictedToMinimumLevel: LogEventLevel.Information)
                .WriteTo.File(
                    logPath,
                    outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff} {Level:u3}] [{SourceContext}] {Message:lj}{NewLine}{Exception}",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7)
                .CreateLogger();

            _logger.Information("=== Test Session Started ===");
        }

        public static void Info(string message)
        {
            GetLogger().Information(message);
        }

        public static void Debug(string message)
        {
            GetLogger().Debug(message);
        }

        public static void Warning(string message)
        {
            GetLogger().Warning(message);
        }

        public static void Error(string message)
        {
            GetLogger().Error(message);
        }

        public static void Error(string message, Exception ex)
        {
            GetLogger().Error(ex, message);
        }

        public static void TestStart(string testName)
        {
            GetLogger().Information("TEST STARTED: {TestName}", testName);
        }

        public static void TestPass(string testName)
        {
            GetLogger().Information("TEST PASSED: {TestName}", testName);
        }

        public static void TestFail(string testName, string reason)
        {
            GetLogger().Information("TEST FAILED: {TestName} | Reason: {Reason}", testName, reason);
        }

        public static void TestStep(string stepDescription)
        {
            GetLogger().Information(" -> STEP: {Step}", stepDescription);
        }

        private static ILogger GetLogger() { 
            if (_logger == null)
                Initialize();
            return _logger;
        }

    }
}
