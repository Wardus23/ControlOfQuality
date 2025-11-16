using DemoblazeUITests.Pages;
using DemoblazeUITests.Config;
using NUnit.Framework;

namespace DemoblazeUITests.Tests
{
    [TestFixture]
    public class LoginTests : BaseTest
    {
        private HomePage homePage;
        private LoginPage loginPage;

        [SetUp]
        public void Setup()
        {
            SetupDriver();
            homePage = new HomePage(driver);
            loginPage = new LoginPage(driver);
        }

        [Test]
        public void Login_WithValidCredentials_ShouldSuccess()
        {
            homePage.NavigateToHome();
            
            homePage.ClickLogin();
            loginPage.PerformLogin(TestConfig.Users.Username, TestConfig.Users.Password);
            
            Assert.That(homePage.IsUserLoggedIn(), Is.True, 
                "Пользователь должен быть авторизован");
        }

        [TearDown]
        public void Teardown()
        {
            TeardownDriver();
        }
    }
}