using Microsoft.Extensions.Configuration;

namespace SauceDemoAutomation.Utilities
{
    public static class ConfigReader
    {
        private static readonly IConfiguration configuration;

        static ConfigReader()
        {
            configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("Configurations/appsettings.json", optional: false, reloadOnChange: false)
                .Build();
        }

        public static string BaseUrl =>
            configuration["Application:BaseUrl"]!;

        public static string Browser =>
            configuration["Browser:Name"]!;

        public static bool Headless =>
            bool.Parse(configuration["Browser:Headless"]!);

        public static int ExplicitWait =>
            int.Parse(configuration["Timeouts:ExplicitWait"]!);

        public static string ReportPath =>
            configuration["Reporting:ReportPath"]!;

        public static string ScreenshotPath =>
            configuration["Reporting:ScreenshotPath"]!;
    }
}