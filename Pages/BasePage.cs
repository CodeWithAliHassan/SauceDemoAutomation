using OpenQA.Selenium;

namespace SauceDemoAutomation.Pages
{
    public class BasePage
    {
        protected readonly IWebDriver driver;
        protected readonly Utilities.WaitHelper waitHelper;

        public BasePage(IWebDriver driver)
        {
            this.driver = driver;
            waitHelper = new Utilities.WaitHelper(driver);
        }

        protected void Click(By locator)
        {
            var element = waitHelper.WaitForElementClickable(locator);
            element.Click();
        }

        protected void Type(By locator, string text)
        {
            var element = waitHelper.WaitForElementVisible(locator);

            element.Clear();
            element.SendKeys(text);
        }

        protected string GetText(By locator)
        {
            var element = waitHelper.WaitForElementVisible(locator);

            return element.Text;
        }

        protected bool IsDisplayed(By locator)
        {
            try
            {
                return waitHelper.WaitForElementVisible(locator).Displayed;
            }
            catch
            {
                return false;
            }
        }

        protected void Clear(By locator)
        {
            var element = waitHelper.WaitForElementVisible(locator);
            element.Clear();
        }
    }
}