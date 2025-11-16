using OpenQA.Selenium;

namespace DemoblazeUITests.Pages
{
    public class ProductPage : BasePage
    {
        private By ProductTitle => By.XPath("//h2[@class='name']");
        private By ProductPrice => By.XPath("//h3[@class='price-container']");
        private By AddToCartButton => By.XPath("//a[contains(text(), 'Add to cart')]");
        private By ProductDescription => By.XPath("//div[@id='more-information']//p");

        public ProductPage(IWebDriver driver) : base(driver) { }

        public string GetProductTitle()
        {
            return GetElementText(ProductTitle);
        }

        public string GetProductPrice()
        {
            return GetElementText(ProductPrice);
        }

        public void ClickAddToCart()
        {
            ClickElement(AddToCartButton);
        }

        public void AddProductToCart()
        {
            ClickAddToCart();
            
            Wait.Until(d =>
            {
                try
                {
                    var alert = Driver.SwitchTo().Alert();
                    alert.Accept();
                    return true;
                }
                catch
                {
                    return false;
                }
            });
        }
    }
}