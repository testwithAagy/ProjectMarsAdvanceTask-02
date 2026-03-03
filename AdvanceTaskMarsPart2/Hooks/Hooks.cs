using AdvanceTaskMarsPart2.Helpers;
using AdvanceTaskMarsPart2.Pages.Components;
using AdvanceTaskMarsPart2.Utilities;
using AventStack.ExtentReports;
using OpenQA.Selenium;
using Reqnroll;
using Reqnroll.BoDi;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace AdvanceTaskMarsPart2.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly IObjectContainer _objectContainer;
        private IWebDriver? _driver;
        private ExtentTest? _test;

        private static readonly object _reportLock = new object();

        public Hooks(IObjectContainer objectContainer)
        {
            _objectContainer = objectContainer;
        }

        #region BeforeScenario
        [BeforeScenario]
        public void BeforeScenario(ScenarioContext scenarioContext)
        {
            
            _driver = BrowserManager.InitializeDriver();
            _objectContainer.RegisterInstanceAs(_driver);

            
            var extent = ExtentReportManager.GetExtent();
            _test = ExtentReportManager.CreateTest(scenarioContext.ScenarioInfo.Title);



            
            if (scenarioContext.ScenarioInfo.Tags.Contains("ChangePassword"))
            {
               
                LoginHelper.LoginAsUser1(_driver!);
                _test!.Log(Status.Info, "Logged in as newuser2@test.com for Change Password scenario.");
                return;
            }


            
            LoginHelper.LoginAsTestUser(_driver!);

            
            if (scenarioContext.ScenarioInfo.Tags.Contains("Education"))
            {
                EducationHelper.NavigateToEducationTab(_driver!);
                try
                {
                    EducationHelper.DeleteAllEducationRecords(_driver!);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"No existing education records to delete: {ex.Message}");
                }
            }
            else if (scenarioContext.ScenarioInfo.Tags.Contains("Certification"))
            {
                CertificationHelper.NavigateToCertificationTab(_driver!);
                try
                {
                    CertificationHelper.DeleteAllCertificationRecords(_driver!);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"No existing certification records to delete: {ex.Message}");
                }
            }

            else if (scenarioContext.ScenarioInfo.Tags.Contains("Description"))
            {
                try
                {
                    
                    ProfileDescHelper.ClickEditDescription(_driver!);
                    ProfileDescHelper.ClearDescription(_driver!);
                    _test!.Log(Status.Info, "Existing profile description cleared before scenario.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"No existing description to clear: {ex.Message}");
                }
            }
        }
        #endregion

        #region AfterStep
        [AfterStep]
        public void AfterStep(ScenarioContext scenarioContext)
        {
            var stepType = scenarioContext.StepContext.StepInfo.StepDefinitionType.ToString();
            var stepText = scenarioContext.StepContext.StepInfo.Text;

            lock (_reportLock)
            {
                if (scenarioContext.TestError == null)
                {
                    _test!.Log(Status.Pass, $"{stepType} {stepText}");
                }
                else
                {
                   
                    var screenshot = ((ITakesScreenshot)_driver!).GetScreenshot();
                    string screenshotPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        $"Screenshot_{DateTime.Now.Ticks}_{Thread.CurrentThread.ManagedThreadId}.png");
                    screenshot.SaveAsFile(screenshotPath);

                    _test!.Log(Status.Fail, $"{stepType} {stepText}",
                        MediaEntityBuilder.CreateScreenCaptureFromPath(screenshotPath).Build());
                }
            }
            ExtentReportManager.FlushReport();
        }
        #endregion

        #region AfterScenario
        [AfterScenario]
        public void AfterScenario(ScenarioContext scenarioContext)
        {
            
            if (scenarioContext.ContainsKey("AddedEducations"))
            {
                var addedEducations = (List<string>)scenarioContext["AddedEducations"];
                EducationHelper.DeleteEducationRecordsByScenario(_driver!, addedEducations);
                foreach (var edu in addedEducations)
                    _test!.Log(Status.Info, $"Deleted Education '{edu}' added by this scenario");
            }

            
            if (scenarioContext.ContainsKey("AddedCertifications"))
            {
                var addedCerts = (List<string>)scenarioContext["AddedCertifications"];
                CertificationHelper.DeleteCertificationRecordsByScenario(_driver!, addedCerts);
                foreach (var cert in addedCerts)
                    _test!.Log(Status.Info, $"Deleted Certification '{cert}' added by this scenario");
            }





            if (scenarioContext.ScenarioInfo.Tags.Contains("ChangePassword"))
            {
                try
                {

                    var changePassword = new ChangePasswordComponent(_driver!);

                    
                    changePassword.WaitForToastToDisappear();

                   
                    ChangePasswordHelper.ResetPasswordToBaseline(
                        _driver!,
                        currentPassword: scenarioContext.ContainsKey("NewPassword")
                            ? scenarioContext["NewPassword"].ToString()!
                            : "Pass@1234", 
                        baselinePassword: "Pass@1234"
                    );

                    _test!.Log(Status.Info, "Password reset back to baseline after Change Password scenario.");
                }
                catch (Exception ex)
                {
                    _test!.Log(Status.Error, $"Failed to reset password: {ex.Message}");
                }
            }

            BrowserManager.QuitDriver();
        }
        #endregion
    }
}