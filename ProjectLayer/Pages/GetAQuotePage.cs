using OpenQA.Selenium;
using QuoteFormAutomation.Framework.Helpers;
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
        SeleniumWrapper _wrapper;

        private readonly By NameField = By.CssSelector("input[ng-model='formData.name']");
        private readonly By FirstNameField = By.CssSelector("input[ng-model='formData.firstName']");        
        private readonly By MiddleNameField = By.CssSelector("input[ng-model='formData.middleName']");
        private readonly By LastNameField = By.CssSelector("input[ng-model='formData.lastName']");
        private readonly By SaveField = By.XPath("//div[@aria-describedby='nameDialog']//button//span[text()='Save']");
        private readonly By UsernameField = By.CssSelector("input[ng-model='formData.username']");
        private readonly By EmailField = By.CssSelector("input[ng-model='formData.email']");
        private readonly By PasswordField = By.CssSelector("input[ng-model='formData.password']"); 
        private readonly By ConfirmPasswordField = By.CssSelector("input[ng-model='formData.confirmPassword']");
        private readonly By AgreedToPrivacyPolicyField = By.CssSelector("input[ng-model='formData.agreedToPrivacyPolicy']");
        private readonly By EmailErrorLabel = By.Id("email-error");
        private readonly By SubmitButton = By.Id("formSubmit");
        private readonly By RefreshButton = By.Id("formRefresh");
        private readonly By ResetButton = By.Id("formReset");

        public GetAQuotePage(IWebDriver driver)
        {
            _driver = driver;
            _wrapper = new SeleniumWrapper(_driver, 10);
        }

        public void OpenUrl(string url)
        {
            _wrapper.Navigate(url);
        }
        public void SubmitQuote()
        {            
            _wrapper.Click(SubmitButton);
        }

        public void RefreshPage()
        {
            _wrapper.Click(RefreshButton);
        }

        public void ResetPage()
        { 
            _wrapper.Click(ResetButton);
        }

        public void EnterDetails(Customer customer)
        {
            AddName(customer);
            AddCredentials(customer);
            _wrapper.Type(EmailField, customer.Email);
        }

        public void AgreePolicy()
        {            
            _wrapper.Click(AgreedToPrivacyPolicyField);
        }
        private void AddName(Customer customer)
        {
            _wrapper.Click(NameField);
            _wrapper.Type(FirstNameField, customer.FirstName);
            _wrapper.Type(MiddleNameField, customer.MiddleName);
            _wrapper.Type(LastNameField, customer.LastName);
            _wrapper.Click(SaveField);
        }
        private void AddCredentials(Customer customer)
        {
            _wrapper.Type(UsernameField, customer.Username);
            _wrapper.Type(PasswordField, customer.Password);        
            _wrapper.Type(ConfirmPasswordField, customer.ConfirmPassword);
        }


        public string GetName() => _wrapper.GetValue(NameField);
        public string GetUsername() => _wrapper.GetValue(UsernameField);
        public string GetPassword() => _wrapper.GetValue(PasswordField);
        public string GetConfirmPassword() => _wrapper.GetValue(ConfirmPasswordField);
        public string GetEmail() => _wrapper.GetValue(EmailField);
        public string GetEmailError() => _wrapper.GetValue(EmailErrorLabel);
        public bool IsPolicyAgreed() => _wrapper.IsSelected(AgreedToPrivacyPolicyField);
    }
}


