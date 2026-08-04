using OpenQA.Selenium;

namespace SauceDemoAutomation.Pages
{
    public class CheckoutPage : BasePage
    {
        private readonly By checkoutTitle =
            By.ClassName("title");

        private readonly By firstName =
            By.Id("first-name");

        private readonly By lastName =
            By.Id("last-name");

        private readonly By postalCode =
            By.Id("postal-code");

        private readonly By continueButton =
            By.Id("continue");

        private readonly By finishButton =
            By.Id("finish");

        private readonly By confirmationMessage =
            By.ClassName("complete-header");

        public CheckoutPage(IWebDriver driver)
            : base(driver)
        {
        }

        public bool IsCheckoutPageDisplayed()
        {
            return IsDisplayed(checkoutTitle);
        }

        public void EnterFirstName(string value)
        {
            Type(firstName, value);
        }

        public void EnterLastName(string value)
        {
            Type(lastName, value);
        }

        public void EnterPostalCode(string value)
        {
            Type(postalCode, value);
        }

        public void ClickContinue()
        {
            Click(continueButton);
        }

        public void ClickFinish()
        {
            Click(finishButton);
        }

        public string GetConfirmationMessage()
        {
            return GetText(confirmationMessage);
        }

        public bool IsOrderCompleted()
        {
            return IsDisplayed(confirmationMessage);
        }
    }
}