using DemoblazeUITests.Pages;
using DemoblazeUITests.Config;
using NUnit.Framework;

namespace DemoblazeUITests.Tests
{
    [TestFixture]
    public class CrossBrowserSearchTests : BaseTest
    {
        private HomePage homePage;
        private ProductPage productPage;

        [Test]
        [TestCase(TestConfig.CHROME_BROWSER)]
        [TestCase(TestConfig.FIREFOX_BROWSER)]
        public void SearchProduct_InCatalog_ShouldDisplayProduct_InDifferentBrowsers(string browser)
        {
            SetupRemoteDriver(browser);
            homePage = new HomePage(driver);
            productPage = new ProductPage(driver);
            
            Console.WriteLine($"🚀 Запуск теста поиска в браузере: {GetBrowserInfo()}");

            homePage.NavigateToHome();
            homePage.OpenProduct(TestConfig.TestData.SearchProduct);
            
            var productTitle = productPage.GetProductTitle();
            Assert.That(productTitle, Is.Not.Empty, 
                $"Название товара должно отображаться в браузере {browser}");
                
            Console.WriteLine($"✅ Тест поиска успешно завершен в {GetBrowserInfo()}");
        }

        [TearDown]
        public void Teardown()
        {
            TeardownDriver();
        }
    }
}