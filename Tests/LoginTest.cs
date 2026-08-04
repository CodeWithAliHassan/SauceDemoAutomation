using NUnit.Framework;
using SauceDemoAutomation.Data;
using SauceDemoAutomation.Pages;

namespace SauceDemoAutomation.Tests
{
    public class LoginTests : TestBase
    {
        private LoginPage loginPage = null!;

        [SetUp]
        public void TestSetup()
        {
            loginPage = new LoginPage(driver);
        }

        [Test]
        [TestCaseSource(
            typeof(LoginTestData),
            nameof(LoginTestData.GetLoginData)
        )]
        public void LoginTest(
            string testCaseId,
            string username,
            string password,
            string expectedResult)
        {
            loginPage.Login(username, password);

            if (expectedResult == "Success")
            {
                Assert.That(
                    driver.Url,
                    Does.Contain("inventory.html"),
                    $"{testCaseId}: Login should succeed."
                );
            }
            else
            {
                Assert.That(
                    loginPage.IsErrorMessageDisplayed(),
                    Is.True,
                    $"{testCaseId}: Expected login error."
                );
            }
        }

    }
}