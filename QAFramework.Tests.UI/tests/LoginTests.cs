
using QAFramework.Core.Configuration;
using QAFramework.Core.Pages;

namespace QAFramework.Tests.UI.tests
{
    /// <summary>
    /// Tests for Login functionality on SauceDemo.
    /// 
    /// Notice how tests read like plain English:
    /// - No locators in tests
    /// - No waits in tests  
    /// - No driver management in tests
    /// All complexity is hidden in Page Objects and BaseTest
    /// </summary>
    [TestFixture]
    [Category("Smoke")]
    public class LoginTests : BaseTest
    {
        private LoginPage _loginPage = null!;
        private string _validUsername = null!;
        private string _validPassword = null!;

        [SetUp]
        public override void SetUp()
        {
            base.SetUp(); // Initialize driver

            _loginPage = new LoginPage();
            _validUsername = ConfigurationManager.Instance
                .Settings.TestData.Username;
            _validPassword = ConfigurationManager.Instance
                .Settings.TestData.Password;
        }

        [Test]
        [Description("Verify login page loads successfully")]
        public void LoginPage_ShouldLoad_Successfully()
        {
            // Arrange & Act
            LogStep("Opening login page");
            _loginPage.Open();

            // Assert
            LogStep("Verifying page is loaded");
            Assert.Multiple(() =>
            {
                Assert.That(_loginPage.IsLoaded(),
                    Is.True, "Login page should be loaded");
                Assert.That(_loginPage.PageTitle,
                    Does.Contain("Swag Labs"),
                    "Page title should contain 'Swag Labs'");
            });
        }

        [Test]
        [Description("Verify successful login with valid credentials")]
        public void Login_WithValidCredentials_ShouldSucceed()
        {
            // Arrange
            LogStep("Opening login page");
            _loginPage.Open();

            // Act
            LogStep($"Logging in with username: {_validUsername}");
            _loginPage.LoginWith(_validUsername, _validPassword);

            // Assert
            LogStep("Verifying redirect to inventory page");
            Assert.That(_loginPage.CurrentUrl,
                Does.Contain("inventory"),
                "Should redirect to inventory page after login");
        }

        [Test]
        [Description("Verify error message with invalid credentials")]
        public void Login_WithInvalidCredentials_ShouldShowError()
        {
            // Arrange
            LogStep("Opening login page");
            _loginPage.Open();

            // Act
            LogStep("Attempting login with wrong credentials");
            _loginPage.LoginWith("wrong_user", "wrong_password");

            // Assert
            LogStep("Verifying error message is displayed");
            Assert.Multiple(() =>
            {
                Assert.That(_loginPage.HasError(),
                    Is.True, "Error message should be displayed");
                Assert.That(_loginPage.GetErrorMessage(),
                    Does.Contain("Username and password do not match"),
                    "Error message should mention credentials mismatch");
            });
        }

        [Test]
        [Description("Verify error when username is empty")]
        public void Login_WithEmptyUsername_ShouldShowError()
        {
            // Arrange
            LogStep("Opening login page");
            _loginPage.Open();

            // Act
            LogStep("Attempting login with empty username");
            _loginPage.LoginWith("", _validPassword);

            // Assert
            LogStep("Verifying error is shown");
            Assert.That(_loginPage.HasError(),
                Is.True, "Error should show for empty username");
        }

        [Test]
        [Description("THIS TEST FAILS ON PURPOSE - to show screenshot on failure")]
        [Category("Demo")]
        public void Login_FailingTest_ShouldCaptureScreenshot()
        {
            LogStep("Opening login page");
            _loginPage.Open();

            LogStep("This assertion will fail on purpose");
            Assert.That(_loginPage.PageTitle,
                Is.EqualTo("This will fail"),
                "Intentional failure to demonstrate screenshot capture");
        }
    }
}
