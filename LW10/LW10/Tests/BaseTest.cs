using OpenQA.Selenium;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using System;
using DemoblazeUITests.Config;

namespace DemoblazeUITests.Tests
{
    public class BaseTest
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;
        protected string browserName;

        protected void SetupRemoteDriver(string browser)
        {
            browserName = browser;
            
            DriverOptions options;
            
            switch (browser.ToLower())
            {
                case "firefox":
                    var firefoxOptions = new FirefoxOptions();
                    firefoxOptions.AddArgument("--start-maximized");
                    firefoxOptions.AddArgument("--disable-extensions");
                    firefoxOptions.AddArgument("--disable-notifications");
                    firefoxOptions.AddArgument("--disable-popup-blocking");
                    firefoxOptions.AddArgument("--no-sandbox");
                    options = firefoxOptions;
                    break;
                    
                case "chrome":
                default:
                    var chromeOptions = new ChromeOptions();
                    chromeOptions.AddArgument("--start-maximized");
                    chromeOptions.AddArgument("--disable-extensions");
                    chromeOptions.AddArgument("--disable-notifications");
                    chromeOptions.AddArgument("--disable-popup-blocking");
                    chromeOptions.AddArgument("--no-sandbox");
                    chromeOptions.AddArgument("--disable-dev-shm-usage");
                    chromeOptions.AddExcludedArgument("enable-automation");
                    chromeOptions.AddAdditionalOption("useAutomationExtension", false);
                    options = chromeOptions;
                    break;
            }

            try
            {
                driver = new RemoteWebDriver(new Uri(TestConfig.GridUrl), options);
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
                wait = new WebDriverWait(driver, TimeSpan.FromSeconds(TestConfig.WaitTimeout));
                
                Console.WriteLine($"✅ Браузер {browser} успешно запущен через Selenium Grid");
            }
            catch (Exception ex)
            {
                throw new Exception($"❌ Не удалось запустить браузер {browser} через Selenium Grid: {ex.Message}");
            }
        }

        protected void TeardownDriver()
        {
            try
            {
                if (driver != null)
                {
                    Console.WriteLine($"🔚 Завершение работы браузера {browserName}");
                    driver.Quit();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Ошибка при закрытии браузера: {ex.Message}");
            }
            finally
            {
                driver?.Dispose();
            }
        }
        
        protected string GetBrowserInfo()
        {
            return $"{browserName} (RemoteWebDriver)";
        }
    }
}