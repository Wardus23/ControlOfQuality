using DemoblazeUITests.Pages;
using DemoblazeUITests.Config;
using NUnit.Framework;

namespace DemoblazeUITests.Tests
{
    [TestFixture]
    public class CartTests : BaseTest 
    {
        private HomePage homePage;
        private ProductPage productPage;
        private CartPage cartPage;

        [SetUp]
        public void Setup()
        {
            SetupDriver();
            homePage = new HomePage(driver);
            productPage = new ProductPage(driver);
            cartPage = new CartPage(driver);
        }

        [Test]
        public void AddProduct_ToCart_ShouldSuccess()
        {
            homePage.NavigateToHome();
            
            homePage.OpenProduct(TestConfig.TestData.ProductToAdd);
            productPage.AddProductToCart();
            homePage.OpenCart();
            
            var itemsCount = cartPage.GetCartItemsCount();
            Assert.That(itemsCount, Is.GreaterThan(0), 
                "В корзине должен быть хотя бы один товар");
        }

        [TearDown]
        public void Teardown()
        {
            TeardownDriver();
        }
    }
}