
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Xunit;

namespace StudentTeacher.SeleniumTests.Tests
{
    public class BrowserLaunchTests
    {
        [Fact]
        public void ChromeBrowser_LaunchesSuccessfully()
        {
            using IWebDriver driver = new ChromeDriver();

            driver.Navigate().GoToUrl("https://www.google.com");

            Assert.Contains("Google", driver.Title);
        }
    }
}
