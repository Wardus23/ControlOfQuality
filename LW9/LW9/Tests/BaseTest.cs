using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using System;

namespace DemoblazeUITests.Tests
{
    public class BaseTest
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;

        protected void SetupDriver()
        {
            new DriverManager().SetUpDriver(new ChromeConfig());
            
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-extensions");
            options.AddArgument("--disable-notifications");
            options.AddArgument("--disable-popup-blocking");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            
            // Дополнительные опции для стабильности
            options.AddExcludedArgument("enable-automation");
            options.AddAdditionalOption("useAutomationExtension", false);
            
            try
            {
                driver = new ChromeDriver(options);
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
                wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            }
            catch (Exception ex)
            {
                throw new Exception($"Не удалось запустить ChromeDriver: {ex.Message}");
            }
        }

        protected void TeardownDriver()
        {
            try
            {
                driver?.Quit();
            }
            catch
            {
            }
            finally
            {
                driver?.Dispose();
            }
        }
    }
}