using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;

namespace AdvanceTaskMarsPart2.Helpers
{
    public static class CertificationHelper
    {

        

        public static void NavigateToCertificationTab(IWebDriver driver)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var certTab = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//a[@data-tab='fourth' and text()='Certifications']")));
            certTab.Click();
        }


       

        public static void DeleteAllCertificationRecords(IWebDriver driver)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            int maxRetries = 10;
            int retry = 0;

            while (retry < maxRetries)
            {
                var deleteButtons = driver.FindElements(By.XPath("//i[contains(@class,'remove icon')]"));

                if (deleteButtons.Count == 0)
                {
                    Console.WriteLine("No existing certification records to delete.");
                    break;
                }

                foreach (var btn in deleteButtons)
                {
                    try
                    {
                        if (btn.Displayed && btn.Enabled)
                        {
                            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", btn);
                            wait.Until(ExpectedConditions.ElementToBeClickable(btn));
                            btn.Click();

                            wait.Until(d =>
                            {
                                try { return !btn.Displayed; }
                                catch (StaleElementReferenceException) { return true; }
                            });
                        }
                    }
                    catch (StaleElementReferenceException) { continue; }
                    catch (WebDriverTimeoutException)
                    {
                        Console.WriteLine("Timeout while waiting for delete button to disappear.");
                    }
                }

                retry++;
            }

            if (retry >= maxRetries)
                Console.WriteLine("Max retries reached while deleting certification records.");
        }


   
        public static void DeleteCertificationRecordsByScenario(IWebDriver driver, List<string> addedCertifications)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            foreach (var cert in addedCertifications)
            {
                int maxRetries = 10;
                int retry = 0;

                while (retry < maxRetries)
                {
                    try
                    {
                        
                        var certRows = driver.FindElements(By.XPath($"//td[text()='{cert}']/parent::tr"));
                        if (certRows.Count == 0) break; 

                        foreach (var row in certRows)
                        {
                            try
                            {
                               
                                var deleteBtn = row.FindElement(By.XPath(".//i[contains(@class,'remove icon')]"));
                                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", deleteBtn);
                                wait.Until(ExpectedConditions.ElementToBeClickable(deleteBtn));
                                deleteBtn.Click();

                                
                                wait.Until(d =>
                                {
                                    var rows = d.FindElements(By.XPath($"//td[text()='{cert}']/parent::tr"));
                                    return rows.Count == 0;
                                });

                                Console.WriteLine($"Certification '{cert}' deleted successfully.");
                            }
                            catch (StaleElementReferenceException)
                            {
                               
                                continue;
                            }
                        }
                    }
                    catch (WebDriverTimeoutException)
                    {
                        Console.WriteLine($"Timeout while deleting certification '{cert}', retrying...");
                    }

                    retry++;
                }

                if (retry >= maxRetries)
                    Console.WriteLine($"Max retries reached while deleting certification '{cert}'.");
            }
        }

    }
}