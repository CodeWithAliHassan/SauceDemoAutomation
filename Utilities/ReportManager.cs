using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace SauceDemoAutomation.Utilities
{
    public static class ReportManager
    {
        private static ExtentReports? extent;

        public static ExtentReports GetReport()
        {
            if (extent == null)
            {
                string projectDirectory =
                    Directory.GetParent(
                        AppContext.BaseDirectory
                    )!
                    .Parent!
                    .Parent!
                    .FullName;

                string reportDirectory =
                    Path.Combine(
                        projectDirectory,
                        "Reports"
                    );

                Directory.CreateDirectory(reportDirectory);

                string reportPath =
                    Path.Combine(
                        reportDirectory,
                        "TestReport.html"
                    );

                var sparkReporter =
                    new ExtentSparkReporter(reportPath);

                sparkReporter.Config.DocumentTitle =
                    "SauceDemo Automation Test Report";

                sparkReporter.Config.ReportName =
                    "SauceDemo Automation Test Execution";

                extent = new ExtentReports();

                extent.AttachReporter(
                    sparkReporter
                );

                extent.AddSystemInfo(
                    "Application",
                    "SauceDemo"
                );

                extent.AddSystemInfo(
                    "Framework",
                    "Selenium + C# + NUnit"
                );

                extent.AddSystemInfo(
                    "Environment",
                    "QA"
                );

                extent.AddSystemInfo(
                    "OS",
                    Environment.OSVersion.ToString()
                );
            }

            return extent;
        }

        public static void FlushReport()
        {
            extent?.Flush();
        }
    }
}