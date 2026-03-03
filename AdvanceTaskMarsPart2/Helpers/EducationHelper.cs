
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;

namespace AdvanceTaskMarsPart2.Helpers
{
    public static class EducationHelper
    {
        public static void NavigateToEducationTab(IWebDriver driver)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var educationTab = wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//a[text()='Education']")));
            educationTab.Click();
        }

        public static void DeleteAllEducationRecords(IWebDriver driver)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            int maxRetries = 10;
            int retry = 0;

            while (retry < maxRetries)
            {
                var deleteButtons = driver.FindElements(By.XPath("//span[contains(@class,'button')]//i[contains(@class,'remove')]"));

                if (deleteButtons.Count == 0)
                {
                    Console.WriteLine("No existing education records to delete.");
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
                    catch (StaleElementReferenceException)
                    {
                        continue;
                    }
                    catch (WebDriverTimeoutException)
                    {
                        Console.WriteLine("Timeout while waiting for delete button to disappear.");
                    }
                }

                retry++;
            }

            if (retry >= maxRetries)
                Console.WriteLine("Max retries reached while deleting education records.");
        }

        public static void DeleteEducationRecordsByScenario(IWebDriver driver, List<string> addedEducations)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            foreach (var edu in addedEducations)
            {
                int maxRetries = 10;
                int retry = 0;

                while (retry < maxRetries)
                {
                    var recordButtons = driver.FindElements(By.XPath($"//td[text()='{edu}']/..//span[contains(@class,'button')]//i[contains(@class,'remove')]"));
                    if (recordButtons.Count == 0) break;

                    foreach (var btn in recordButtons)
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
                            Console.WriteLine($"Timeout while waiting for education record '{edu}' to be deleted.");
                        }
                    }

                    retry++;
                }

                if (retry >= maxRetries)
                    Console.WriteLine($"Max retries reached while deleting education record '{edu}'.");
            }
        }
    }
}
