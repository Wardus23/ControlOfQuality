using OpenQA.Selenium;

namespace DemoblazeUITests.Pages
{
    public class CartPage : BasePage
    {
        // Локаторы
        private By PlaceOrderButton => By.XPath("//button[contains(text(), 'Place Order')]");
        private By OrderModal => By.Id("orderModal");
        private By OrderNameInput => By.Id("name");
        private By OrderCountryInput => By.Id("country");
        private By OrderCityInput => By.Id("city");
        private By OrderCardInput => By.Id("card");
        private By OrderMonthInput => By.Id("month");
        private By OrderYearInput => By.Id("year");
        private By PurchaseButton => By.XPath("//button[contains(text(), 'Purchase')]");
        private By SuccessMessage => By.XPath("//div[contains(@class, 'sweet-alert')]//h2");
        private By CartItems => By.XPath("//tbody/tr");
        private By TotalPrice => By.Id("totalp");

        public CartPage(IWebDriver driver) : base(driver) { }

        public void ClickPlaceOrder()
        {
            ClickElement(PlaceOrderButton);
        }

        public void FillOrderForm(string name, string country, string city, string card, string month, string year)
        {
            EnterText(OrderNameInput, name);
            EnterText(OrderCountryInput, country);
            EnterText(OrderCityInput, city);
            EnterText(OrderCardInput, card);
            EnterText(OrderMonthInput, month);
            EnterText(OrderYearInput, year);
        }

        public void ClickPurchase()
        {
            ClickElement(PurchaseButton);
        }

        public string GetSuccessMessage()
        {
            return GetElementText(SuccessMessage);
        }

        public int GetCartItemsCount()
        {
            return Driver.FindElements(CartItems).Count;
        }

        public string GetTotalPrice()
        {
            return GetElementText(TotalPrice);
        }

        public void CompletePurchase(string name, string country, string city, string card, string month, string year)
        {
            ClickPlaceOrder();
            WaitForElement(OrderModal);
            FillOrderForm(name, country, city, card, month, year);
            ClickPurchase();
        }
    }
}