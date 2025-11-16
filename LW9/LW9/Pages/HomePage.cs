using OpenQA.Selenium;
using DemoblazeUITests.Config; 

namespace DemoblazeUITests.Pages
{
    public class HomePage : BasePage
    {
        private By LoginLink => By.Id("login2");
        private By WelcomeUserLabel => By.Id("nameofuser");
        private By ProductLink(string productName) => By.XPath($"//a[contains(text(), '{productName}')]");
        private By CartLink => By.Id("cartur");
        private By HomeLink => By.XPath("//a[contains(text(), 'Home')]");

        public HomePage(IWebDriver driver) : base(driver) { }

        public void NavigateToHome()
        {
            Driver.Navigate().GoToUrl(TestConfig.BaseUrl);
        }

        public void ClickLogin()
        {
            ClickElement(LoginLink);
        }

        public string GetWelcomeMessage()
        {
            return GetElementText(WelcomeUserLabel);
        }

        public bool IsUserLoggedIn()
        {
            return IsElementVisible(WelcomeUserLabel);
        }

        public void OpenProduct(string productName)
        {
            ClickElement(ProductLink(productName));
        }

        public void OpenCart()
        {
            ClickElement(CartLink);
        }

        public void GoToHome()
        {
            ClickElement(HomeLink);
        }
    }
}