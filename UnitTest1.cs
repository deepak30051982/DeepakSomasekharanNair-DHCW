using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using QuoteFormAutomation.Pages;
using QuoteFormAutomation.Framework.Driver;
using QuoteFormAutomation.Framework.Entities;
using QuoteFormAutomation.Framework.Helpers;

namespace QuoteFormAutomation
{
    public class UnitTest1 : IDisposable
    {

        private IWebDriver _driver;
        private FrameworkConfig _config;


        public UnitTest1()
        {
            _config = ConfigHelper.GetFrameworkConfig();
            _driver = DriverFactory.GetDriver(_config, "firefox");
             
        }


        public void SubmkityButton_ShouldSubmitQuote_RetrieveQuoteNumber()
        {
            _driver.Navigate().GoToUrl("https://skryabin.com/market/quote.html");

            GetAQuotePage quotePage = new GetAQuotePage(_driver);
            quotePage.EnterDetails(new Customer());
            quotePage.AgreePolicy();
            quotePage.SubmitQuote();
        }


        public void RefreshButton_ShouldReloadPage()
        {
            _driver.Navigate().GoToUrl("https://skryabin.com/market/quote.html");

            GetAQuotePage quotePage = new GetAQuotePage(_driver);
           
            quotePage.RefreshPage();
            Assert.Empty(quotePage.GetUsername());
        }


        public void ResetButton_ShouldClearAllFields()
        {
            _driver.Navigate().GoToUrl("https://skryabin.com/market/quote.html");

            GetAQuotePage quotePage = new GetAQuotePage(_driver);
            quotePage.EnterDetails(new Customer());
            quotePage.ResetPage();
 
            Assert.Empty(quotePage.GetUsername());
            Assert.Empty(quotePage.GetEmail());
            Assert.Empty(quotePage.GetPassword());
            Assert.Empty(quotePage.GetConfirmPassword());
            Assert.False(quotePage.IsPolicyAgreed());
            Assert.Empty(quotePage.GetName());
            
        }

        public void Test1()
        {
            _driver.Navigate().GoToUrl("https://skryabin.com/market/quote.html");


            _driver.FindElement(By.Id("name")).Click();
            _driver.FindElement(By.Id("firstName")).SendKeys("Deepak");
            _driver.FindElement(By.Id("middleName")).SendKeys("S");
            _driver.FindElement(By.Id("lastName")).SendKeys("Nair");
            _driver.FindElement(By.CssSelector(".ui-button-text-only")).
                FindElement(By.XPath("//div[@aria-describedby='nameDialog']//button//span[text()='Save']")).Click();


            _driver.FindElement(By.Name("username")).SendKeys("deepak2025");
            _driver.FindElement(By.Name("email")).SendKeys("deepak@email.com");
            _driver.FindElement(By.Name("password")).SendKeys("Password123!");
            _driver.FindElement(By.Name("confirmPassword")).SendKeys("Password123!");

            _driver.FindElement(By.Name("agreedToPrivacyPolicy")).Click();


            _driver.FindElement(By.Id("formSubmit")).Click();


        }


        public void Dispose()
        {
            DriverFactory.QuitDriver();
        }
    }
}