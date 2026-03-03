using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace AdvanceTaskMarsPart2.Helpers
{
    public static class ProfileDescHelper
    {
        private static WebDriverWait GetWait(IWebDriver driver, int seconds = 10)
        {
            return new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
        }

        
        public static void ClickEditDescription(IWebDriver driver)
        {
            var wait = GetWait(driver);
            var editIcon = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath("//h3[contains(@class,'ui dividing header') and contains(text(),'Description')]/span/i[contains(@class,'write icon')]")
            ));
            editIcon.Click();
        }

       
        public static void ClearDescription(IWebDriver driver)
        {
            var wait = GetWait(driver);
            var textarea = wait.Until(ExpectedConditions.ElementIsVisible(
                By.XPath("//textarea[@name='value' and @maxlength='600']")
            ));

            
            textarea.Click();
            textarea.SendKeys(Keys.Control + "a");
            textarea.SendKeys(Keys.Delete);
        }
    }
}