using DemoblazeUITests.Pages;
using DemoblazeUITests.Config;
using NUnit.Framework;

namespace DemoblazeUITests.Tests
{
    [TestFixture]
    public class CrossBrowserCartTests : BaseTest
    {
        private HomePage homePage;
        private ProductPage productPage;
        private CartPage cartPage;

        [Test]
        [TestCase(TestConfig.CHROME_BROWSER)]
        [TestCase(TestConfig.FIREFOX_BROWSER)]
        public void AddProduct_ToCart_ShouldSuccess_InDifferentBrowsers(string browser)
        {
            SetupRemoteDriver(browser);
            homePage = new HomePage(driver);
            productPage = new ProductPage(driver);
            cartPage = new CartPage(driver);
            
            Console.WriteLine($"🚀 Запуск теста корзины в браузере: {GetBrowserInfo()}");

            homePage.NavigateToHome();
            homePage.OpenProduct(TestConfig.TestData.ProductToAdd);
            productPage.AddProductToCart();
            homePage.OpenCart();
            
            var itemsCount = cartPage.GetCartItemsCount();
            Assert.That(itemsCount, Is.GreaterThan(0), 
                $"В корзине должен быть хотя бы один товар в браузере {browser}");
                
            Console.WriteLine($"✅ Тест корзины успешно завершен в {GetBrowserInfo()}");
        }

        [TearDown]
        public void Teardown()
        {
            TeardownDriver();
        }
    }
}