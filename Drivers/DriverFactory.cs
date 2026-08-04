using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using SauceDemoAutomation.Utilities;

namespace SauceDemoAutomation.Drivers
{
   public class DriverFactory
    {
        public static IWebDriver GetDriver()
        {
            ChromeOptions options = new ChromeOptions();

            options.AddExcludedArgument("enable-automation");
            options.AddExcludedArgument("enable-logging");

            options.AddAdditionalOption("useAutomationExtension", false);

            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-features=Translate");
            options.AddArgument("--lang=en-US");

            IWebDriver driver = new ChromeDriver(options);

            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

            return driver;
        }
    }
}