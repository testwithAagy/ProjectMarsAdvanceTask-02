using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace AdvanceTaskMarsPart2.Pages.Components
{
    public class ChangePasswordComponent
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public ChangePasswordComponent(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        
        private By ProfileDropdown => By.XPath("//span[contains(@class,'item ui dropdown link')]"); 
        private By ChangePasswordOption => By.XPath("//a[text()='Change Password']"); 
                         
        private By CurrentPasswordInput => By.Name("oldPassword");
        private By NewPasswordInput => By.Name("newPassword"); // 
        private By ConfirmPasswordInput => By.Name("confirmPassword"); 
                                                                      
        private By SaveButton => By.XPath("//button[contains(text(),'Save')]");
        private By ToastMessage => By.XPath("//div[contains(@class,'ns-box-inner')]"); 

       
        public void OpenChangePasswordDom()
        {
           
            _wait.Until(ExpectedConditions.ElementToBeClickable(ProfileDropdown)).Click();

            
            _wait.Until(ExpectedConditions.ElementToBeClickable(ChangePasswordOption)).Click();

            _wait.Until(ExpectedConditions.ElementIsVisible(CurrentPasswordInput));
        }

       
        public void ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            var actions = new Actions(_driver);

            
            var current = _wait.Until(ExpectedConditions.ElementToBeClickable(CurrentPasswordInput));
            current.Clear();
            actions.MoveToElement(current).Click().SendKeys(currentPassword).Perform();

            
            var newPwd = _wait.Until(ExpectedConditions.ElementToBeClickable(NewPasswordInput));
            newPwd.Clear();
            actions.MoveToElement(newPwd).Click().SendKeys(newPassword).Perform();

            var confirmPwd = _wait.Until(ExpectedConditions.ElementToBeClickable(ConfirmPasswordInput));
            confirmPwd.Clear();
            actions.MoveToElement(confirmPwd).Click().SendKeys(confirmPassword).Perform();
          
            confirmPwd.SendKeys(Keys.Tab);

            
            System.Threading.Thread.Sleep(200);

           
            actions.SendKeys(Keys.Enter).Perform();

           
            _wait.Until(ExpectedConditions.ElementIsVisible(ToastMessage));
        }


        public void WaitForToastToDisappear(int timeoutSeconds = 5)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutSeconds));
                wait.Until(d =>
                {
                    var toasts = d.FindElements(By.XPath("//div[contains(@class,'ns-box-inner')]"));
                    return toasts.Count == 0 || !toasts[0].Displayed;
                });
            }
            catch (WebDriverTimeoutException)
            {
                
                Console.WriteLine("Toast did not disappear within timeout.");
            }
        }




       
        public string GetToastMessage(int timeoutSeconds = 10)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutSeconds));
                return wait.Until(d =>
                {
                    var toastElements = d.FindElements(ToastMessage);
                    foreach (var toast in toastElements)
                    {
                        if (!string.IsNullOrEmpty(toast.Text))
                            return toast.Text;
                    }
                    return null;
                });
            }
            catch (WebDriverTimeoutException)
            {
                return string.Empty;
            }
        }
    }
}