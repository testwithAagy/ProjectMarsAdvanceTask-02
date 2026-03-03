using AdvanceTaskMarsPart2.Pages.Components;
using Newtonsoft.Json.Linq;
using OpenQA.Selenium;
using Reqnroll;
using System.IO;

namespace AdvanceTaskMarsPart2.StepDefinitions
{
    [Binding]
    public class ChangePasswordSteps
    {
        private readonly IWebDriver _driver;
        private readonly ScenarioContext _scenarioContext;
        private readonly ChangePasswordComponent _changePassword;

        public ChangePasswordSteps(IWebDriver driver, ScenarioContext scenarioContext)
        {
            _driver = driver;
            _scenarioContext = scenarioContext;
            _changePassword = new ChangePasswordComponent(_driver);
        }

        [Given(@"I am logged in")]
        public void GivenIAmLoggedIn()
        {
            
            Console.WriteLine("User is logged in.");
        }

        [When(@"I change my password using ""(.*)""")]
        public void WhenIChangeMyPasswordUsing(string jsonFileName)
        {
           
            var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFileName);
            var jsonData = JObject.Parse(File.ReadAllText(jsonPath));

            string currentPassword = jsonData["CurrentPassword"]?.ToString() ?? "";
            string newPassword = jsonData["NewPassword"]?.ToString() ?? "";
            string confirmPassword = jsonData["ConfirmPassword"]?.ToString() ?? "";

            
            _scenarioContext["NewPassword"] = newPassword;

           
            _changePassword.OpenChangePasswordDom();

          
            _changePassword.ChangePassword(currentPassword, newPassword, confirmPassword);

            Console.WriteLine("Password changed successfully in the scenario.");
        }

        [Then(@"I should see a password change success message")]
        public void ThenIShouldSeeAPasswordChangeSuccessMessage()
        {
            string toastMessage = _changePassword.GetToastMessage();
            
            if (!toastMessage.Contains("Password Changed Successfully"))
            {
                throw new Exception($"Unexpected toast message: {toastMessage}");
            }

            Console.WriteLine("Password change success message verified.");
        }


        [Then(@"I should see an error toast message ""(.*)""")]
        public void ThenIShouldSeeAnErrorToastMessage(string expectedMessage)
        {
            
            string toastMessage = _changePassword.GetToastMessage();

          
            Assert.AreEqual(expectedMessage, toastMessage,
                $"Unexpected toast message: {toastMessage}");

            
            _changePassword.WaitForToastToDisappear();
        }


    }
}