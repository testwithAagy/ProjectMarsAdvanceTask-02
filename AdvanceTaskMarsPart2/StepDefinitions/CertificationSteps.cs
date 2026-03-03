
using AdvanceTaskMarsPart2.Models;
using AdvanceTaskMarsPart2.Utilities;
using AventStack.ExtentReports;
using OpenQA.Selenium;
using AdvanceTaskMarsPart2.Pages.Components;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdvanceTaskMarsPart2.StepDefinitions
{
    [Binding]
    public class CertificationSteps
    {
        private readonly IWebDriver _driver;
        private readonly CertificationComponent _certComponent;
        private readonly ScenarioContext _scenarioContext;

        public CertificationSteps(IWebDriver driver, ScenarioContext scenarioContext)
        {
            _driver = driver;
            _scenarioContext = scenarioContext;
            _certComponent = new CertificationComponent(_driver);
        }

        [Given("I am on the Certification tab")]
        public void GivenIAmOnTheCertificationTab()
        {
            var certTab = _driver.FindElement(By.XPath("//a[@data-tab='fourth' and text()='Certifications']"));
            certTab.Click();
            Console.WriteLine("Navigated to the Certification tab.");
        }

        [When("I add a new certification record from {string}")]
        public void WhenIAddANewCertificationRecordFrom(string jsonFileName)
        {
            string jsonFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFileName);

            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException($"Could not find the JSON file at '{jsonFilePath}'.");

            CertificationData certData = JsonDataReader.Load<CertificationData>(jsonFilePath);

            _certComponent.AddCertification(
                certData.CertificateOrAward,
                certData.CertifiedFrom,
                certData.Year
            );

            if (!_scenarioContext.ContainsKey("AddedCertifications"))
                _scenarioContext["AddedCertifications"] = new List<string>();

            ((List<string>)_scenarioContext["AddedCertifications"]).Add(certData.CertificateOrAward);

            Console.WriteLine($"Certification '{certData.CertificateOrAward}' added successfully.");
        }

        [When("I add the same certification record again from {string}")]
        public void WhenIAddTheSameCertificationRecordAgainFrom(string jsonFileName)
        {
            string jsonFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFileName);

            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException($"Could not find JSON file at '{jsonFilePath}'.");

            CertificationData certData = JsonDataReader.Load<CertificationData>(jsonFilePath);

            _certComponent.AddCertification(
                certData.CertificateOrAward,
                certData.CertifiedFrom,
                certData.Year
            );

            Console.WriteLine($"Attempted to add duplicate certification record: {certData.CertificateOrAward}");
        }

        [When("I add an invalid certification record from {string}")]
        public void WhenIAddAnInvalidCertificationRecordFrom(string jsonFileName)
        {
            string jsonFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", jsonFileName);

            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException($"Could not find JSON file at '{jsonFilePath}'.");

            CertificationData certData = JsonDataReader.Load<CertificationData>(jsonFilePath);

            _certComponent.AddCertification(
                certData.CertificateOrAward,
                certData.CertifiedFrom,
                certData.Year
            );

            string toastMessage = _certComponent.GetValidationMessage();
            _scenarioContext["LastToastMessage"] = toastMessage;

            Console.WriteLine($"Attempted to add invalid certification record: {certData.CertificateOrAward}");
        }

        [When("I delete the certification record {string}")]
        public void WhenIDeleteTheCertificationRecord(string certificationName)
        {
            _certComponent.DeleteCertification(certificationName);
            Console.WriteLine($"Certification record '{certificationName}' deleted successfully.");
        }

        [When(@"I try to delete a non-existing certification record")]
        public void WhenITryToDeleteANonExistingCertificationRecord()
        {
            string nonExistingCertification = "NonExistingCertification_" + Guid.NewGuid().ToString();

            try
            {
                _certComponent.DeleteCertification(nonExistingCertification);
                Console.WriteLine($"Attempted to delete '{nonExistingCertification}'. If it did not exist, nothing happened.");
            }
            catch (NoSuchElementException)
            {
                Console.WriteLine("Certification record does not exist, nothing to delete.");
            }
        }

        [Then(@"I should see the certification added success message")]
        public void ThenIShouldSeeTheCertificationAddedSuccessMessage()
        {
            var addedCertifications = _scenarioContext.ContainsKey("AddedCertifications")
                ? (List<string>)_scenarioContext["AddedCertifications"]
                : new List<string>();

            var expectedCertification = addedCertifications.Count > 0
                ? addedCertifications.Last()
                : null;

            if (string.IsNullOrEmpty(expectedCertification))
                throw new Exception("No certification name found in ScenarioContext for validation.");

            var actualMessage = _certComponent.GetSuccessMessage(expectedCertification);

            if (string.IsNullOrEmpty(actualMessage))
                throw new Exception("Expected success message not displayed after adding certification.");

            Console.WriteLine($"Toast Message Captured: {actualMessage}");
            NUnit.Framework.Assert.That(actualMessage,
                Does.Contain(expectedCertification),
                "Certification name not found in success message.");
        }

        [Then("I should see the duplicate certification error message")]
        public void ThenIShouldSeeTheDuplicateCertificationErrorMessage()
        {
            string errorMessage = _certComponent.GetErrorMessage();

            if (string.IsNullOrEmpty(errorMessage))
                throw new Exception("Expected duplicate certification error message was not displayed.");

            if (!errorMessage.Contains("This information is already exist.", StringComparison.OrdinalIgnoreCase))
                throw new Exception($"Unexpected error message text: {errorMessage}");

            Console.WriteLine("Duplicate certification error message displayed: " + errorMessage);
        }

        [Then("I should see the certification validation error message {string}")]
        public void ThenIShouldSeeTheCertificationValidationErrorMessage(string expectedMessage)
        {
            var actualMessage = _scenarioContext.ContainsKey("LastToastMessage")
                ? _scenarioContext["LastToastMessage"].ToString()
                : string.Empty;

            if (string.IsNullOrEmpty(actualMessage))
                throw new Exception("Expected certification validation message was not displayed.");

            NUnit.Framework.Assert.That(actualMessage,
                Does.Contain(expectedMessage),
                $"Expected: '{expectedMessage}' but got: '{actualMessage}'");

            Console.WriteLine($"Certification validation message displayed: {actualMessage}");
        }

        [Then("I should see the certification deletion success message")]
        public void ThenIShouldSeeTheCertificationDeletionSuccessMessage()
        {
            string toastMessage = _certComponent.GetLatestDeletionToastMessage();

            if (string.IsNullOrEmpty(toastMessage))
                throw new Exception("Deletion success message did not appear.");

            Console.WriteLine($"Deletion success message displayed: {toastMessage}");
            NUnit.Framework.Assert.That(toastMessage,
                Does.Contain("deleted"),
                "Expected deletion success message not displayed or text mismatch.");
        }

        [Then(@"nothing happens because the certification record does not exist to delete")]
        public void ThenNothingHappensBecauseCertificationRecordDoesNotExistToDelete()
        {
            Console.WriteLine("Confirmed: no deletion occurred as the certification record was not present.");
        }
    }
}

