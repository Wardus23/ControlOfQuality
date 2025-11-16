using DemoblazeUITests.Pages;
using DemoblazeUITests.Config;
using NUnit.Framework;

namespace DemoblazeUITests.Tests
{
    [TestFixture]
    public class SearchTests : BaseTest 
    {
        private HomePage homePage;
        private ProductPage productPage;

        [SetUp]
        public void Setup()
        {
            SetupDriver();
            homePage = new HomePage(driver);
            productPage = new ProductPage(driver);
        }

        [Test]
        public void SearchProduct_InCatalog_ShouldDisplayProduct()
        {
            homePage.NavigateToHome();

            homePage.OpenProduct(TestConfig.TestData.SearchProduct);

            var productTitle = productPage.GetProductTitle();
            Assert.That(productTitle, Is.Not.Empty, 
                "Название товара должно отображаться");
        }

        [TearDown]
        public void Teardown()
        {
            TeardownDriver();
        }
    }
}