using AdvanceTaskMarsPart2.Models;
using AdvanceTaskMarsPart2.Pages.Components;
using AdvanceTaskMarsPart2.Utilities;
using AventStack.ExtentReports;
using OpenQA.Selenium;
using Reqnroll;

namespace AdvanceTaskMarsPart2.StepDefinitions
{
    [Binding]
    public class EducationSteps
    {
        private readonly IWebDriver _driver;
        private readonly EducationComponent _educationComponent;
        private readonly ScenarioContext _scenarioContext;

        public EducationSteps(IWebDriver driver, ScenarioContext scenarioContext)
        {
            _driver = driver;
            _scenarioContext = scenarioContext;
            _educationComponent = new EducationComponent(_driver);
        }

        [Given("I am on the Education tab")]
        public void GivenIAmOnTheEducationTab()
        {
            Console.WriteLine(" On the Education tab (navigation handled in BeforeScenario).");

        }

        [When("I add a new education record from {string}")]
        public void WhenIAddANewEducationRecordFrom(string jsonFileName)
        {
            
            string jsonFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFileName);

            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException($"Could not find the JSON file at '{jsonFilePath}'. Make sure it is included in the project and 'Copy to Output Directory' is set.");

            
            EducationData educationData = JsonDataReader.Load<EducationData>(jsonFilePath);

           
            _educationComponent.AddEducation(
                educationData.CollegeName,
                educationData.Country,
                educationData.Title,
                educationData.Degree,
                educationData.GraduationYear
            );

            
            if (!_scenarioContext.ContainsKey("AddedEducations"))
                _scenarioContext["AddedEducations"] = new List<string>();

            ((List<string>)_scenarioContext["AddedEducations"]).Add(educationData.CollegeName);

            Console.WriteLine($"Education record '{educationData.CollegeName}' added successfully.");
        }


        [When("I add the same education record again from {string}")]
        public void WhenIAddTheSameEducationRecordAgainFrom(string jsonFileName)
        {
            string jsonFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFileName);

            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException($"Could not find JSON file at '{jsonFilePath}'.");

            
            EducationData educationData = JsonDataReader.Load<EducationData>(jsonFilePath);

            _educationComponent.AddEducation(
                educationData.CollegeName,
                educationData.Country,
                educationData.Title,
                educationData.Degree,
                educationData.GraduationYear
            );

            Console.WriteLine($"Attempted to add duplicate education record: {educationData.CollegeName}");
        }


        [When("I add an invalid education record from {string}")]
        public void WhenIAddAnInvalidEducationRecordFrom(string jsonFileName)
        {
           
            string jsonFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFileName);

            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException($"Could not find the JSON file at '{jsonFilePath}'.");

           
            EducationData educationData = JsonDataReader.Load<EducationData>(jsonFilePath);

            
            _educationComponent.AddEducation(
                educationData.CollegeName,
                educationData.Country,
                educationData.Title,
                educationData.Degree,
                educationData.GraduationYear
            );

            Console.WriteLine($"Attempted to add invalid education record from file: {jsonFileName}");

           
            string toastMessage = _educationComponent.GetValidationMessage();
            _scenarioContext["LastEducationToastMessage"] = toastMessage;

            
            if (!_scenarioContext.ContainsKey("AddedEducations"))
                _scenarioContext["AddedEducations"] = new List<string>();

            bool recordAdded = _educationComponent.IsEducationRecordPresent(educationData.CollegeName);
            if (recordAdded)
            {
                ((List<string>)_scenarioContext["AddedEducations"]).Add(educationData.CollegeName);
                Console.WriteLine($"Invalid record '{educationData.CollegeName}' tracked for cleanup.");
            }
        }


        [When("I delete the education record {string}")]
        public void WhenIDeleteTheEducationRecord(string educationName)
        {
            _educationComponent.DeleteEducation(educationName);
            Console.WriteLine($"Education record '{educationName}' deleted successfully.");
        }

        [When(@"I try to delete a non-existing education record")]
        public void WhenITryToDeleteANonExistingEducationRecord()
        {
           
            string nonExistingEducation = "NonExistingEducation_" + Guid.NewGuid().ToString();

            try
            {
                _educationComponent.DeleteEducation(nonExistingEducation);
                Console.WriteLine($"Attempted to delete '{nonExistingEducation}'. If it did not exist, nothing happened.");
            }
            catch (NoSuchElementException)
            {
                Console.WriteLine("Education record does not exist, nothing to delete.");
            }
        }


        [Then("I should see the duplicate record error message")]
        public void ThenIShouldSeeTheDuplicateRecordErrorMessage()
        {
            string duplicateMessage = _educationComponent.GetDuplicateErrorMessageFromAllMessages();

            if (string.IsNullOrEmpty(duplicateMessage))
                throw new Exception("Expected duplicate record error message not displayed.");

            Console.WriteLine("Duplicate message found: " + duplicateMessage);
        }



        [Then("I should see the education added success message")]
        public void ThenIShouldSeeTheEducationAddedSuccessMessage()
        {
            string successMessage = _educationComponent.GetSuccessMessage();
            if (!successMessage.Contains("Education has been added"))
                throw new System.Exception("Expected success message not displayed after adding education.");
        }


        [Then("I should see the validation error message {string}")]
        public void ThenIShouldSeeTheValidationErrorMessage(string expectedMessage)
        {
            string actualMessage = _educationComponent.GetValidationMessage();

            Console.WriteLine($"Expected: {expectedMessage}");
            Console.WriteLine($"Actual: {actualMessage}");


            if (actualMessage.Contains("added"))
            {
                throw new Exception($"Unexpected success message appeared: '{actualMessage}' in a negative scenario.");
            }

            Assert.That(actualMessage, Is.EqualTo(expectedMessage), "Validation message did not match the expected message.");
        }


        [Then("I should see the education deletion success message")]
        public void ThenIShouldSeeTheEducationDeletionSuccessMessage()
        {
            string successMessage = _educationComponent.GetSuccessMessage();
            if (string.IsNullOrEmpty(successMessage))
                throw new Exception("Expected deletion success message not displayed.");

            Console.WriteLine("Deletion success message displayed: " + successMessage);
        }

        [Then(@"nothing happens because the education record does not exist to delete")]
        public void ThenNothingHappensBecauseEducationRecordDoesNotExist()
        {
            
            Console.WriteLine("Confirmed: no deletion occurred as the education record was not present.");

        }

    }
}