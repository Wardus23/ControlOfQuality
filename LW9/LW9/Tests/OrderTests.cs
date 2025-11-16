using DemoblazeUITests.Pages;
using DemoblazeUITests.Config;
using NUnit.Framework;

namespace DemoblazeUITests.Tests
{
    [TestFixture]
    public class OrderTests : BaseTest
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
        public void CompleteOrder_WithValidData_ShouldSuccess()
        {
            homePage.NavigateToHome();
            homePage.OpenProduct(TestConfig.TestData.ProductToAdd);
            productPage.AddProductToCart();
            homePage.OpenCart();
            
            cartPage.CompletePurchase(
                TestConfig.TestData.OrderName,
                TestConfig.TestData.OrderCountry,
                TestConfig.TestData.OrderCity,
                TestConfig.TestData.OrderCard,
                TestConfig.TestData.OrderMonth,
                TestConfig.TestData.OrderYear
            );
            
            var successMessage = cartPage.GetSuccessMessage();
            Assert.That(successMessage, Does.Contain("Thank you for your purchase"),
                "Должно отображаться сообщение об успешном оформлении заказа");
        }

        [TearDown]
        public void Teardown()
        {
            TeardownDriver();
        }
    }
}