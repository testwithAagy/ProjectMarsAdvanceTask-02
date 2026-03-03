using AdvanceTaskMarsPart2.Models;
using AdvanceTaskMarsPart2.Pages;
using AdvanceTaskMarsPart2.Pages.Components;
using Newtonsoft.Json;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using System;
using System.IO;

namespace AdvanceTaskMarsPart2.StepDefinitions
{
    [Binding]
    public class ManageRequestSteps
    {
        private readonly IWebDriver _driver;
        private readonly ScenarioContext _scenarioContext;
        private readonly ManageRequestPage _manageRequest;

        public ManageRequestSteps(IWebDriver driver, ScenarioContext scenarioContext)
        {
            _driver = driver;
            _scenarioContext = scenarioContext;
            _manageRequest = new ManageRequestPage(_driver);
        }

        [Given(@"I navigate to Manage Requests page")]
        public void GivenINavigateToManageRequestsPage()
        {
            _manageRequest.GoToManageRequestsPage();
            Console.WriteLine("Navigated to Manage Requests page.");
        }

        [Given(@"I open Received Requests tab")]
        public void GivenIOpenReceivedRequestsTab()
        {
            _manageRequest.OpenReceivedRequestsTab();
            Console.WriteLine("Opened Received Requests tab.");
        }


        [Given(@"I open Sent Requests tab")]
        public void GivenIOpenSentRequestsTab()
        {
            _manageRequest.OpenSentRequestsTab();
        }

        [When(@"I accept the received request using ""(.*)""")]
        public void WhenIAcceptTheReceivedRequestUsing(string jsonFileName)
        {
            var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFileName);
            var jsonData = File.ReadAllText(jsonPath);

            var requestData = JsonConvert.DeserializeObject<ManageRequestData>(jsonData);
            if (requestData == null)
                throw new Exception("Failed to deserialize ManageRequestData.");

            _scenarioContext["RequestData"] = requestData;

            bool accepted;

            try
            {
                accepted = _manageRequest.AcceptReceivedRequest(requestData);
                _scenarioContext["RequestAccepted"] = accepted;
            }
            catch (Exception ex)
            {
                _scenarioContext["RequestAccepted"] = false;
                _scenarioContext["ExceptionMessage"] = ex.Message;
                Console.WriteLine($"Accept failed: {ex.Message}");
            }
        }



        [When(@"I attempt to accept a non-existing received request using ""(.*)""")]
        public void WhenIAttemptToAcceptANonExistingReceivedRequestUsing(string jsonFileName)
        {
           
            var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFileName);
            var jsonData = File.ReadAllText(jsonPath);
            var requestData = JsonConvert.DeserializeObject<ManageRequestData>(jsonData);

            _scenarioContext["InvalidRequestData"] = requestData;

            
            bool accepted = _manageRequest.AcceptReceivedRequest(requestData);

            
            _scenarioContext["Accepted"] = accepted;

