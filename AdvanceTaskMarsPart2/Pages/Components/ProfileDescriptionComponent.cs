using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;


namespace AdvanceTaskMarsPart2.Pages.Components
{
    public class ProfileDescriptionComponent
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public ProfileDescriptionComponent(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

       
        private By EditIcon => By.XPath("//h3[contains(@class,'ui dividing header')]/span/i[contains(@class,'write icon')]");
        private By DescriptionTextArea => By.Name("value");

        private By SaveButton => By.XPath("//button[@type='button' and normalize-space()='Save']");


        private By ToastMessage => By.XPath("//div[contains(@class,'ns-box-inner')]");

       
        public void OpenDescriptionEditor()
        {
            var editBtn = _wait.Until(ExpectedConditions.ElementToBeClickable(EditIcon));
            editBtn.Click();
            _wait.Until(ExpectedConditions.ElementIsVisible(DescriptionTextArea));
        }

        
        public string GetDescription()
        {
            var textarea = _wait.Until(ExpectedConditions.ElementIsVisible(DescriptionTextArea));
            return textarea.Text;
        }

       
        public void EnterDescription(string text)
        {
            var textarea = _wait.Until(ExpectedConditions.ElementIsVisible(DescriptionTextArea));
            textarea.Clear();
            textarea.SendKeys(text);


 
        }

       
        public void SaveDescription()
        {
            var saveBtn = _wait.Until(ExpectedConditions.ElementToBeClickable(SaveButton));

            try
            {
                saveBtn.Click();
            }
            catch (Exception)
            {
               
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", saveBtn);
            }
        }

      
        public string GetToastMessage()
        {
            try
            {
                var toast = _wait.Until(ExpectedConditions.ElementIsVisible(ToastMessage));
                return toast.Text;
            }
            catch (WebDriverTimeoutException)
            {
                return string.Empty;
            }
        }

             
        public int GetMaxLength()
        {
            
            var textarea = _driver.FindElement(DescriptionTextArea);
            var maxAttr = textarea.GetAttribute("maxlength");
            return int.TryParse(maxAttr, out int max) ? max : 0;
        }

    }
}
