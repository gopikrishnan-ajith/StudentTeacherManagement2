
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using StudentTeacher.SeleniumTests.Configuration;
using Xunit;

namespace StudentTeacher.SeleniumTests.Tests
{
    public class LoginTests
    {
        [Fact]
        public void Student_CanLoginSuccessfully()
        {
            using IWebDriver driver = new ChromeDriver();

            var wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(15)
            );

            driver.Navigate().GoToUrl(TestSettings.LoginUrl);

            driver.FindElement(By.Name("email"))
                .SendKeys("student@test.com");

            driver.FindElement(By.Name("password"))
                .SendKeys("Student@123");

            driver.FindElement(
                By.CssSelector("button[type='submit']")
            ).Click();

            wait.Until(d =>
                d.Url.Contains("/student-dashboard")
            );

            Assert.Contains(
                "/student-dashboard",
                driver.Url
            );

            Assert.Contains(
                "Student Dashboard",
                driver.PageSource
            );
        }
    }
}
