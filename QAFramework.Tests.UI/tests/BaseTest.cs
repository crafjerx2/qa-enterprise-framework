
using QAFramework.Core.Drivers;
using QAFramework.Core.Enums;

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
        [SetUp]
        public virtual void SetUp() 
        {
            DriverManager.InitializeDriver(BrowserType.Chrome);
        }

        [TearDown]
        public virtual void TearDown()
        { 
            DriverManager.QuitDriver();
        }
    }
}
