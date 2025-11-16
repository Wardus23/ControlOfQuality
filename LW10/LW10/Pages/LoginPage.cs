using OpenQA.Selenium;

namespace DemoblazeUITests.Pages
{
    public class LoginPage : BasePage
    {
        private By UsernameInput => By.Id("loginusername");
        private By PasswordInput => By.Id("loginpassword");
        private By LoginButton => By.XPath("//button[contains(text(), 'Log in')]");
        private By CloseButton => By.XPath("//div[@id='logInModal']//button[contains(text(), 'Close')]");

        public LoginPage(IWebDriver driver) : base(driver) { }

        public void EnterUsername(string username)
        {
            EnterText(UsernameInput, username);
        }

        public void EnterPassword(string password)
        {
            EnterText(PasswordInput, password);
        }

        public void ClickLogin()
        {
            ClickElement(LoginButton);
        }

        public void CloseLoginModal()
        {
            ClickElement(CloseButton);
        }

        public void PerformLogin(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            ClickLogin();
            
            Wait.Until(d => !IsElementVisible(LoginButton));
        }
    }
}