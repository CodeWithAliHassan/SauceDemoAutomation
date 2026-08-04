using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemoAutomation.Pages
{
    public class ProductsPage : BasePage
    {
        private readonly By pageTitle =
            By.ClassName("title");

        private readonly By cartIcon =
            By.ClassName("shopping_cart_link");

        private readonly By productItems =
            By.CssSelector("[data-test='inventory-item']");

        private readonly By sortDropdown =
            By.CssSelector("[data-test='product-sort-container']");

        public ProductsPage(IWebDriver driver)
            : base(driver)
        {
        }

        public bool IsProductsPageDisplayed()
        {
            return IsDisplayed(pageTitle);
        }

        public string GetPageTitle()
        {
            return GetText(pageTitle);
        }

        public int CountProducts()
        {
            return driver.FindElements(productItems).Count;
        }

        public bool IsProductDisplayed(string productName)
        {
            By product = By.XPath(
                $"//div[@data-test='inventory-item-name' and normalize-space()='{productName}']"
            );

            return IsDisplayed(product);
        }

        public void AddProduct(string productName)
        {
            By addButton = By.XPath(
                $"//div[@data-test='inventory-item-name' and normalize-space()='{productName}']" +
                "/ancestor::div[@data-test='inventory-item']" +
                "//button[contains(@data-test,'add-to-cart')]"
            );

            Click(addButton);
        }

        public void RemoveProduct(string productName)
        {
            By removeButton = By.XPath(
                $"//div[@data-test='inventory-item-name' and normalize-space()='{productName}']" +
                "/ancestor::div[@data-test='inventory-item']" +
                "//button[contains(@data-test,'remove')]"
            );

            Click(removeButton);
        }

        public void GoToCart()
        {
            Click(cartIcon);
        }

        public void SortProducts(string visibleText)
        {
            var dropdown =
                waitHelper.WaitForElementVisible(sortDropdown);

            var select = new SelectElement(dropdown);

            select.SelectByText(visibleText);
        }
    }
}