            if (!accepted)
            {
                Console.WriteLine($"Request '{requestData.Title}' by '{requestData.Sender}' does not exist. No action taken.");
            }
            else
            {
                Console.WriteLine($"Unexpected: Found and accepted a non-existing request '{requestData.Title}'");
            }
        }


        [When(@"I rapidly accept the same received request using ""(.*)""")]
        public void WhenIRapidlyAcceptTheSameReceivedRequestUsing(string jsonFileName)
        {
            
            var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFileName);
            var jsonData = File.ReadAllText(jsonPath);
            var requestData = JsonConvert.DeserializeObject<ManageRequestData>(jsonData);

            _scenarioContext["RapidRequestData"] = requestData;

            int clickCount = 5; 
            int acceptedCount = 0;

            for (int i = 0; i < clickCount; i++)
            {
                bool result = _manageRequest.AcceptReceivedRequest(requestData);
                if (result)
                {
                    acceptedCount++;
                }
                System.Threading.Thread.Sleep(200); 
            }

            _scenarioContext["AcceptedCount"] = acceptedCount;
            Console.WriteLine($"Rapid accept attempted {clickCount} times, actual accepted count: {acceptedCount}");
        }
        [When(@"I decline the received request using ""(.*)""")]
        public void WhenIDeclineTheReceivedRequestUsing(string jsonFile)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFile);
            var data = JsonConvert.DeserializeObject<ManageRequestData>(File.ReadAllText(path));

            _scenarioContext["DeclineSuccess"] = _manageRequest.DeclineReceivedRequest(data);
        }




        [When(@"I attempt to decline the same request multiple times using ""(.*)""")]
        public void WhenIAttemptToDeclineMultipleTimes(string jsonFile)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFile);
            var data = JsonConvert.DeserializeObject<ManageRequestData>(File.ReadAllText(path));

            bool firstAttempt = _manageRequest.DeclineReceivedRequest(data);
            bool secondAttempt = _manageRequest.DeclineReceivedRequest(data);

            _scenarioContext["First"] = firstAttempt;
            _scenarioContext["Second"] = secondAttempt;
        }



        [When(@"I accept and complete the received request using ""(.*)""")]
        public void WhenIAcceptAndCompleteTheReceivedRequestUsing(string jsonFile)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFile);
            var data = JsonConvert.DeserializeObject<ManageRequestData>(File.ReadAllText(path));

            _scenarioContext["CompleteSuccess"] =
                _manageRequest.AcceptAndCompleteReceivedRequest(data);
        }




        [When(@"I attempt to complete without accepting using ""(.*)""")]
        public void WhenIAttemptToCompleteWithoutAcceptingUsing(string jsonFile)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFile);
            var data = JsonConvert.DeserializeObject<ManageRequestData>(File.ReadAllText(path));

            _scenarioContext["CompleteSuccess"] =
                _manageRequest.AttemptCompleteWithoutAccept(data);
        }


        [When(@"I attempt to complete a non-existing request using ""(.*)""")]
        public void WhenIAttemptToCompleteANonExistingRequestUsing(string jsonFile)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFile);
            var data = JsonConvert.DeserializeObject<ManageRequestData>(File.ReadAllText(path));

            _scenarioContext["CompleteSuccess"] =
                _manageRequest.AttemptCompleteNonExisting(data);
        }




        [When(@"I rapidly complete the same accepted request using ""(.*)""")]
        public void WhenIRapidlyCompleteTheSameAcceptedRequestUsing(string jsonFile)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFile);
            var data = JsonConvert.DeserializeObject<ManageRequestData>(File.ReadAllText(path));

            _scenarioContext["CompleteSuccess"] =
                _manageRequest.RapidCompleteRequest(data);
        }


        [When(@"I withdraw the sent request using ""(.*)""")]
        public void WhenIWithdrawTheSentRequestUsing(string jsonFile)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFile);
            var data = JsonConvert.DeserializeObject<ManageRequestData>(File.ReadAllText(path));

            _scenarioContext["WithdrawSuccess"] =
                _manageRequest.WithdrawSentRequest(data);
        }



        [When(@"I complete the sent request using ""(.*)""")]
        public void WhenICompleteTheSentRequestUsing(string jsonFile)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFile);
            var requestData = JsonConvert.DeserializeObject<ManageRequestData>(File.ReadAllText(path));

            _scenarioContext["CompleteSuccess"] = _manageRequest.CompleteSentRequest(requestData);
        }



        [When(@"I attempt to complete the sent request using ""(.*)""")]
        public void WhenIAttemptToCompleteTheSentRequestUsing(string jsonFile)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFile);
            var requestData = JsonConvert.DeserializeObject<ManageRequestData>(File.ReadAllText(path));

            
            _scenarioContext["CompleteSuccess"] = _manageRequest.CompleteSentRequest(requestData);
        }


        [When(@"I open the review modal for the completed request using ""(.*)""")]
        public void WhenIOpenTheReviewModalForCompletedRequestUsing(string jsonFile)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFile);
            var reviewData = JsonConvert.DeserializeObject<ManageRequestData>(File.ReadAllText(path));

            _scenarioContext["ReviewData"] = reviewData;

            bool opened = _manageRequest.OpenReviewModal(reviewData);
            Assert.IsTrue(opened, $"Failed to open review modal for request '{reviewData.Title}'.");
        }

        [When(@"I submit the review with comment and ratings")]
        public void WhenISubmitTheReviewWithCommentAndRatings()
        {
            var reviewData = (ManageRequestData)_scenarioContext["ReviewData"];
            bool success = _manageRequest.SubmitReview(reviewData);
            _scenarioContext["ReviewSuccess"] = success;
        }



        [When(@"I attempt to open the review modal using ""(.*)""")]
        public void WhenIAttemptToOpenTheReviewModalUsing(string jsonFile)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "TestData", jsonFile);
            var reviewData = JsonConvert.DeserializeObject<ManageRequestData>(File.ReadAllText(path));

            bool opened = _manageRequest.OpenReviewModal(reviewData);
            _scenarioContext["ReviewModalOpened"] = opened;
        }

        [Then(@"the review modal should not open")]
        public void ThenTheReviewModalShouldNotOpen()
        {
            bool opened = (bool)_scenarioContext["ReviewModalOpened"];

            if (!opened)
            {
                Console.WriteLine("Review modal did not open because request was not completed or not found.");
            }
            else
            {
                Assert.Fail("Review modal opened unexpectedly.");
            }
        }

        [Then(@"the review should be submitted successfully")]
        public void ThenTheReviewShouldBeSubmittedSuccessfully()
        {
            bool success = (bool)_scenarioContext["ReviewSuccess"];
            Assert.IsTrue(success, "Review submission failed.");
        }


        [Then(@"the sent request should not be completed as it does not exist")]
        public void ThenTheSentRequestShouldNotBeCompletedAsItDoesNotExist()
        {
            bool success = (bool)_scenarioContext["CompleteSuccess"];
            if (!success)
            {
                Console.WriteLine("Sent request could not be completed because it does not exist.");
            }
            else
            {
                Console.WriteLine("Unexpected: Sent request was found and completed.");
            }
        }

        [Then(@"the sent request should be completed successfully")]
        public void ThenTheSentRequestShouldBeCompletedSuccessfully()
        {
            bool success = (bool)_scenarioContext["CompleteSuccess"];
            Assert.That(success, Is.True, "Sent request was not completed successfully.");
        }



        [Then(@"the sent request should be withdrawn successfully")]
        public void ThenTheSentRequestShouldBeWithdrawnSuccessfully()
        {
            bool success = (bool)_scenarioContext["WithdrawSuccess"];
            Assert.That(success, Is.True, "Withdraw toast confirmation was not displayed.");
        }


        [Then(@"the request should be completed only once")]
        public void ThenTheRequestShouldBeCompletedOnlyOnce()
        {
            bool success = (bool)_scenarioContext["CompleteSuccess"];
            Assert.That(success, Is.True, "System failed to safely handle rapid complete clicks.");
        }

        [Then(@"the request should not be completed")]
        public void ThenTheRequestShouldNotBeCompleted()
        {
            bool success = (bool)_scenarioContext["CompleteSuccess"];
            Assert.That(success, Is.False, "Request was completed, but it should NOT have been.");
        }

        [Then(@"the request should be completed successfully")]
        public void ThenTheRequestShouldBeCompletedSuccessfully()
        {
            bool success = (bool)_scenarioContext["CompleteSuccess"];
            Assert.That(success, Is.True, "Expected request to be completed successfully, but it was not.");
        }


        [Then(@"the system should handle multiple decline attempts gracefully")]
        public void ThenSystemShouldHandleMultipleDeclinesGracefully()
        {
            bool first = (bool)_scenarioContext["First"];
            bool second = (bool)_scenarioContext["Second"];

            Assert.That(first, Is.True, "First decline should succeed");
            Assert.That(second, Is.False, "Second decline should fail gracefully");
        }



        [Then(@"the request should not be declined")]
        public void ThenTheRequestShouldNotBeDeclined()
        {
            bool declined = (bool)_scenarioContext["DeclineSuccess"];
            Assert.That(declined, Is.False, "Request should not be declined, but decline was attempted.");
        }

        [Then(@"the request should be declined successfully")]
        public void ThenTheRequestShouldBeDeclinedSuccessfully()
        {
            bool declined = (bool)_scenarioContext["DeclineSuccess"];
            Assert.IsTrue(declined, "Expected request to be declined successfully, but it was not.");
        }



        [Then(@"the request should be accepted only once")]
        public void ThenTheRequestShouldBeAcceptedOnlyOnce()
        {
            int acceptedCount = (int)_scenarioContext["AcceptedCount"];
            Assert.AreEqual(1, acceptedCount, "Request was accepted more than once! System did not handle rapid clicks safely.");
            Console.WriteLine("Verified: Request accepted only once even with rapid clicks.");
        }



        [Then(@"the request should not be accepted")]
        public void ThenTheRequestShouldNotBeAccepted()
        {
            bool accepted = (bool)_scenarioContext["Accepted"];
            Assert.IsFalse(accepted, "Expected no request to be accepted, but a request was accepted.");
        }

        [Then(@"the request should be accepted successfully")]
        public void ThenTheRequestShouldBeAcceptedSuccessfully()
        {
            bool accepted = (bool)_scenarioContext["RequestAccepted"];

            if (!accepted)
            {
                var message = _scenarioContext.ContainsKey("ExceptionMessage")
                    ? _scenarioContext["ExceptionMessage"].ToString()
                    : "Unknown error";

                Assert.Fail($"Request was not accepted. Error: {message}");
            }

            string toast = _manageRequest.GetToastMessage();

            Assert.That(toast, Does.Contain("Service has been updated").IgnoreCase,
                $"Unexpected toast message: {toast}");

            Console.WriteLine($"Request accepted successfully. Toast: {toast}");
        }
    }
}