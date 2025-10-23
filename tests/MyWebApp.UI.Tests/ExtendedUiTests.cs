using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;

namespace MyWebApp.UI.Tests
{
    public class ExtendedUiTests
    {
        private IWebDriver _driver;
        private WebDriverWait? _wait;

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--headless=new");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");

            _driver = new ChromeDriver(options);
            _wait = new WebDriverWait(new SystemClock(), _driver, TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(250));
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

        private string BaseUrl => Environment.GetEnvironmentVariable("TEST_BASE_URL") ?? "http://localhost:5000";

        [Test]
        public void GreetingInitiallyEmpty()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            var greetingEl = _driver.FindElement(By.Id("greeting"));
            Assert.AreEqual(string.Empty, greetingEl.Text);
        }

        [Test]
        public void GreetingAppearsAfterClick()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            _driver.FindElement(By.Id("greet")).Click();

            var greetingEl = _wait!.Until(d => d.FindElement(By.Id("greeting")));
            Assert.AreEqual("Hello from Azure Web App!", greetingEl.Text);
        }

        [Test]
        public void MultipleClicksDoNotDuplicateText()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            var btn = _driver.FindElement(By.Id("greet"));
            btn.Click();
            _wait!.Until(d => d.FindElement(By.Id("greeting")).Text.Length > 0);

            // Click again and ensure the text stays the same (API returns same string)
            btn.Click();
            var greetingText = _driver.FindElement(By.Id("greeting")).Text;
            Assert.AreEqual("Hello from Azure Web App!", greetingText);
        }

        [Test]
        public void WelcomeHeaderIsPresentAndVisible()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            var header = _driver.FindElement(By.Id("welcome"));
            Assert.IsTrue(header.Displayed);
            Assert.IsTrue(header.Text.Contains("Welcome to the sample app"));
        }
    }
}
