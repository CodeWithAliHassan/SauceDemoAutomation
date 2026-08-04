using OpenQA.Selenium;

namespace SauceDemoAutomation.Pages
{
    public class CartPage : BasePage
    {
        private readonly By cartTitle =
            By.ClassName("title");

        private readonly By cartItems =
            By.ClassName("cart_item");

        private readonly By checkoutButton =
            By.Id("checkout");

        private readonly By continueShoppingButton =
            By.Id("continue-shopping");

        public CartPage(IWebDriver driver)
            : base(driver)
        {
        }

        public bool IsCartPageDisplayed()
        {
            return IsDisplayed(cartTitle);
        }

        public int GetCartItemCount()
        {
            return driver.FindElements(cartItems).Count;
        }

        public bool IsProductInCart(string productName)
        {
            By product = By.XPath(
                $"//div[@class='cart_item']" +
                $"//div[@class='inventory_item_name' " +
                $"and normalize-space()='{productName}']"
            );

            return IsDisplayed(product);
        }

        public string GetProductName()
        {
            By productName =
                By.ClassName("inventory_item_name");

            return GetText(productName);
        }

        public string GetProductQuantity()
        {
            By quantity =
                By.ClassName("cart_quantity");

            return GetText(quantity);
        }

        public void RemoveProduct(string productName)
        {
            By removeButton = By.XPath(
                $"//div[@class='cart_item' " +
                $"and .//div[@class='inventory_item_name' " +
                $"and normalize-space()='{productName}']]" +
                $"//button"
            );

            Click(removeButton);
        }

        public void ClickCheckout()
        {
            Click(checkoutButton);
        }

        public void ContinueShopping()
        {
            Click(continueShoppingButton);
        }
    }
}