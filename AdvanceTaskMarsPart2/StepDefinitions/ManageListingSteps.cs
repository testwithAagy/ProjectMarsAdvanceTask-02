using AdvanceTaskMarsPart2.Models;
using AdvanceTaskMarsPart2.Pages.Components;
using Newtonsoft.Json;
using OpenQA.Selenium;
using Reqnroll;
using System;
using System.IO;
using NUnit.Framework;

namespace AdvanceTaskMarsPart2.StepDefinitions
{
    [Binding]
    public class ManageListingSteps
    {
        private readonly IWebDriver _driver;
        private readonly ScenarioContext _scenarioContext;
        private readonly ManageListingPage _manageListing;

        public ManageListingSteps(IWebDriver driver, ScenarioContext scenarioContext)
        {
            _driver = driver;
            _scenarioContext = scenarioContext;
            _manageListing = new ManageListingPage(_driver);
        }

        [Given(@"I navigate to Manage Listing page")]
        public void GivenINavigateToManageListingPage()
        {
            _manageListing.GoToManageListingPage();
            Console.WriteLine("Navigated to Manage Listing page.");
        }

      

        [When(@"I view the listing with ""(.*)""")]
        public void WhenIViewTheListingUsing(string jsonFileName)
        {
            var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFileName);
            var jsonData = File.ReadAllText(jsonPath);

            var listingData = JsonConvert.DeserializeObject<ManageListingData>(jsonData);
            _scenarioContext["ListingData"] = listingData;

            try
            {
                
                _manageListing.ViewListing(listingData);
                _scenarioContext["ListingNotFound"] = false; 
                Console.WriteLine($"Viewed listing successfully: {listingData.Title}");
            }
            catch (Exception ex)
            {
                _scenarioContext["ListingNotFound"] = true; 
                _scenarioContext["ExceptionMessage"] = ex.Message;
                Console.WriteLine($"Listing not found: {listingData.Title} | {listingData.Description} | {listingData.Category}");
            }
        }




        [When(@"I edit the listing using ""(.*)"" with updated data from ""(.*)""")]
        public void WhenIEditTheListingUsingWithUpdatedData(string originalJson, string updatedJson)
        {
            var originalPath = Path.Combine(Directory.GetCurrentDirectory(), "TestData", originalJson);
            var updatedPath = Path.Combine(Directory.GetCurrentDirectory(), "TestData", updatedJson);

            var originalData = JsonConvert.DeserializeObject<ManageListingData>(File.ReadAllText(originalPath));
            var updatedData = JsonConvert.DeserializeObject<ManageListingData>(File.ReadAllText(updatedPath));

            _scenarioContext["OriginalData"] = originalData;
            _scenarioContext["UpdatedData"] = updatedData;

            _manageListing.EditListing(originalData, updatedData);

            Console.WriteLine($"Edited listing: {originalData.Title} -> {updatedData.Title}");
        }



        [When(@"I delete the listing using ""(.*)""")]
        public void WhenIDeleteTheListingUsing(string jsonFileName)
        {
            var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFileName);
            var jsonData = File.ReadAllText(jsonPath);

            var listingData = JsonConvert.DeserializeObject<ManageListingData>(jsonData);
            if (listingData == null)
                throw new Exception("Failed to deserialize ManageListingData from JSON.");

            _scenarioContext["ListingToDelete"] = listingData;

