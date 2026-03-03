using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using WebDriverManager.Helpers;

namespace AdvanceTaskMarsPart2.Utilities
{
    public static class BrowserManager
    {
        private static IWebDriver _driver;

        public static IWebDriver InitializeDriver(bool headless = false)
        {
            if (_driver != null)
                return _driver;

           
            new DriverManager().SetUpDriver(new ChromeConfig(), VersionResolveStrategy.MatchingBrowser);

            var options = new ChromeOptions();

            if (headless)
            {
                
                options.AddArgument("--headless=new");
            }

           
            options.AddArgument("--disable-gpu");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-extensions");

            _driver = new ChromeDriver(options);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            _driver.Manage().Window.Maximize();

            return _driver;
        }

        public static IWebDriver GetDriver()
        {
            return _driver;
        }

        public static void QuitDriver()
        {
            _driver?.Quit();
            _driver = null;
        }
    }
}
