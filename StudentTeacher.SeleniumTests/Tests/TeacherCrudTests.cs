
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using StudentTeacher.SeleniumTests.Configuration;
using Xunit;

namespace StudentTeacher.SeleniumTests.Tests
{
    public class TeacherCrudTests
    {
        [Fact]
        public void Teacher_CanPerformStudentCrudOperations()
        {
            var options = new ChromeOptions();

            options.AddUserProfilePreference(
                "credentials_enable_service", false);

            options.AddUserProfilePreference(
                "profile.password_manager_enabled", false);

            options.AddUserProfilePreference(
                "profile.password_manager_leak_detection", false);

            options.AddArgument(
                "--disable-features=PasswordLeakDetection,PasswordCheck");

            using IWebDriver driver = new ChromeDriver(options);

            var wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(20)
            );

            driver.Navigate().GoToUrl(TestSettings.LoginUrl);

            // 1. Login as Teacher
            driver.FindElement(By.Name("email"))
                .SendKeys(TestCredentials.TeacherEmail);

            driver.FindElement(By.Name("password"))
                .SendKeys(TestCredentials.TeacherPassword);

            driver.FindElement(
                By.CssSelector("button[type='submit']")
            ).Click();

            wait.Until(d =>
                d.Url.Contains("/teacher-dashboard")
            );

            // 2. Add Student
            string uniqueEmail =
                $"crud_{Guid.NewGuid():N}@test.com";

            wait.Until(d =>
                d.FindElement(By.XPath(
                    "//button[contains(text(), 'Add Student')]"
                ))
            ).Click();

            wait.Until(d =>
                d.FindElement(By.Name("name"))
            ).SendKeys("Selenium CRUD Student");

            driver.FindElement(By.Name("email"))
                .SendKeys(uniqueEmail);

            driver.FindElement(By.Name("age"))
                .SendKeys("21");

            driver.FindElement(By.Name("department"))
                .SendKeys("IT");

            driver.FindElement(By.XPath(
                "//form//button[contains(text(), 'Add Student')]"
            )).Click();

            wait.Until(d =>
                d.FindElement(By.TagName("body"))
                    .Text.Contains(uniqueEmail)
            );

            // 3. Edit Student
            var editButton = wait.Until(d =>
                d.FindElement(By.XPath(
                    $"//tr[td[contains(text(), '{uniqueEmail}')]]" +
                    "//button[contains(text(), 'Edit')]"
                ))
            );

            editButton.Click();

            var nameField = wait.Until(d =>
                d.FindElement(By.Name("name"))
            );

            nameField.Clear();
            nameField.SendKeys("Updated Selenium Student");

            driver.FindElement(By.XPath(
                "//form//button[contains(text(), 'Update Student')]"
            )).Click();

            wait.Until(d =>
                d.FindElement(By.TagName("body"))
                    .Text.Contains("Updated Selenium Student")
            );

            // 4. Delete Student
            var deleteButton = wait.Until(d =>
                d.FindElement(By.XPath(
                    $"//tr[td[contains(text(), '{uniqueEmail}')]]" +
                    "//button[contains(text(), 'Delete')]"
                ))
            );

            deleteButton.Click();

            // Handle JavaScript confirmation
            wait.Until(d => d.SwitchTo().Alert());

            driver.SwitchTo().Alert().Accept();

            // 5. Verify deletion
            wait.Until(d =>
                !d.FindElement(By.TagName("body"))
                    .Text.Contains(uniqueEmail)
            );

            Assert.DoesNotContain(
                uniqueEmail,
                driver.PageSource
            );
        }
    }
}