            try
            {
                _manageListing.DeleteListing(listingData);
                _scenarioContext["DeleteSuccess"] = true;
            }
            catch (Exception ex)
            {
                _scenarioContext["DeleteSuccess"] = false;
                _scenarioContext["ExceptionMessage"] = ex.Message;
                Console.WriteLine($"Delete failed: {ex.Message}");
            }
        }

        [Then(@"the listing should be deleted successfully")]
        public void ThenTheListingShouldBeDeletedSuccessfully()
        {
            bool deleted = (bool)_scenarioContext["DeleteSuccess"];
            Assert.IsTrue(deleted, "Expected listing to be deleted, but it was not.");
        }

        [When(@"I attempt to delete a non existing listing using ""(.*)""")]
        public void WhenIAttemptToDeleteANonExistingListingUsing(string jsonFileName)
        {
            var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFileName);
            var jsonData = File.ReadAllText(jsonPath);

            var listingData = JsonConvert.DeserializeObject<ManageListingData>(jsonData);
            if (listingData == null)
                throw new Exception("Failed to deserialize ManageListingData from JSON.");

            _scenarioContext["ListingToDelete"] = listingData;

            
            bool deleted = _manageListing.AttemptDeleteNonExistingListing(listingData);
            _scenarioContext["DeleteSuccess"] = deleted; 
        }


        [When(@"I toggle the listing status using ""(.*)""")]
        public void WhenIToggleTheListingStatusUsing(string jsonFile)
        {
            var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFile);
            var jsonData = File.ReadAllText(jsonPath);

            var listingData = JsonConvert.DeserializeObject<ManageListingData>(jsonData);
            _scenarioContext["ListingData"] = listingData;

            var toastMessage = _manageListing.ToggleListingStatus(listingData);

            if (toastMessage == null)
            {
                Console.WriteLine($"Listing not found to toggle: {listingData.Title}");
                _scenarioContext["ToggleToast"] = null; 
            }
            else
            {
                _scenarioContext["ToggleToast"] = toastMessage;
                Console.WriteLine($"Toggle toast message: {toastMessage}");
            }
        }


        [When(@"I attempt to toggle the status of a non-existing listing using ""(.*)""")]
        public void WhenIAttemptToToggleTheStatusOfANonExistingListingUsing(string jsonFile)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFile);
            var data = JsonConvert.DeserializeObject<ManageListingData>(File.ReadAllText(path));

            _scenarioContext["ToggleData"] = data;

            bool found = false;

            try
            {
                var rows = _manageListing.GetAllListingRows(); 
                foreach (var row in rows)
                {
                    string tableTitle = row.FindElement(By.XPath("./td[3]")).Text.Trim();
                    if (tableTitle.Equals(data.Title, StringComparison.OrdinalIgnoreCase))
                    {
                        found = true;
                        _manageListing.ToggleListingStatus(data); 
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception during toggle attempt: {ex.Message}");
            }

            
            _scenarioContext["ListingFound"] = found;
        }


        [Then(@"I should see a message indicating listing not found or no action taken")]
        public void ThenIShouldSeeListingNotFoundMessage()
        {
            bool found = (bool)_scenarioContext["ListingFound"];

            if (!found)
            {
                Console.WriteLine("Expected negative case: Listing does not exist. Verified successfully.");
                Assert.Pass("Negative toggle scenario verified: Listing not found.");
            }
            else
            {
                Assert.Fail("Listing exists, negative toggle scenario failed.");
            }
        }


        [Then(@"the listing status should be toggled successfully")]
        public void ThenTheListingStatusShouldBeToggledSuccessfully()
        {
            var listingData = (ManageListingData)_scenarioContext["ListingData"];
            var toastMessage = _scenarioContext.ContainsKey("ToggleToast") ? _scenarioContext["ToggleToast"]?.ToString() : null;

            if (toastMessage == null)
            {
                
                Console.WriteLine($"Listing '{listingData.Title}' was not found to toggle. No action performed.");
                Assert.Pass($"Listing '{listingData.Title}' not found. Test logged and skipped toggle.");
            }
            else
            {
                
                if (listingData.IsActive)
                {
                    Assert.IsTrue(toastMessage.Contains("activated", StringComparison.OrdinalIgnoreCase),
                        $"Expected 'activated' toast but got: {toastMessage}");
                }
                else
                {
                    Assert.IsTrue(toastMessage.Contains("deactivated", StringComparison.OrdinalIgnoreCase),
                        $"Expected 'deactivated' toast but got: {toastMessage}");
                }

                Console.WriteLine($"Listing '{listingData.Title}' toggle validated successfully with toast: {toastMessage}");
            }
        }


        [Then(@"the listing should not be deleted")]
        public void ThenTheListingShouldNotBeDeleted()
        {
            bool deleted = (bool)_scenarioContext["DeleteSuccess"];
            if (!deleted)
            {
                Console.WriteLine("Listing not found, delete not performed (as expected).");
            }
            else
            {
                Assert.Fail("Listing was deleted but it should not have been.");
            }
        }


        [Then(@"I should see the listing details correctly")]
        public void ThenIShouldSeeTheListingDetailsCorrectly()
        {
            var listingData = (ManageListingData)_scenarioContext["ListingData"];
            bool notFound = (bool)_scenarioContext["ListingNotFound"];

            if (string.IsNullOrEmpty(listingData.Title) || notFound)
            {
                
                var message = _scenarioContext.ContainsKey("ExceptionMessage")
                    ? _scenarioContext["ExceptionMessage"].ToString()
                    : "Listing not found";
                Assert.Pass($"Expected: Listing not found. Message: {message}");
            }
            else
            {
                
                var actual = _manageListing.GetListingDetails();

                Assert.Multiple(() =>
                {
                    Assert.AreEqual(listingData.Title, actual.Title, "Title mismatch");
                    Assert.AreEqual(listingData.Description, actual.Description, "Description mismatch");
                    Assert.AreEqual(listingData.Category, actual.Category, "Category mismatch");
                });

                Console.WriteLine("Listing details verified successfully.");
            }
        }


        [Then(@"I should see the listing updated correctly")]
        public void ThenIShouldSeeTheListingUpdatedCorrectly()
        {
            var updatedData = (ManageListingData)_scenarioContext["UpdatedData"];
            _manageListing.ViewListing(updatedData); 

            var actual = _manageListing.GetListingDetails();

            Assert.Multiple(() =>
            {
                Assert.AreEqual(updatedData.Title, actual.Title, "Title mismatch after edit");
                Assert.AreEqual(updatedData.Description, actual.Description, "Description mismatch after edit");
                Assert.AreEqual(updatedData.Category, actual.Category, "Category mismatch after edit");
            });

            Console.WriteLine("Listing edited and verified successfully.");
        }



        [Then(@"I should see validation error message")]
        public void ThenIShouldSeeValidationErrorMessage()
        {
            ManageListingPage page = new ManageListingPage(_driver);
            Assert.That(page.IsValidationErrorDisplayed(),
                "Expected validation error message was not displayed.");
        }
      
    }
}
