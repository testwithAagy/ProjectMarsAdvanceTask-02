using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace AdvanceTaskMarsPart2.Pages.Components
{
    public class EducationComponent
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public EducationComponent(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        }


        public void AddEducation(string college, string country, string title, string degree, string graduationYear)
        {

            var addNewBtn = _wait.Until(ExpectedConditions.ElementToBeClickable(
            By.XPath("//div[@data-tab='third']//div[contains(@class,'ui teal button') and text()='Add New']")));
            addNewBtn.Click();



            _driver.FindElement(By.Name("instituteName")).SendKeys(college);



            var countryDropdown = new SelectElement(_driver.FindElement(By.Name("country")));
            countryDropdown.SelectByText(country);



            var titleDropdown = new SelectElement(_driver.FindElement(By.Name("title")));
            titleDropdown.SelectByText(title);


            _driver.FindElement(By.Name("degree")).SendKeys(degree);


            var yearDropdown = new SelectElement(_driver.FindElement(By.Name("yearOfGraduation")));
            yearDropdown.SelectByText(graduationYear);


            _driver.FindElement(By.XPath("//input[@type='button' and @value='Add']")).Click();

        }

        public void UpdateEducation(string oldCollegeName, string newCollegeName, string country, string title, string degree, string graduationYear)
        {
            try
            {

                var row = _driver.FindElement(By.XPath($"//td[text()='{oldCollegeName}']/.."));


                row.FindElement(By.XPath(".//i[contains(@class,'outline write icon')]")).Click();


                var collegeInput = _wait.Until(d => d.FindElement(By.Name("instituteName")));


                collegeInput.Clear();
                collegeInput.SendKeys(newCollegeName);


                var countryDropdown = new SelectElement(_driver.FindElement(By.Name("country")));
                countryDropdown.SelectByText(country);


                var titleDropdown = new SelectElement(_driver.FindElement(By.Name("title")));
                titleDropdown.SelectByText(title);


                var degreeInput = _driver.FindElement(By.Name("degree"));
                degreeInput.Clear();
                degreeInput.SendKeys(degree);


                var yearDropdown = new SelectElement(_driver.FindElement(By.Name("yearOfGraduation")));
                yearDropdown.SelectByText(graduationYear);


                _driver.FindElement(By.XPath("//input[@type='button' and @value='Update']")).Click();


                _wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//div[contains(@class,'ns-box-inner')]")));
            }
            catch (NoSuchElementException)
            {
                Console.WriteLine($"Education record '{oldCollegeName}' not found, so update was skipped.");
            }
        }

        public void DeleteEducation(string collegeName)
        {
            try
            {

                var recordRow = _driver.FindElements(By.XPath($"//td[contains(text(), '{collegeName}')]/parent::tr")).FirstOrDefault();

                if (recordRow == null)
                {
                    Console.WriteLine($"No education record found for '{collegeName}'. Deletion skipped.");
                    return;
                }


                var deleteButton = recordRow.FindElement(By.XPath(".//span[@class='button']/i[contains(@class, 'remove')]"));
                deleteButton.Click();


                var toast = _wait.Until(ExpectedConditions.ElementIsVisible(
                    By.CssSelector(".ns-box.ns-growl.ns-type-success .ns-box-inner")));

                Console.WriteLine($"Toast message displayed after deletion: {toast.Text.Trim()}");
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


        public bool IsEducationRecordPresent(string collegeName)
        {
            try
            {
                var record = _driver.FindElement(By.XPath($"//td[text()='{collegeName}']"));
                return record.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }


        public string GetSuccessMessage()
        {
            try
            {
                var successElement = _driver.FindElement(By.XPath("//div[contains(@class,'ns-box-inner')]"));
                return successElement.Text.Trim();
            }
            catch (NoSuchElementException)
            {
                return string.Empty;
            }
        }


        public string GetDuplicateErrorMessageFromAllMessages(int timeoutInSeconds = 5)
        {
            var endTime = DateTime.Now.AddSeconds(timeoutInSeconds);

            while (DateTime.Now < endTime)
            {
                try
                {

                    var messages = _driver.FindElements(By.CssSelector("div.ns-box.ns-show div.ns-box-inner"));

                    foreach (var msg in messages)
                    {
                        string text = msg.Text.Trim();
                        if (text.Contains("already exist"))
                        {
                            return text;
                        }
                    }
                }
                catch (StaleElementReferenceException)
                {

                }

                Thread.Sleep(200);
            }

            return string.Empty;
        }


        public string GetValidationMessage()
        {

            By flashMessageLocator = By.XPath("//div[contains(@class,'ns-box') and (contains(@class,'ns-type-error') or contains(@class,'ns-type-success'))]//div[@class='ns-box-inner']");


            for (int i = 0; i < 50; i++)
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


        private string lastToastText = "";

        public string GetLatestUpdateToastMessage()
        {
            string toastText = "";
            int retries = 0;

            while (retries < 10)
            {
                var toasts = _driver.FindElements(By.CssSelector(".ns-box.ns-growl .ns-box-inner"));
                foreach (var t in toasts.Reverse())
                {
                    var text = t.Text.Trim();
                    if (!string.IsNullOrEmpty(text) && text != lastToastText && text.Contains("updated"))
                    {
                        toastText = text;
                        lastToastText = text;
                        return toastText;
                    }
                }
                Thread.Sleep(500);
                retries++;
            }

            throw new Exception("Update success message did not appear.");
        }




    }
}