using OpenQA.Selenium;
using QAFramework.Core.Configuration;

namespace QAFramework.Core.Pages
{
    /// <summary>
    /// Page Object for SauceDemo Login page.
    /// URL: https://www.saucedemo.com
    /// 
    /// Pattern: Page Object Model
    /// - Locators are private - tests don't know HOW to find elements
    /// - Methods expose WHAT you can do on the page
    /// - Tests read like plain English
    /// </summary>
    public class LoginPage : BasePage
    {
        // Locators - private, encapsulated here
        private readonly By _usernameInput = By.Id("user-name");
        private readonly By _passwordInput = By.Id("password");
        private readonly By _loginButton = By.Id("login-button");
        private readonly By _errorMessage = By.CssSelector("[data-test='error']");
        private readonly By _loginLogo = By.ClassName("login_logo");

        private readonly string _pageUrl;

        public LoginPage()
        {
            _pageUrl = ConfigurationManager.Instance.BaseUrl;
        }

        /// <summary>
        /// Opens the login page
        /// </summary>
        public LoginPage Open()
        {
            NavigateTo(_pageUrl);
            return this; // Fluent interface - allows chaining
        }

        /// <summary>
        /// Enters username in the field
        /// </summary>
        public LoginPage EnterUsername(string username)
        {
            TypeText(_usernameInput, username);
            return this;
        }

        /// <summary>
        /// Enters password in the field
        /// </summary>
        public LoginPage EnterPassword(string password)
        {
            TypeText(_passwordInput, password);
            return this;
        }

        /// <summary>
        /// Clicks the login button
        /// </summary>
        public void ClickLogin()
        {
            ClickElement(_loginButton);
        }

        /// <summary>
        /// Complete login flow in one method
        /// </summary>
        public void LoginWith(string username, string password)
        {
            EnterUsername(username)
                .EnterPassword(password)
                .ClickLogin();
        }

        // --- Assertions support ---
        public bool IsLoaded() => IsElementDisplayed(_loginLogo);
        public bool HasError() => IsElementDisplayed(_errorMessage);
        public string GetErrorMessage() => GetText(_errorMessage);
    }
}
