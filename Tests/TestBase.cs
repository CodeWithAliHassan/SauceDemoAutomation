using AventStack.ExtentReports;
using NUnit.Framework;
using OpenQA.Selenium;
using SauceDemoAutomation.Drivers;
using SauceDemoAutomation.Utilities;

namespace SauceDemoAutomation.Tests
{
    public class TestBase
    {
        protected IWebDriver? driver;

        protected ExtentTest test = null!;

        private static readonly ExtentReports extent =
            ReportManager.GetReport();

        [SetUp]
        public void SetUp()
        {
            LoggerHelper.Initialize();

            string testName =
                TestContext.CurrentContext.Test.Name;

            LoggerHelper.Info(
                $"Test started: {testName}"
            );

            driver = DriverFactory.GetDriver();

            LoggerHelper.Info(
                $"Navigating to: {ConfigReader.BaseUrl}"
            );

            driver.Navigate().GoToUrl(
                ConfigReader.BaseUrl
            );

            test = extent.CreateTest(testName);

            test.Info("Test execution started");
        }
        [TearDown]
        public void TearDown()
        {
            try
            {
                var status =
                    TestContext.CurrentContext.Result
                        .Outcome.Status;

                string testName =
                    TestContext.CurrentContext.Test.Name;

                if (status ==
                    NUnit.Framework.Interfaces.TestStatus.Passed)
                {
                    LoggerHelper.Pass(
                        $"Test passed: {testName}"
                    );

                    test.Pass(
                        "Test passed successfully"
                    );
                }
                else if (status ==
                         NUnit.Framework.Interfaces.TestStatus.Failed)
                {
                    string errorMessage =
                        TestContext.CurrentContext.Result
                            .Message ?? "Test failed";

                    LoggerHelper.Error(
                        $"Test failed: {testName}"
                    );

                    LoggerHelper.Error(
                        errorMessage
                    );

                    test.Fail(errorMessage);

                    if (driver != null)
                    {
                        string screenshotPath =
                            ScreenshotHelper.TakeScreenshot(
                                driver,
                                testName
                            );

                        if (!string.IsNullOrEmpty(
                            screenshotPath))
                        {
                            LoggerHelper.Info(
                                $"Screenshot captured: {screenshotPath}"
                            );

                            test.AddScreenCaptureFromPath(
                                screenshotPath
                            );
                        }
                    }
                }
                else
                {
                    LoggerHelper.Warning(
                        $"Test status: {status}"
                    );

                    test.Skip(
                        $"Test status: {status}"
                    );
                }
            }
            catch (Exception ex)
            {
                LoggerHelper.Error(
                    $"Teardown error: {ex.Message}"
                );
            }
            finally
            {
                driver?.Quit();
                driver?.Dispose();
            }
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            ReportManager.FlushReport();
        }
    }
}