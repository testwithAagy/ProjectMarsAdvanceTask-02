using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System;
using System.IO;

namespace AdvanceTaskMarsPart2.Utilities
{
    public static class ExtentReportManager
    {
        private static ExtentReports? _extent;
        private static ExtentTest? _test;


        public static ExtentReports GetExtent()
        {
            if (_extent == null)
            {
                string projectRoot = Directory.GetCurrentDirectory();
                string reportFolder = Path.Combine(projectRoot, "Reports");
                Directory.CreateDirectory(reportFolder);

                string reportPath = Path.Combine(reportFolder, "TestReport.html");

                var htmlReporter = new ExtentSparkReporter(reportPath);
                htmlReporter.Config.DocumentTitle = "Automation Test Report";
                htmlReporter.Config.ReportName = "Mars Project Test Results";

                _extent = new ExtentReports();
                _extent.AttachReporter(htmlReporter);
                _extent.AddSystemInfo("Environment", "QA");
                _extent.AddSystemInfo("Browser", "Chrome");
            }

            return _extent;
        }

        public static ExtentTest CreateTest(string scenarioName)
        {
            _test = _extent!.CreateTest(scenarioName);
            return _test;
        }

        public static ExtentTest GetTest()
        {
            return _test!;
        }

        public static void FlushReport()
        {
            _extent!.Flush();
        }
    }
}