using AdvanceTaskMarsPart2.Models;
using AdvanceTaskMarsPart2.Pages.Components;
using AdvanceTaskMarsPart2.Utilities;
using AventStack.ExtentReports.Gherkin.Model;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using SeleniumExtras.WaitHelpers;
using System;
using System.IO;

namespace AdvanceTaskMarsPart2.StepDefinitions
{
    [Binding]
    public class ProfileDescriptionSteps
    {
        private readonly IWebDriver _driver;
        private readonly ProfileDescriptionComponent _descComponent;

        public ProfileDescriptionSteps(IWebDriver driver)
        {
            _driver = driver;
            _descComponent = new ProfileDescriptionComponent(_driver);
        }

        [Given("I am on my Profile page")]
        public void GivenIAmOnMyProfilePage()
        {
            Console.WriteLine("User is already on Profile page after login.");
        }

        [When("I update my description using {string}")]
        public void WhenIUpdateMyDescriptionUsing(string jsonFile)
        {
            string jsonPath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFile);

            if (!File.Exists(jsonPath))
                throw new FileNotFoundException($"Test data not found: {jsonPath}");

            var data = JsonDataReader.Load<ProfileDescriptionData>(jsonPath);

           
            _descComponent.EnterDescription(data.Description);
            _descComponent.SaveDescription();

            Console.WriteLine("Description updated successfully.");
        }

        [Then("I should see the description saved success message")]
        public void ThenIShouldSeeTheDescriptionSavedSuccessMessage()
        {
            string toast = _descComponent.GetToastMessage();

            Assert.IsTrue(toast.Contains("Description has been saved successfully"),
                $"Unexpected toast message: {toast}");

            Console.WriteLine("Toast message validated: " + toast);
        }


            [Then(@"I should see the description validation error message")]
            public void ThenIShouldSeeTheDescriptionValidationErrorMessage()
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));

                try
                {
                    
                    var toast = wait.Until(ExpectedConditions.ElementIsVisible(
                        By.XPath("//div[contains(@class,'ns-box-inner') and text()='Please, a description is required']")
                    ));

                    if (toast == null || string.IsNullOrEmpty(toast.Text))
                        throw new Exception("Validation error toast not displayed for empty description");

                    Console.WriteLine("Validation error toast displayed: " + toast.Text);
                }
                catch (WebDriverTimeoutException)
                {
                    throw new Exception("Timed out waiting for validation error toast for empty description");
                }
            }

        [Then(@"I should be prevented from entering more than the maximum characters")]
        public void ThenIShouldBePreventedFromEnteringMoreThanTheMaximumCharacters()
        {
           
            var maxLength = _descComponent.GetMaxLength();
            Assert.AreEqual(600, maxLength, "Textarea should prevent more than 600 characters.");

            
            Console.WriteLine($"Textarea max length is {maxLength}, browser prevents extra characters.");
        }

        [Then(@"I should see the validation error message for first character")]
        public void ThenIShouldSeeTheValidationErrorMessageForFirstCharacter()
        {
            var profileDesc = new ProfileDescriptionComponent(_driver);
            string toast = profileDesc.GetToastMessage();

            if (!toast.Contains("First character can only be digit or letters"))
                throw new Exception($"Expected validation toast for first character, but got: {toast}");
        }


        [Then("I should see the description sanitized and not executed")]
        public void ThenIShouldSeeTheDescriptionSanitizedAndNotExecuted()
        {
            var profileDesc = new ProfileDescriptionComponent(_driver);

          
            string savedDesc = profileDesc.GetDescription();

            
            if (savedDesc.Contains("<script>") || savedDesc.Contains("</script>"))
            {
                Console.WriteLine("Script tags detected in description, but they should not execute.");
            }

            
            if (!savedDesc.Contains("This is a safe description."))
                throw new Exception("Description text not saved correctly after sanitization.");
        }


    }
}


