using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SauceDemoAutomation.Utilities;

namespace SauceDemoAutomation.Utilities
{
    public class WaitHelper
    {
        private readonly WebDriverWait wait;

        public WaitHelper(IWebDriver driver)
        {
            wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(ConfigReader.ExplicitWait)
            );

            wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException)
            );
        }

        public IWebElement WaitForElementVisible(By locator)
        {
            return wait.Until(driver =>
            {
                try
                {
                    var element = driver.FindElement(locator);

                    return element.Displayed ? element : null;
                }
                catch
                {
                    return null;
                }
            })!;
        }

        public IWebElement WaitForElementClickable(By locator)
        {
            return wait.Until(driver =>
            {
                try
                {
                    var element = driver.FindElement(locator);

                    return element.Displayed && element.Enabled
                        ? element
                        : null;
                }
                catch
                {
                    return null;
                }
            })!;
        }

        public bool WaitForElementInvisible(By locator)
        {
            return wait.Until(driver =>
            {
                try
                {
                    var element = driver.FindElement(locator);
                    return !element.Displayed;
                }
                catch (NoSuchElementException)
                {
                    return true;
                }
            });
        }

        public bool WaitForUrlContains(string value)
        {
            return wait.Until(driver =>
                driver.Url.Contains(value));
        }
    }
}