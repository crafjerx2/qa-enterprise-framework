
namespace  QAFramework.Core.Constants
{
    /// <summary>
    /// Framework-wide constants to avoid magic strings
    /// </summary>
    public static class FrameworkConstansts
    {
        public static class Timeouts
        {
            public const int DefaultImplicitWait = 10;
            public const int DefaultExplicitWait = 20;
            public const int DefaultPageLoad = 30;
            public const int ShortWait = 5;
            public const int LongWait = 60;
        }

        public static class Browser 
        {
            public const string Chrome = "Chrome";
            public const string Firefox = "Firefox";
            public const string Edge = "Edge";
        }

        public static class TestCategories
        {
            public const string Smoke = "Smoke";
            public const string Regression = "Regression";
            public const string E2E = "E2E";
            public const string API = "API";
        }

    }
}
