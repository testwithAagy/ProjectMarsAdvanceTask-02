using AdvanceTaskMarsPart2.Models;
using AngleSharp.Html;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AdvanceTaskMarsPart2.Pages.Components
{
    public class ManageListingPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public ManageListingPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        
        private By ManageListingsTab => By.XPath("//a[@href='/Home/ListingManagement']");
        private By ListingRows => By.XPath("//table/tbody/tr");
        private By TitleValue => By.XPath("//span[@class='skill-title']");
        private By DescriptionValue => By.XPath("//div[.='Description']/following-sibling::div[@class='description']");
        private By CategoryValue => By.XPath("//div[.='Category']/following-sibling::div[@class='description']");

       

        public void GoToManageListingPage()
        {
            _wait.Until(ExpectedConditions.ElementToBeClickable(ManageListingsTab)).Click();
        }

        public void ViewListing(ManageListingData data)
        {
            var rows = _wait.Until(ExpectedConditions.VisibilityOfAllElementsLocatedBy(ListingRows));
            bool found = false;

            foreach (var row in rows)
            {
                string tableCategory = row.FindElement(By.XPath("./td[2]")).Text.Trim();
                string tableTitle = row.FindElement(By.XPath("./td[3]")).Text.Trim();
                string tableDescription = row.FindElement(By.XPath("./td[4]")).Text.Trim();

                Console.WriteLine($"Checking row: {tableTitle} | {tableDescription} | {tableCategory}");

                if (tableTitle.Equals(data.Title, StringComparison.OrdinalIgnoreCase)
                    && tableDescription.Equals(data.Description, StringComparison.OrdinalIgnoreCase)
                    && tableCategory.Equals(data.Category, StringComparison.OrdinalIgnoreCase))
                {
                    row.FindElement(By.XPath(".//i[contains(@class,'eye')]")).Click();
                    found = true;
                    break;
                }
            }

            if (!found)
                throw new Exception($"Listing not found: {data.Title} | {data.Description} | {data.Category}");
        }

        public ManageListingData GetListingDetails()
        {
            return new ManageListingData
            {
                Title = _wait.Until(ExpectedConditions.ElementIsVisible(TitleValue)).Text.Trim(),
                Description = _wait.Until(ExpectedConditions.ElementIsVisible(DescriptionValue)).Text.Trim(),
                Category = _wait.Until(ExpectedConditions.ElementIsVisible(CategoryValue)).Text.Trim()
            };
        }


        private By EditButtonInRow(IWebElement row) => By.XPath(".//i[contains(@class,'write')]");

        private By SaveButton => By.XPath("//button[text()='Save']");

        
        private By TitleInput => By.XPath("//input[@name='title']");
        private By DescriptionInput => By.XPath("//textarea[@name='description']");
        private By CategoryInput => By.XPath("//input[@name='category']");

        public void EditListing(ManageListingData originalData, ManageListingData updatedData)
        {
            bool found = false;

            
            var rows = _driver.FindElements(By.XPath("//table/tbody/tr"));
            foreach (var row in rows)
            {
                string tableCategory = row.FindElement(By.XPath("./td[2]")).Text.Trim();
                string tableTitle = row.FindElement(By.XPath("./td[3]")).Text.Trim();
                string tableDescription = row.FindElement(By.XPath("./td[4]")).Text.Trim();

                if (tableTitle.Equals(originalData.Title, StringComparison.OrdinalIgnoreCase)
                    && tableDescription.Equals(originalData.Description, StringComparison.OrdinalIgnoreCase)
                    && tableCategory.Equals(originalData.Category, StringComparison.OrdinalIgnoreCase))
                {
                    var editBtn = row.FindElement(By.XPath(".//i[contains(@class,'write')]"));
                    ScrollIntoView(editBtn);
                    editBtn.Click();
                    found = true;
                    break;
                }
            }

            if (!found)
                throw new Exception($"Listing not found: {originalData.Category} | {originalData.Description} | {originalData.Title}");

            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

            
            if (!string.IsNullOrEmpty(updatedData.Title))
            {
                var titleInput = wait.Until(ExpectedConditions.ElementIsVisible(By.Name("title")));
                ScrollIntoView(titleInput);
                titleInput.Clear();
                titleInput.SendKeys(updatedData.Title);
            }

            
            if (!string.IsNullOrEmpty(updatedData.Description))
            {
                var descInput = wait.Until(ExpectedConditions.ElementIsVisible(By.Name("description")));
                ScrollIntoView(descInput);
                descInput.Clear();
                descInput.SendKeys(updatedData.Description);

                
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].blur();", descInput);
            }


           ((IJavaScriptExecutor)_driver).ExecuteScript("window.scrollTo(0, document.body.scrollHeight);");
            System.Threading.Thread.Sleep(500); 

           
            var saveBtn = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@type='button' and @value='Save']")));

            
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", saveBtn);

            
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", saveBtn);

            Console.WriteLine($"Listing updated successfully: {updatedData.Title} | {updatedData.Description}");
        }


        
        private void ScrollIntoView(IWebElement element)
        {
            ((IJavaScriptExecutor)_driver).ExecuteScript(
                "arguments[0].scrollIntoView({block:'center', inline:'nearest'});", element);
        }

        private By ToastMessage => By.CssSelector(".toast-message"); 

        public void DeleteListing(ManageListingData data)
        {
            bool found = false;

          
            var rows = _driver.FindElements(By.XPath("//table/tbody/tr"));
            foreach (var row in rows)
            {
                string tableCategory = row.FindElement(By.XPath("./td[2]")).Text.Trim();
                string tableTitle = row.FindElement(By.XPath("./td[3]")).Text.Trim();
                string tableDescription = row.FindElement(By.XPath("./td[4]")).Text.Trim();

                if (tableTitle.Equals(data.Title, StringComparison.OrdinalIgnoreCase)
                    && tableDescription.Equals(data.Description, StringComparison.OrdinalIgnoreCase)
                    && tableCategory.Equals(data.Category, StringComparison.OrdinalIgnoreCase))
                {
                    
                    var deleteButton = row.FindElement(By.XPath(".//i[contains(@class,'remove')]/parent::button"));
                    ScrollIntoView(deleteButton);
                    ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", deleteButton);
                    found = true;
                    break;
                }
            }

            if (!found)
                throw new Exception($"Listing to delete not found: {data.Title} | {data.Description} | {data.Category}");

            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

            
            var yesButton = wait.Until(ExpectedConditions.ElementIsVisible(
                By.XPath("//div[contains(@class,'ui tiny modal') and contains(@class,'visible')]//button[contains(@class,'positive')]")
            ));
            ScrollIntoView(yesButton);
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", yesButton);

           
            var toast = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".ns-box-inner")));
            if (!toast.Displayed)
                throw new Exception("Toast message did not appear after delete.");

            Console.WriteLine($"Delete confirmed via toast: {toast.Text}");
        }




        public bool AttemptDeleteNonExistingListing(ManageListingData data)
        {
            bool found = false;

            
            var rows = _driver.FindElements(By.XPath("//table/tbody/tr"));
            foreach (var row in rows)
            {
                string tableCategory = row.FindElement(By.XPath("./td[2]")).Text.Trim();
                string tableTitle = row.FindElement(By.XPath("./td[3]")).Text.Trim();
                string tableDescription = row.FindElement(By.XPath("./td[4]")).Text.Trim();

                if (tableTitle.Equals(data.Title, StringComparison.OrdinalIgnoreCase)
                    && tableDescription.Equals(data.Description, StringComparison.OrdinalIgnoreCase)
                    && tableCategory.Equals(data.Category, StringComparison.OrdinalIgnoreCase))
                {
                    
                    var deleteButton = row.FindElement(By.XPath(".//i[contains(@class,'remove')]/parent::button"));
                    ScrollIntoView(deleteButton);
                    ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", deleteButton);

                    WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
                    var yesButton = wait.Until(ExpectedConditions.ElementIsVisible(
                        By.XPath("//div[contains(@class,'ui tiny modal') and contains(@class,'visible')]//button[contains(@class,'positive')]")
                    ));
                    ScrollIntoView(yesButton);
                    ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", yesButton);

                    
                    wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".ns-box-inner")));
                    return true; 
                }
            }

            
            Console.WriteLine($"Listing not found to delete: {data.Title} | {data.Description} | {data.Category}");
            return false;
        }



        public string ToggleListingStatus(ManageListingData data)
        {
            var rows = _driver.FindElements(By.XPath("//table/tbody/tr"));

            foreach (var row in rows)
            {
                string tableTitle = row.FindElement(By.XPath("./td[3]")).Text.Trim();
                string tableDescription = row.FindElement(By.XPath("./td[4]")).Text.Trim();

                if (tableTitle.Equals(data.Title, StringComparison.OrdinalIgnoreCase)
                    && tableDescription.Equals(data.Description, StringComparison.OrdinalIgnoreCase))
                {
                    var toggleCheckbox = row.FindElement(By.XPath(".//input[@name='isActive']"));
                    ScrollIntoView(toggleCheckbox);

                    
                    ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", toggleCheckbox);

                    
                    WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
                    var toast = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".ns-box-inner")));

                    Console.WriteLine("Toast Message: " + toast.Text);
                    return toast.Text.Trim();
                }
            }

            Console.WriteLine($"Listing not found to toggle: {data.Title}");
            return null; 
        }

        public IEnumerable<IWebElement> GetAllListingRows()
        {
            return _driver.FindElements(By.XPath("//table/tbody/tr"));
        }

        private By ValidationErrorMsg => By.CssSelector(".ui.red.message");


        public bool IsValidationErrorDisplayed()
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
                var error = wait.Until(ExpectedConditions.ElementIsVisible(ValidationErrorMsg));
                return error.Displayed;
            }
            catch
            {
                return false;
            }
        }

    }
}
