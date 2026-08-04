using NUnit.Framework;
using SauceDemoAutomation.Utilities;

namespace SauceDemoAutomation.Data
{
    public static class LoginTestData
    {
        public static IEnumerable<TestCaseData> GetLoginData()
        {
            string filePath = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                "Data",
                "TestData.xlsx"
            );

            var data = ExcelHelper.ReadExcelData(
                filePath,
                "LoginData"
            );

            foreach (var row in data)
            {
                yield return new TestCaseData(
                    row["TestCaseID"],
                    row["Username"],
                    row["Password"],
                    row["ExpectedResult"]
                ).SetName(row["TestCaseID"]);
            }
        }
    }
}