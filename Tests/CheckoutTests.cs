using NUnit.Framework;
using SauceDemoAutomation.Pages;

namespace SauceDemoAutomation.Tests
{
    public class CheckoutTests : TestBase
    {
        private LoginPage loginPage = null!;
        private ProductsPage productsPage = null!;
        private CartPage cartPage = null!;
        private CheckoutPage checkoutPage = null!;

        [SetUp]
        public void TestSetup()
        {
            loginPage = new LoginPage(driver);
            productsPage = new ProductsPage(driver);
            cartPage = new CartPage(driver);
            checkoutPage = new CheckoutPage(driver);

            // Login
            loginPage.Login(
                "standard_user",
                "secret_sauce"
            );

            // Add product
            productsPage.AddProduct(
                "Sauce Labs Backpack"
            );

            // Open cart
            productsPage.GoToCart();

            // Checkout
            cartPage.ClickCheckout();
        }

        [Test]
        public void VerifyCheckoutPageDisplayed()
        {
            Assert.That(
                checkoutPage.IsCheckoutPageDisplayed(),
                Is.True,
                "Checkout page was not displayed."
            );
        }

        [Test]
        public void CompletePurchase()
        {
            checkoutPage.EnterFirstName("Ali");
            checkoutPage.EnterLastName("Hassan");
            checkoutPage.EnterPostalCode("60000");

            checkoutPage.ClickContinue();

            checkoutPage.ClickFinish();

            Assert.That(
                checkoutPage.IsOrderCompleted(),
                Is.True,
                "Order was not completed."
            );

            Assert.That(
                checkoutPage.GetConfirmationMessage(),
                Does.Contain("Thank you for your order"),
                "Incorrect order confirmation message."
            );
        }
    }
}