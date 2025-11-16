using DemoblazeUITests.Pages;
using DemoblazeUITests.Config;
using NUnit.Framework;

namespace DemoblazeUITests.Tests
{
    [TestFixture]
    public class CrossBrowserLoginTests : BaseTest
    {
        private HomePage homePage;
        private LoginPage loginPage;

        [Test]
        [TestCase(TestConfig.CHROME_BROWSER)]
        [TestCase(TestConfig.FIREFOX_BROWSER)]
        public void Login_WithValidCredentials_ShouldSuccess_InDifferentBrowsers(string browser)
        {
            SetupRemoteDriver(browser);
            homePage = new HomePage(driver);
            loginPage = new LoginPage(driver);
            
            Console.WriteLine($"🚀 Запуск теста авторизации в браузере: {GetBrowserInfo()}");

            homePage.NavigateToHome();
            homePage.ClickLogin();
            loginPage.PerformLogin(TestConfig.Users.Username, TestConfig.Users.Password);
            
            Assert.That(homePage.IsUserLoggedIn(), Is.True, 
                $"Пользователь должен быть авторизован в браузере {browser}");
                
            var welcomeMessage = homePage.GetWelcomeMessage();
            Assert.That(welcomeMessage, Does.Contain("Welcome"),
                $"Сообщение должно содержать приветствие в браузере {browser}");
                
            Console.WriteLine($"✅ Тест авторизации успешно завершен в {GetBrowserInfo()}");
        }

        [TearDown]
        public void Teardown()
        {
            TeardownDriver();
        }
    }
}