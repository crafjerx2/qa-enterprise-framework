

using Microsoft.Extensions.Configuration;

namespace QAFramework.Core.Configuration
{
    /// <summary>
    /// Singleton configuration manager.
    /// Loads appsettings.json once and provides access across the framework.
    /// 
    /// SOLID Principles applied:
    /// - Single Responsibility: Only responsible for configuration loading
    /// - Open/Closed: New config sections can be added without modifying this class
    /// </summary>
    public sealed class ConfigurationManager
    {
        // Singleton pattern - thread safe with Lazy
        private static readonly Lazy<ConfigurationManager> _instance =
            new Lazy<ConfigurationManager>(() => new ConfigurationManager());

        private readonly FrameworkConfiguration _configuration;

        // Private constructor - nobody can create an instance directly
        private ConfigurationManager()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();  // Environment variables override appsettings
            
            var config = builder.Build();

            _configuration = new FrameworkConfiguration();
            config.Bind(_configuration);
        }

        /// <summary>
        /// Global access point to the single instance
        /// </summary>
        public static ConfigurationManager Instance => _instance.Value;

        /// <summary>
        /// Full configuration object
        /// </summary>
        public FrameworkConfiguration Settings => _configuration;

        // Convenience properties for most used settings
        public string BaseUrl => _configuration.Application.BaseUrl;
        public string  ApiBaseUrl => _configuration.Application.ApiBaseUrl;
        public string BrowserType => _configuration.Browser.Type;
        public bool IsHeadless => _configuration.Browser.Headless;


    }
}
