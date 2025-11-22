using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using QuoteFormAutomation.Pages;

namespace QuoteFormAutomation
{
    public class UnitTest1 : IDisposable
    {

        private IWebDriver driver;


        public UnitTest1()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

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
            driver.FindElement(By.Id("firstName")).SendKeys("wwwww");
            driver.FindElement(By.Id("middleName")).SendKeys("www");
            driver.FindElement(By.Id("lastName")).SendKeys("wwwwwww");
            driver.FindElement(By.CssSelector(".ui-button-text-only")).
                FindElement(By.XPath("//div[@aria-describedby='nameDialog']//button//span[text()='Save']")).Click();


            driver.FindElement(By.Name("username")).SendKeys("john2025");
            driver.FindElement(By.Name("email")).SendKeys("john.doe@email.com");
            driver.FindElement(By.Name("password")).SendKeys("Password123!");
            driver.FindElement(By.Name("confirmPassword")).SendKeys("Password123!");

            driver.FindElement(By.Name("agreedToPrivacyPolicy")).Click();


            driver.FindElement(By.Id("formSubmit")).Click();


        }


        public void Dispose()
        {
            driver.Quit();
        }
    }
}