using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace MyWebApp.UI.Tests
{
    public class UiTests
    {
    private IWebDriver _driver;

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--headless=new");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");

            _driver = new ChromeDriver(options);
        }

        [TearDown]
        public void TearDown()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
            }
        }

        [Test]
        public void HomePageLoadsAndGreetingDisplayed()
        {
            var url = Environment.GetEnvironmentVariable("TEST_BASE_URL") ?? "http://localhost:5000";

            _driver.Navigate().GoToUrl(url);
            Assert.AreEqual("Azure Web App + Selenium Sample", _driver.Title);

            var welcome = _driver.FindElement(By.Id("welcome")).Text;
            Assert.IsTrue(welcome.Contains("Welcome to the sample app"));

            var btn = _driver.FindElement(By.Id("greet"));
            btn.Click();

            var greeting = _driver.FindElement(By.Id("greeting")).Text;
            Assert.AreEqual("Hello from Azure Web App!", greeting);
        }
    }
}
