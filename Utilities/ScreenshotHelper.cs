using OpenQA.Selenium;

namespace SauceDemoAutomation.Utilities
{
    public static class ScreenshotHelper
    {
        public static string TakeScreenshot(
            IWebDriver driver,
            string testName)
        {
            try
            {
                // Example:
                // C:\Users\alihassan\SauceDemoAutomation\bin\Debug\net10.0\
                string outputDirectory = AppContext.BaseDirectory;

                // Go:
                // net10.0 → Debug → bin → SauceDemoAutomation
                DirectoryInfo projectDirectory =
                    Directory.GetParent(outputDirectory)!
                        .Parent!
                        .Parent!;

                string screenshotDirectory =
                    Path.Combine(
                        projectDirectory.FullName,
                        "Screenshots"
                    );

                Directory.CreateDirectory(
                    screenshotDirectory
                );

                string timestamp =
                    DateTime.Now.ToString(
                        "yyyyMMdd_HHmmss_fff"
                    );

                foreach (char invalidChar
                    in Path.GetInvalidFileNameChars())
                {
                    testName = testName.Replace(
                        invalidChar,
                        '_'
                    );
                }

                string fileName =
                    $"{testName}_{timestamp}.png";

                string filePath =
                    Path.Combine(
                        screenshotDirectory,
                        fileName
                    );

                Screenshot screenshot =
                    ((ITakesScreenshot)driver)
                    .GetScreenshot();

                screenshot.SaveAsFile(filePath);

                Console.WriteLine(
                    $"Screenshot saved: {filePath}"
                );

                return filePath;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Screenshot failed: {ex.Message}"
                );

                return string.Empty;
            }
        }
    }
}