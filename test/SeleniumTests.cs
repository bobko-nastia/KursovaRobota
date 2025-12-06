using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;

namespace Lab3New.Tests
{
    public class SeleniumTests
    {
        private IWebDriver _driver;
        private const string BaseUrl = "http://localhost:5021"; 

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--headless"); // Run in headless mode for CI/CD or background execution
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--window-size=1920,1080");

            _driver = new ChromeDriver(options);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        [TearDown]
        public void Teardown()
        {
            _driver.Quit();
            _driver.Dispose();
        }

        [Test]
        public void CreateProduct_ValidData_ShouldAddToGrid()
        {
            _driver.Navigate().GoToUrl(BaseUrl);

            _driver.FindElement(By.Id("productName")).SendKeys("Test Product");
            _driver.FindElement(By.Id("productPrice")).SendKeys("99.99");
            
            var sizeSelect = new SelectElement(_driver.FindElement(By.Id("productSize")));
            sizeSelect.SelectByText("M");

            _driver.FindElement(By.Id("productColor")).SendKeys("Blue");

            _driver.FindElement(By.CssSelector("#createProductForm button[type='submit']")).Click();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("productsList")));
            
            Thread.Sleep(1000); 

            var pageSource = _driver.PageSource;
            Assert.That(pageSource, Does.Contain("Test Product"));
            Assert.That(pageSource, Does.Contain("Blue"));
        }

        [Test]
        public void CreateProduct_MissingName_ShouldNotSubmit()
        {
            _driver.Navigate().GoToUrl(BaseUrl);

            _driver.FindElement(By.Id("productPrice")).SendKeys("50.00");
            var sizeSelect = new SelectElement(_driver.FindElement(By.Id("productSize")));
            sizeSelect.SelectByText("S");
            _driver.FindElement(By.Id("productColor")).SendKeys("Red");

            var submitBtn = _driver.FindElement(By.CssSelector("#createProductForm button[type='submit']"));
            submitBtn.Click();

            var nameInput = _driver.FindElement(By.Id("productName"));
            Assert.That(nameInput.GetAttribute("required"), Is.Not.Null);
        }

        [Test]
        public void CreateOrder_ValidProductIds_ShouldAddToGrid()
        {
            _driver.Navigate().GoToUrl(BaseUrl);

            CreateProduct_ValidData_ShouldAddToGrid(); 
            
            var productCards = _driver.FindElements(By.CssSelector("#productsList .card"));
            if (productCards.Count > 0)
            {
                var firstCardText = productCards[0].Text;

                var idPart = firstCardText.Split("ID: ")[1].Split("\n")[0].Trim();

                _driver.FindElement(By.Id("orderProductIds")).SendKeys(idPart);
                _driver.FindElement(By.CssSelector("#createOrderForm button[type='submit']")).Click();

                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
                Thread.Sleep(1000);

                var ordersList = _driver.FindElement(By.Id("ordersList"));
                Assert.That(ordersList.Text, Does.Contain("Order #"));
            }
            else
            {
                Assert.Inconclusive("No products found to create order with.");
            }
        }

        [Test]
        public void CreateOrder_InvalidIds_ShouldShowAlert()
        {
             _driver.Navigate().GoToUrl(BaseUrl);

            _driver.FindElement(By.Id("orderProductIds")).SendKeys("999999"); // Assuming this ID doesn't exist
            _driver.FindElement(By.CssSelector("#createOrderForm button[type='submit']")).Click();

            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
                wait.Until(ExpectedConditions.AlertIsPresent());
                var alert = _driver.SwitchTo().Alert();
                Assert.That(alert.Text, Does.Contain("Error"));
                alert.Accept();
            }
            catch (WebDriverTimeoutException)
            {
                 Assert.Fail("Expected alert was not shown.");
            }
        }
    }
}
