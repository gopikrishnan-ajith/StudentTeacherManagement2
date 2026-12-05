
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using StudentTeacher.SeleniumTests.Configuration;
using Xunit;

namespace StudentTeacher.SeleniumTests.Tests
{
    public class RegistrationTests
    {
        [Fact]
        public void Student_CanRegisterSuccessfully()
        {
            using IWebDriver driver = new ChromeDriver();

            var wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(15)
            );

            driver.Navigate().GoToUrl(TestSettings.RegisterUrl);

            string uniqueEmail =
                $"student_{Guid.NewGuid():N}@test.com";

            driver.FindElement(By.Name("name"))
                .SendKeys("Selenium Test Student");

            driver.FindElement(By.Name("dob"))
                .SendKeys("01012005");

            driver.FindElement(By.Name("email"))
                .SendKeys(uniqueEmail);

            driver.FindElement(By.Name("password"))
                .SendKeys("Student@123");

            driver.FindElement(
                By.CssSelector("button[type='submit']")
            ).Click();

            var successMessage = wait.Until(d =>
                d.FindElement(By.ClassName("success-message"))
            );

            Assert.Contains(
                "Registration successful",
                successMessage.Text
            );

            wait.Until(d =>
                d.Url.Contains("/login")
            );

            Assert.Contains("/login", driver.Url);
        }
    }
}
