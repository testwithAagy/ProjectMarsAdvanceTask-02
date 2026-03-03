using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Linq;
using System.Threading;

namespace AdvanceTaskMarsPart2.Pages.Components
{
    public class CertificationComponent
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public CertificationComponent(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        }


        public void AddCertification(string certificateOrAward, string certifiedFrom, string year)
        {

            var addNewBtn = _wait.Until(ExpectedConditions.ElementToBeClickable(
            By.XPath("//div[@data-tab='fourth']//div[contains(@class,'ui teal button') and text()='Add New']")
            ));
            addNewBtn.Click();


            var certificateInput = _wait.Until(ExpectedConditions.ElementIsVisible(By.Name("certificationName")));
            certificateInput.Clear();
            certificateInput.SendKeys(certificateOrAward);


            var certifiedFromInput = _driver.FindElement(By.Name("certificationFrom"));
            certifiedFromInput.Clear();
            certifiedFromInput.SendKeys(certifiedFrom);


            var yearDropdown = new SelectElement(_driver.FindElement(By.Name("certificationYear")));
            yearDropdown.SelectByValue(year);


            var addButton = _driver.FindElement(By.XPath("//input[@value='Add' and contains(@class,'ui teal button')]"));
            addButton.Click();


        }


        public void UpdateCertification(string oldCertificateName, string newCertificateName, string certifiedFrom, string year)
        {

            var recordRow = _driver.FindElements(By.XPath("//table//tr"))
                                   .FirstOrDefault(r => r.Text.Contains(oldCertificateName));

            if (recordRow == null)
            {
                Console.WriteLine($"Certification '{oldCertificateName}' not found. Cannot update.");
                return;
            }


            var editButton = recordRow.FindElement(By.XPath(".//i[contains(@class,'outline write icon')]"));
            editButton.Click();


            var certificateInput = _wait.Until(ExpectedConditions.ElementIsVisible(By.Name("certificationName")));
            certificateInput.Clear();
            certificateInput.SendKeys(newCertificateName);


            var certifiedFromInput = _driver.FindElement(By.Name("certificationFrom"));
            certifiedFromInput.Clear();
            certifiedFromInput.SendKeys(certifiedFrom);


            var yearDropdown = new SelectElement(_driver.FindElement(By.Name("certificationYear")));
            yearDropdown.SelectByValue(year);


            var updateButton = _driver.FindElement(By.XPath("//input[@value='Update' and contains(@class,'ui teal button')]"));
            updateButton.Click();

            Console.WriteLine($"Certification '{oldCertificateName}' updated to '{newCertificateName}'.");
        }


        public void DeleteCertification(string certificateOrAward)
        {
            try
            {

                var recordRow = _driver
                    .FindElements(By.XPath($"//td[contains(text(), '{certificateOrAward}')]/parent::tr"))
                    .FirstOrDefault();

                if (recordRow == null)
                {
                    Console.WriteLine($"No certification record found for '{certificateOrAward}'. Deletion skipped.");
                    return;
                }


                var deleteButton = recordRow.FindElement(By.XPath(".//span[@class='button']/i[contains(@class, 'remove')]"));
                deleteButton.Click();


                var toast = _wait.Until(driver =>
                {
                    var toasts = driver.FindElements(By.CssSelector(".ns-box.ns-growl.ns-type-success .ns-box-inner")).Reverse();
                    foreach (var t in toasts)
                    {
                        var text = t.Text.Trim();
                        if (!string.IsNullOrEmpty(text) && text.Contains("deleted", StringComparison.OrdinalIgnoreCase))
                            return t;
                    }
                    return null;
                });

                if (toast == null)
                    throw new Exception("Deletion success message did not appear.");

                Console.WriteLine($"Certification '{certificateOrAward}' deleted successfully. Toast: {toast.Text.Trim()}");
            }
            catch (WebDriverTimeoutException)
            {
                throw new Exception("Toast message did not appear after deletion.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error during deletion: {ex.Message}");
            }
        }


        public bool IsCertificationRecordPresent(string certificateOrAward)
        {
            var tds = _driver.FindElements(By.TagName("td"));
            foreach (var td in tds)
            {
                if (td.Text.Trim() == certificateOrAward)
                    return true;
            }
            return false;
        }




        public string GetSuccessMessage(string expectedCertification = null, int timeoutInSeconds = 10)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutInSeconds));
                var toastInner = wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(By.CssSelector("div.ns-box-inner"));
                        if (element.Displayed && !string.IsNullOrWhiteSpace(element.Text))
                        {
                            if (expectedCertification == null || element.Text.Contains(expectedCertification, StringComparison.OrdinalIgnoreCase))
                                return element;
                        }
                        return null;
                    }
                    catch (NoSuchElementException)
                    {
                        return null;
                    }
                });

                return toastInner?.Text.Trim() ?? string.Empty;
            }
            catch (WebDriverTimeoutException)
            {
                return string.Empty;
            }
        }


        public string GetErrorMessage()
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
                var toastElement = wait.Until(driver =>
                {
                    var element = driver.FindElement(By.CssSelector("div.ns-box-inner"));
                    return element.Displayed ? element : null;
                });

                return toastElement.Text.Trim();
            }
            catch (WebDriverTimeoutException)
            {
                return string.Empty;
            }
            catch (NoSuchElementException)
            {
                return string.Empty;
            }
        }




        private string lastToastText = "";

        public string GetLatestUpdateToastMessage(int timeoutInSeconds = 5)
        {
            string toastText = "";
            int elapsed = 0;
            int interval = 200;
            int maxElapsed = timeoutInSeconds * 1000;

            while (elapsed < maxElapsed)
            {

                var toasts = _driver.FindElements(By.CssSelector("div.ns-box-inner"))
                                    .Where(t => t.Displayed)
                                    .ToList();


                foreach (var t in toasts.Reverse<IWebElement>())
                {
                    var text = t.Text.Trim();

                    if (!string.IsNullOrEmpty(text) && text != lastToastText && text.Contains("updated", StringComparison.OrdinalIgnoreCase))
                    {
                        toastText = text;
                        lastToastText = text;
                        return toastText;
                    }
                }

                Thread.Sleep(interval);
                elapsed += interval;
            }

            throw new Exception("Update success message did not appear.");
        }


        public string GetLatestDeletionToastMessage()
        {
            int retries = 0;

            while (retries < 10)
            {
                var toasts = _driver.FindElements(By.CssSelector(".ns-box.ns-growl .ns-box-inner"));

                foreach (var t in toasts.Reverse())
                {
                    var text = t.Text.Trim();
                    if (!string.IsNullOrEmpty(text) && text != lastToastText && text.Contains("deleted"))
                    {
                        lastToastText = text;
                        return text;
                    }
                }

                Thread.Sleep(500);
                retries++;
            }

            throw new Exception("Deletion success message did not appear.");
        }


        public string GetValidationMessage()
        {

            By flashMessageLocator = By.XPath("//div[contains(@class,'ns-box') and (contains(@class,'ns-type-error') or contains(@class,'ns-type-success'))]//div[@class='ns-box-inner']");


            for (int i = 0; i < 20; i++)
            {
                var messages = _driver.FindElements(flashMessageLocator)
                                      .Where(e => e.Displayed)
                                      .ToList();

                if (messages.Any())
                {
                    return messages.First().Text.Trim();
                }

                Thread.Sleep(100);
            }

            return string.Empty;
        }


    }
}