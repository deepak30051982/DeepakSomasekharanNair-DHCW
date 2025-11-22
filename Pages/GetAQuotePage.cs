using OpenQA.Selenium;
using SeleniumExtras.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace QuoteFormAutomation.Pages
{
    public class GetAQuotePage
    {
        private readonly IWebDriver _driver;

        [FindsBy(How = How.Id, Using = "name")]
        private IWebElement NameField;

        [FindsBy(How = How.Name, Using = "firstName")]
        private IWebElement FirstNameField;

        [FindsBy(How = How.Id, Using = "middleName")]
        private IWebElement MiddleNameField;

        [FindsBy(How = How.Id, Using = "lastName")]
        private IWebElement LastNameField;

        [FindsBy(How = How.XPath, Using = "//div[@aria-describedby='nameDialog']//button//span[text()='Save']")]
        private IWebElement SaveField;

        [FindsBy(How = How.Name, Using = "username")]
        private IWebElement UsernameField;

        [FindsBy(How = How.Name, Using = "email")]
        private IWebElement EmailField;

        [FindsBy(How = How.Name, Using = "password")]
        private IWebElement PasswordField;

        [FindsBy(How = How.Name, Using = "confirmPassword")]
        private IWebElement ConfirmPasswordField;

        [FindsBy(How = How.Name, Using = "agreedToPrivacyPolicy")]
        private IWebElement AgreedToPrivacyPolicyField;

        [FindsBy(How = How.Id, Using = "formSubmit")]
        private IWebElement SubmitButton;


        public GetAQuotePage(IWebDriver driver)
        {
            _driver = driver;
            PageFactory.InitElements(driver, this);
        }


        public void SubmitQuote(Customer customer)
        {
            NameField.Click();
            AddName(customer);
            AddCredentials(customer);
            EmailField.SendKeys(customer.Email);
            AgreedToPrivacyPolicyField.Click();
            SubmitButton.Click();
        }

        private void AddName(Customer customer)
        {
            FirstNameField.SendKeys(customer.FirstName);
            MiddleNameField.SendKeys(customer.MiddleName);
            LastNameField.SendKeys(customer.LastName);
            SaveField.Click();
        }

        private void AddCredentials(Customer customer)
        {
            UsernameField.SendKeys(customer.Username);
            PasswordField.SendKeys(customer.Password);
            ConfirmPasswordField.SendKeys(customer.ConfirmPassword);
        }
    }
}
