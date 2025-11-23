using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using QuoteFormAutomation.Pages;
using QuoteFormAutomation.Framework.Driver;

namespace QuoteFormAutomation
{
    public class UnitTest1 : IDisposable
    {

        private IWebDriver driver;


        public UnitTest1()
        {
            driver = DriverFactory.GetDriver("firefox");
        }

        [Fact]
        public void Test2()
        {
            driver.Navigate().GoToUrl("https://skryabin.com/market/quote.html");

            GetAQuotePage quotePage = new GetAQuotePage(driver);
            quotePage.SubmitQuote(new Customer());


        }
        public void Test1()
        {
            driver.Navigate().GoToUrl("https://skryabin.com/market/quote.html");


            driver.FindElement(By.Id("name")).Click();
            driver.FindElement(By.Id("firstName")).SendKeys("Deepak");
            driver.FindElement(By.Id("middleName")).SendKeys("S");
            driver.FindElement(By.Id("lastName")).SendKeys("Nair");
            driver.FindElement(By.CssSelector(".ui-button-text-only")).
                FindElement(By.XPath("//div[@aria-describedby='nameDialog']//button//span[text()='Save']")).Click();


            driver.FindElement(By.Name("username")).SendKeys("deepak2025");
            driver.FindElement(By.Name("email")).SendKeys("deepak@email.com");
            driver.FindElement(By.Name("password")).SendKeys("Password123!");
            driver.FindElement(By.Name("confirmPassword")).SendKeys("Password123!");

            driver.FindElement(By.Name("agreedToPrivacyPolicy")).Click();


            driver.FindElement(By.Id("formSubmit")).Click();


        }


        public void Dispose()
        {
            DriverFactory.QuitDriver();
        }
    }
}