using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using StudentTeacher.SeleniumTests.Configuration;
using Xunit;

namespace StudentTeacher.SeleniumTests.Tests
{
    public class StudentReadOnlyTests
    {
        [Fact]
        public void Student_CanViewRecords_ButCannotManageStudents()
        {
            var options = new ChromeOptions();

            options.AddUserProfilePreference(
                "credentials_enable_service", false);

            options.AddUserProfilePreference(
                "profile.password_manager_enabled", false);

            options.AddUserProfilePreference(
                "profile.password_manager_leak_detection", false);

            options.AddArgument("--disable-features=PasswordLeakDetection,PasswordCheck");

            using IWebDriver driver = new ChromeDriver(options);

            var wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(20)
            );

            // 1. Login as Student
            driver.Navigate().GoToUrl(TestSettings.LoginUrl);

            driver.FindElement(By.Name("email"))
                .SendKeys(TestCredentials.StudentEmail);

            driver.FindElement(By.Name("password"))
                .SendKeys(TestCredentials.StudentPassword);

            driver.FindElement(
                By.CssSelector("button[type='submit']")
            ).Click();

            // 2. Verify Student Dashboard
            wait.Until(d =>
                d.Url.Contains("/student-dashboard")
            );

            wait.Until(d =>
                d.FindElement(By.TagName("body"))
                    .Text.Contains("Student Records")
            );

            // 3. Verify records section exists
            Assert.Contains(
                "Student Records",
                driver.PageSource
            );

            // 4. Verify teacher-only controls are unavailable
            Assert.Empty(
                driver.FindElements(
                    By.XPath("//button[contains(text(), 'Add Student')]")
                )
            );

            Assert.Empty(
                driver.FindElements(
                    By.XPath("//button[contains(text(), 'Edit')]")
                )
            );

            Assert.Empty(
                driver.FindElements(
                    By.XPath("//button[contains(text(), 'Delete')]")
                )
            );

            // 5. Verify student information
            Assert.Contains(
                "Student Dashboard",
                driver.PageSource
            );

            // Verify student records are displayed
            wait.Until(d =>
                d.FindElements(By.CssSelector("tbody tr")).Count > 0
            );

            Assert.NotEmpty(
                driver.FindElements(By.CssSelector("tbody tr"))
            );
        }
    }
}
