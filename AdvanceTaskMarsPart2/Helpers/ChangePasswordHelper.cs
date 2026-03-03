using AdvanceTaskMarsPart2.Pages.Components;
using OpenQA.Selenium;

namespace AdvanceTaskMarsPart2.Helpers
{
    public static class ChangePasswordHelper
    {
        
        public static void ResetPasswordToBaseline(IWebDriver driver, string currentPassword, string baselinePassword)
        {
            var changePassword = new ChangePasswordComponent(driver);

            
            changePassword.OpenChangePasswordDom();
            changePassword.ChangePassword(currentPassword, baselinePassword , baselinePassword);

            string toast = changePassword.GetToastMessage();
            if (!toast.Contains("successfully"))
            {
                throw new Exception($"Password reset failed. Toast message: {toast}");
            }
        }
    }
}