using NUnit.Framework;
using SauceDemoAutomation.Pages;

namespace SauceDemoAutomation.Tests
{
    public class CartTests : TestBase
    {
        private LoginPage loginPage = null!;
        private ProductsPage productsPage = null!;
        private CartPage cartPage = null!;

        [SetUp]
        public void TestSetup()
        {
            loginPage = new LoginPage(driver);
            productsPage = new ProductsPage(driver);
            cartPage = new CartPage(driver);

            loginPage.Login(
                "standard_user",
                "secret_sauce"
            );

            productsPage.AddProduct(
                "Sauce Labs Backpack"
            );

            productsPage.GoToCart();
        }

        [Test]
        public void VerifyCartPageDisplayed()
        {
            Assert.That(
                cartPage.IsCartPageDisplayed(),
                Is.True,
                "Cart page was not displayed."
            );
        }

        [Test]
        public void VerifyProductInCart()
        {
            Assert.That(
                cartPage.IsProductInCart(
                    "Sauce Labs Backpack"
                ),
                Is.True,
                "Sauce Labs Backpack was not found in cart."
            );
        }

        [Test]
        public void VerifyCartItemCount()
        {
            Assert.That(
                cartPage.GetCartItemCount(),
                Is.EqualTo(1),
                "Cart should contain exactly one product."
            );
        }

        [Test]
        public void VerifyProductQuantity()
        {
            Assert.That(
                cartPage.GetProductQuantity(),
                Is.EqualTo("1"),
                "Product quantity should be 1."
            );
        }

        [Test]
        public void RemoveProductFromCart()
        {
            cartPage.RemoveProduct(
                "Sauce Labs Backpack"
            );

            Assert.That(
                cartPage.GetCartItemCount(),
                Is.EqualTo(0),
                "Product was not removed from cart."
            );
        }
    }
}