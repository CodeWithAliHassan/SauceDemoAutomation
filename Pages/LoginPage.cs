using OpenQA.Selenium;

namespace SauceDemoAutomation.Pages
{
    internal static class LoggerHelper
    {
        public static void Info(string message)
        {
            System.Console.WriteLine(message);
        }
    }

    public class LoginPage : BasePage
    {
        private readonly By usernameField =
            By.Id("user-name");

        private readonly By passwordField =
            By.Id("password");

        private readonly By loginButton =
            By.Id("login-button");

        private readonly By errorMessage =
            By.CssSelector("[data-test='error']");

        public LoginPage(IWebDriver driver)
            : base(driver)
        {
        }

        public void EnterUsername(string username)
        {
            Type(usernameField, username);
        }

        public void EnterPassword(string password)
        {
            Type(passwordField, password);
        }

        public void ClickLogin()
        {
            Click(loginButton);
        }

        public void Login(string username, string password)
        {
              LoggerHelper.Info(
        $"Attempting login with user: {username}"
                    );
            EnterUsername(username);
            EnterPassword(password);
            ClickLogin();
        }

        public string GetErrorMessage()
        {
            return GetText(errorMessage);
        }

        public bool IsErrorMessageDisplayed()
{
    return IsDisplayed(errorMessage);
}
    }
}