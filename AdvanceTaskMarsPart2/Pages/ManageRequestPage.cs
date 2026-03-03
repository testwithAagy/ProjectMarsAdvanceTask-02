using AdvanceTaskMarsPart2.Models;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;

namespace AdvanceTaskMarsPart2.Pages.Components
{
    public class ManageRequestPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public ManageRequestPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

       

        private IWebElement ManageRequestsMenu =>
            _wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//div[contains(@class,'ui dropdown link item') and contains(.,'Manage Requests')]")));

        private IWebElement ReceivedRequestsTab =>
            _wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//a[text()='Received Requests']")));

        private IWebElement ToastMessage =>
            _wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".ns-box-inner")));

        private By ManageRequestDropdown = By.XPath("//div[contains(@class,'ui dropdown') and contains(.,'Manage Requests')]");
        private By VisibleDropdownMenu = By.XPath("//div[contains(@class,'menu') and contains(@class,'visible') and .//a[contains(.,'Received Requests') or contains(.,'Sent Requests')]]");
        private By SentRequestOption = By.XPath("//div[contains(@class,'menu') and contains(@class,'visible')]//a[normalize-space(text())='Sent Requests']");
        

        private IReadOnlyCollection<IWebElement> TableRows =>
            _wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(
                By.XPath("//table[contains(@class,'table')]//tbody/tr")));


        private void OpenManageRequestsDropdown()
        {
            var dropdown = _wait.Until(ExpectedConditions.ElementToBeClickable(ManageRequestDropdown));
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", dropdown);

            
            _wait.Until(ExpectedConditions.ElementIsVisible(VisibleDropdownMenu));
            Console.WriteLine("Manage Requests dropdown opened.");
        }

        
        public void OpenSentRequestsTab()
        {
            OpenManageRequestsDropdown(); 

            var sentOption = _wait.Until(d =>
            {
                var elem = d.FindElement(SentRequestOption);
                return elem.Displayed && elem.Enabled ? elem : null;
            });

            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", sentOption);

            _wait.Until(d => d.Url.Contains("SentRequest"));
            Console.WriteLine("Sent Requests tab opened successfully.");
        }

   
        public void GoToManageRequestsPage()
        {
            var dropdown = _wait.Until(
                ExpectedConditions.ElementToBeClickable(
                    By.XPath("//div[contains(@class,'ui dropdown') and contains(.,'Manage Requests')]")
                ));

            dropdown.Click();

            Console.WriteLine("Manage Requests dropdown opened.");
        }

        public void OpenReceivedRequestsTab()
        {
            Actions action = new Actions(_driver);
            action.MoveToElement(ManageRequestsMenu).Perform();

            _wait.Until(ExpectedConditions.ElementToBeClickable(ReceivedRequestsTab)).Click();
        }

        public bool AcceptReceivedRequest(ManageRequestData data)
        {
            foreach (var row in TableRows)
            {
                string title = row.FindElement(By.XPath("./td[2]")).Text.Trim();
                string sender = row.FindElement(By.XPath("./td[4]")).Text.Trim();
                string status = row.FindElement(By.XPath("./td[5]")).Text.Trim();

                if (status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                {
                    if (title.Contains(data.Title, StringComparison.OrdinalIgnoreCase)
                        || sender.Equals(data.Sender, StringComparison.OrdinalIgnoreCase))
                    {
                        var acceptBtn = row.FindElement(By.XPath(".//button[contains(text(),'Accept')]"));
                        acceptBtn.Click();
                        return true;
                    }
                }
            }

            return false;
        }

      
        public bool DeclineReceivedRequest(ManageRequestData requestData)
        {
            try
            {
                var rows = _wait.Until(d =>
                    d.FindElements(By.XPath("//table[contains(@class,'sortableHeader')]//tbody/tr")));

                foreach (var row in rows)
                {
                    var cols = row.FindElements(By.TagName("td"));

                    if (cols.Count < 8)
                        continue;

                    string rowTitle = cols[1].FindElements(By.TagName("a")).Count > 0
                        ? cols[1].FindElement(By.TagName("a")).Text.Trim()
                        : cols[1].Text.Trim();

                    string rowSender = cols[3].FindElements(By.TagName("a")).Count > 0
                        ? cols[3].FindElement(By.TagName("a")).Text.Trim()
                        : cols[3].Text.Trim();

                    string rowStatus = cols[4].Text.Trim();

                    Console.WriteLine($"ROW → {rowTitle} | {rowSender} | {rowStatus}");

                    if (rowTitle.Equals(requestData.Title, StringComparison.OrdinalIgnoreCase) &&
                        rowSender.Equals(requestData.Sender, StringComparison.OrdinalIgnoreCase) &&
                        rowStatus.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                    {
                        
                        var declineBtn = cols[7].FindElement(
                            By.XPath(".//button[contains(@class,'negative') and normalize-space()='Decline']"));

                        
                        ((IJavaScriptExecutor)_driver)
                            .ExecuteScript("arguments[0].scrollIntoView({block:'center'});", declineBtn);

                        
                        _wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(declineBtn));

                        
                        ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", declineBtn);

                        
                        _wait.Until(d =>
                            d.FindElements(By.XPath(
                                "//div[contains(@class,'ns-box-inner') and contains(text(),'Service has been updated')]")).Count > 0
                        );

                        Console.WriteLine($"Request '{requestData.Title}' declined successfully.");
                        return true;
                    }
                }

                Console.WriteLine($"Request '{requestData.Title}' could not be declined.");
                return false;
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("Timeout waiting for decline action.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Decline Exception: {ex}");
                return false;
            }
        }

        public bool AcceptAndCompleteReceivedRequest(ManageRequestData requestData)
        {
            try
            {
                var rows = _driver.FindElements(By.XPath("//table[contains(@class,'sortableHeader')]//tbody/tr"));

                foreach (var row in rows)
                {
                    var cols = row.FindElements(By.TagName("td"));
                    if (cols.Count < 8) continue;

                    string rowTitle = cols[1].Text.Trim();
                    string rowSender = cols[3].Text.Trim();
                    string rowStatus = cols[4].Text.Trim();

                    Console.WriteLine($"ROW → {rowTitle} | {rowSender} | {rowStatus}");

                    if (rowTitle.Equals(requestData.Title, StringComparison.OrdinalIgnoreCase) &&
                        rowSender.Equals(requestData.Sender, StringComparison.OrdinalIgnoreCase))
                    {
                        
                        if (rowStatus.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                        {
                            var acceptBtn = cols[7].FindElement(By.XPath(".//button[contains(@class,'primary')]"));

                            ScrollAndClick(acceptBtn);

                            WaitForToast();

                            Console.WriteLine("Request accepted successfully.");
                        }

                        
                        _wait.Until(d =>
                            row.FindElements(By.XPath(".//button[contains(text(),'Complete')]")).Count > 0
                        );

                        var completeBtn = row.FindElement(By.XPath(".//button[contains(text(),'Complete')]"));

                        ScrollAndClick(completeBtn);

                        WaitForToast();

                        Console.WriteLine("Request completed successfully.");
                        return true;
                    }
                }

                Console.WriteLine($"Request '{requestData.Title}' not found.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Accept+Complete Exception: {ex.Message}");
                return false;
            }
        }


        public bool AttemptCompleteWithoutAccept(ManageRequestData requestData)
        {
            try
            {
                var rows = _driver.FindElements(By.XPath("//table[contains(@class,'sortableHeader')]//tbody/tr"));

                foreach (var row in rows)
                {
                    var cols = row.FindElements(By.TagName("td"));
                    if (cols.Count < 8) continue;

                    string rowTitle = cols[1].Text.Trim();
                    string rowSender = cols[3].Text.Trim();
                    string rowStatus = cols[4].Text.Trim();

                    if (rowTitle.Equals(requestData.Title, StringComparison.OrdinalIgnoreCase) &&
                        rowSender.Equals(requestData.Sender, StringComparison.OrdinalIgnoreCase))
                    {
                        
                        var completeBtns = row.FindElements(By.XPath(".//button[contains(text(),'Complete')]"));

                        if (completeBtns.Count == 0)
                        {
                            Console.WriteLine("No Complete button available (correct behavior).");
                            return false;
                        }

                       
                        completeBtns[0].Click();
                        return true;
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }


        public bool AttemptCompleteNonExisting(ManageRequestData requestData)
        {
            try
            {
                var rows = _driver.FindElements(By.XPath("//table[contains(@class,'sortableHeader')]//tbody/tr"));

                foreach (var row in rows)
                {
                    var cols = row.FindElements(By.TagName("td"));
                    if (cols.Count < 8) continue;

                    string rowTitle = cols[1].Text.Trim();
                    string rowSender = cols[3].Text.Trim();

                    if (rowTitle.Equals(requestData.Title, StringComparison.OrdinalIgnoreCase) &&
                        rowSender.Equals(requestData.Sender, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Unexpected row found (should not exist).");
                        return true; 
                    }
                }

                Console.WriteLine("Non-existing request not found (correct behavior).");
                return false; 
            }
            catch
            {
                return false;
            }
        }



        public bool RapidCompleteRequest(ManageRequestData requestData)
        {
            try
            {
                var rows = _driver.FindElements(By.XPath("//table[contains(@class,'sortableHeader')]//tbody/tr"));

                foreach (var row in rows)
                {
                    var cols = row.FindElements(By.TagName("td"));
                    if (cols.Count < 8) continue;

                    string rowTitle = cols[1].Text.Trim();
                    string rowSender = cols[3].Text.Trim();
                    string rowStatus = cols[4].Text.Trim();

                    if (rowTitle.Equals(requestData.Title, StringComparison.OrdinalIgnoreCase) &&
                        rowSender.Equals(requestData.Sender, StringComparison.OrdinalIgnoreCase) &&
                        rowStatus.Equals("Accepted", StringComparison.OrdinalIgnoreCase))
                    {
                        var completeBtn = cols[7]
                            .FindElement(By.XPath(".//button[contains(text(),'Complete')]"));

                        ((IJavaScriptExecutor)_driver)
                            .ExecuteScript("arguments[0].scrollIntoView(true);", completeBtn);

                        
                        for (int i = 0; i < 5; i++)
                        {
                            completeBtn.Click();
                            Thread.Sleep(100);
                        }

                        
                        _wait.Until(d =>
                            d.FindElements(By.XPath("//div[contains(@class,'ns-box-inner') and contains(text(),'Service has been updated')]")).Count > 0
                        );

                        
                        Thread.Sleep(1000);
                        _driver.Navigate().Refresh();

                        return VerifyRequestCompleted(requestData);
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Destructive Complete Exception: {ex.Message}");
                return false;
            }
        }

        private bool VerifyRequestCompleted(ManageRequestData requestData)
        {
            var rows = _driver.FindElements(By.XPath("//table[contains(@class,'sortableHeader')]//tbody/tr"));

            foreach (var row in rows)
            {
                var cols = row.FindElements(By.TagName("td"));
                if (cols.Count < 8) continue;

                string rowTitle = cols[1].Text.Trim();
                string rowSender = cols[3].Text.Trim();
                string rowStatus = cols[4].Text.Trim();

                if (rowTitle.Equals(requestData.Title, StringComparison.OrdinalIgnoreCase) &&
                    rowSender.Equals(requestData.Sender, StringComparison.OrdinalIgnoreCase))
                {
                    return rowStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase);
                }
            }

            return false;
        }

        private void ScrollAndClick(IWebElement element)
        {
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", element);
            _wait.Until(d => element.Displayed && element.Enabled);
            element.Click();
        }

        private void WaitForToast()
        {
            _wait.Until(d =>
                d.FindElements(By.XPath("//div[contains(@class,'ns-box-inner') and contains(text(),'Service has been updated')]"))
                .Count > 0
            );
        }



        public bool WithdrawSentRequest(ManageRequestData requestData)
        {
            try
            {
                var rows = _driver.FindElements(By.XPath("//table[contains(@class,'sortableHeader')]//tbody/tr"));

                foreach (var row in rows)
                {
                    var cols = row.FindElements(By.TagName("td"));
                    if (cols.Count < 8) continue;

                    string rowTitle = cols[1].Text.Trim();
                    string rowRecipient = cols[3].Text.Trim();
                    string rowStatus = cols[4].Text.Trim();

                    Console.WriteLine($"ROW → {rowTitle} | {rowRecipient} | {rowStatus}");

                    if (rowTitle.Equals(requestData.Title, StringComparison.OrdinalIgnoreCase) &&
                        rowRecipient.Equals(requestData.Recipient, StringComparison.OrdinalIgnoreCase) &&
                        rowStatus.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                    {
                        var withdrawBtn = cols[7]
                            .FindElement(By.XPath(".//button[contains(@class,'negative')]"));

                        ((IJavaScriptExecutor)_driver)
                            .ExecuteScript("arguments[0].scrollIntoView(true);", withdrawBtn);

                        _wait.Until(d => withdrawBtn.Displayed && withdrawBtn.Enabled);
                        withdrawBtn.Click();

                        return WaitForSuccessToast();
                    }
                }

                Console.WriteLine("Withdraw failed: matching pending request not found.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Withdraw Exception: {ex.Message}");
                return false;
            }
        }

        public bool CompleteSentRequest(ManageRequestData requestData)
        {
            try
            {
                var rows = _driver.FindElements(By.XPath("//table[contains(@class,'sortableHeader')]//tbody/tr"));

                foreach (var row in rows)
                {
                    var cols = row.FindElements(By.TagName("td"));
                    if (cols.Count < 8) continue;

                    string rowTitle = cols[1].Text.Trim();
                    string rowRecipient = cols[3].Text.Trim();
                    string rowStatus = cols[4].Text.Trim();

                    if (rowTitle.Equals(requestData.Title, StringComparison.OrdinalIgnoreCase) &&
                        rowRecipient.Equals(requestData.Recipient, StringComparison.OrdinalIgnoreCase) &&
                        rowStatus.Equals("Accepted", StringComparison.OrdinalIgnoreCase))
                    {
                        var completeBtn = cols[7].FindElement(By.XPath(".//button[contains(@class,'positive') and text()='Completed']"));

                        ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView(true);", completeBtn);
                        _wait.Until(d => completeBtn.Displayed && completeBtn.Enabled);

                        completeBtn.Click();

                       
                        _wait.Until(d =>
                            d.FindElements(By.XPath("//div[contains(@class,'ns-box-inner') and contains(text(),'Request has been updated')]"))
                             .Count > 0);

                        Console.WriteLine($"Sent request '{requestData.Title}' completed successfully.");
                        return true;
                    }
                }

                Console.WriteLine($"Sent request '{requestData.Title}' not found or not in Accepted status.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CompleteSentRequest Exception: {ex.Message}");
                return false;
            }
        }

        public bool OpenReviewModal(ManageRequestData requestData)
        {
            try
            {
                var rows = _driver.FindElements(By.XPath("//table[contains(@class,'sortableHeader')]//tbody/tr"));

                foreach (var row in rows)
                {
                    var cols = row.FindElements(By.TagName("td"));
                    if (cols.Count < 8) continue;

                    string rowTitle = cols[1].Text.Trim();
                    string rowRecipient = cols[3].Text.Trim();
                    string rowStatus = cols[4].Text.Trim();

                    if (rowTitle.Equals(requestData.Title, StringComparison.OrdinalIgnoreCase) &&
                        rowRecipient.Equals(requestData.Recipient, StringComparison.OrdinalIgnoreCase) &&
                        rowStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase))
                    {
                        var reviewBtn = cols[7].FindElement(By.XPath(".//button[contains(text(),'Review')]"));
                        ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView(true);", reviewBtn);
                        reviewBtn.Click();
                        var modal = _wait.Until(d =>
                            d.FindElement(By.CssSelector("div.ui.tiny.modal.visible.active")));

                        Console.WriteLine("Review modal opened.");
                        return true;
                    }
                }

                Console.WriteLine("Completed request not found to review.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"OpenReviewModal Exception: {ex.Message}");
                return false;
            }
        }

        public bool SubmitReview(ManageRequestData requestData)
        {
            try
            {
                
                var commentInput = _wait.Until(d => d.FindElement(By.Id("reviewCommentInput")));
                commentInput.Clear();
                commentInput.SendKeys(requestData.Comment);

                
                SelectRating("communicationRating", requestData.CommunicationRating);
                SelectRating("serviceRating", requestData.ServiceRating);
                SelectRating("recommendRating", requestData.RecommendRating);

                var saveBtn = _driver.FindElement(By.XPath("//div[@class='ui teal button' and contains(.,'Save')]"));
                saveBtn.Click();

                
                var toast = _wait.Until(d =>
                    d.FindElement(By.XPath("//div[contains(@class,'ns-box-inner') and contains(text(),'Rating has been added')]")));

                Console.WriteLine($"Review submitted successfully. Toast: {toast.Text}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SubmitReview Exception: {ex.Message}");
                return false;
            }
        }

        
        private void SelectRating(string ratingDivId, int stars)
        {
            var starsElements = _driver.FindElements(By.CssSelector($"#{ratingDivId} .icon"));
            for (int i = 0; i < stars && i < starsElements.Count; i++)
            {
                starsElements[i].Click();
                Thread.Sleep(100); 
            }
        }

        public bool WaitForSuccessToast()
        {
            try
            {
                var toast = _wait.Until(d =>
                    d.FindElement(By.XPath("//div[contains(@class,'ns-box-inner')]")));

                string toastText = toast.Text.Trim();
                Console.WriteLine($"TOAST MESSAGE → {toastText}");

                return toastText.Equals("Service has been updated", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                Console.WriteLine("Toast did not appear.");
                return false;
            }
        }
        public string GetToastMessage()
        {
            return ToastMessage.Text.Trim();
        }

    }
}