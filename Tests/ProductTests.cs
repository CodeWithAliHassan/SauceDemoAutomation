using NUnit.Framework;
using SauceDemoAutomation.Pages;

namespace SauceDemoAutomation.Tests
{
    public class ProductTests : TestBase
    {
        private LoginPage loginPage = null!;
        private ProductsPage productsPage = null!;

        [SetUp]
        public void TestSetup()
        {
            loginPage = new LoginPage(driver);
            productsPage = new ProductsPage(driver);

            loginPage.Login(
                "standard_user",
                "secret_sauce"
            );
        }

        [Test]
        public void VerifyProductsPageDisplayed()
        {
            Assert.That(
                productsPage.IsProductsPageDisplayed(),
                Is.True,
                "Products page was not displayed."
            );
        }

        [Test]
        public void VerifyProductCount()
        {
            Assert.That(
                productsPage.CountProducts(),
                Is.EqualTo(6),
                "Expected 6 products."
            );
        }

        [Test]
        public void VerifyBackpackDisplayed()
        {
            Assert.That(
                productsPage.IsProductDisplayed(
                    "Sauce Labs Backpack"
                ),
                Is.True,
                "Sauce Labs Backpack was not displayed."
            );
        }

        [Test]
        public void AddProductToCart()
        {
            productsPage.AddProduct(
                "Sauce Labs Backpack"
            );

            productsPage.GoToCart();

            Assert.That(
                driver.Url,
                Does.Contain("cart.html"),
                "Cart page did not open."
            );
        }

        [Test]
        public void SortProductsByPriceLowToHigh()
        {
            productsPage.SortProducts(
                "Price (low to high)"
            );

            Assert.That(
                productsPage.IsProductsPageDisplayed(),
                Is.True,
                "Products page is not displayed after sorting."
            );
        }
    }
}