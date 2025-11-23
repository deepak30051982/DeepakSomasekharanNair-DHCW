using System;
using OpenQA.Selenium;
using QuoteFormAutomation.Pages;
using Reqnroll;

namespace QuoteFormAutomation.ProjectLayer.StepDefinitions
{
    [Binding]
    public class QuoteFormTestStepDefinitions
    {

        private readonly ScenarioContext _scenarioContext;
        private IWebDriver _driver;
        private GetAQuotePage quotePage;

        public QuoteFormTestStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            _driver = _scenarioContext.Get<IWebDriver>("WebDriver");
            quotePage = new GetAQuotePage(_driver);
        }

        [Given("the user is on the {string} page")]
        public void GivenTheUserIsOnThePage(string getaQuote)
        {
            quotePage.OpenUrl(getaQuote);
        }

        [Given("entered valid data into all required fields")]
        public void GivenEnteredValidDataIntoAllRequiredFields()
        {
            quotePage.EnterDetails(new Customer());
        }

        [When("the user clicks the Reset button")]
        public void WhenTheUserClicksTheResetButton()
        {
            quotePage.ResetPage();
        }

        [Then("all fields should be cleared and the form should return to its initial state")]
        public void ThenAllFieldsShouldBeClearedAndTheFormShouldReturnToItsInitialState()
        {
            Assert.Empty(quotePage.GetUsername());
            Assert.Empty(quotePage.GetEmail());
            Assert.Empty(quotePage.GetPassword());
            Assert.Empty(quotePage.GetConfirmPassword());
            Assert.False(quotePage.IsPolicyAgreed());
            Assert.Empty(quotePage.GetName());
        }

        [When("the user clicks the Refresh button")]
        public void WhenTheUserClicksTheRefreshButton()
        {
            quotePage.ResetPage();
        }

        [Then("the page should reload fully and any previously entered data is cleared")]
        public void ThenThePageShouldReloadFullyAndAnyPreviouslyEnteredDataIsCleared()
        {
            Assert.Empty(quotePage.GetUsername());
            Assert.Empty(quotePage.GetEmail());
            Assert.Empty(quotePage.GetPassword());
            Assert.Empty(quotePage.GetConfirmPassword());
            Assert.False(quotePage.IsPolicyAgreed());
            Assert.Empty(quotePage.GetName());
        }

        [Given("entered valid data into all required fields and accepted the Privacy Policy")]
        public void GivenEnteredValidDataIntoAllRequiredFieldsAndAcceptedThePrivacyPolicy()
        {
            quotePage.EnterDetails(new Customer());
            quotePage.AgreePolicy();
        }

        [When("the user clicks the Submit button")]
        public void WhenTheUserClicksTheSubmitButton()
        {
            quotePage.SubmitQuote();
        }

        [Then("the quote should be successfully submitted")]
        public void ThenTheQuoteShouldBeSuccessfullySubmitted()
        {
            
        }

        [Then("the system should display a Quote Number")]
        public void ThenTheSystemShouldDisplayAQuoteNumber()
        {
          
        }

        [Then("the Quote Number should be stored in a Notepad file")]
        public void ThenTheQuoteNumberShouldBeStoredInANotepadFile()
        {
            
        }

        [Given("not all mandatory fields are filled")]
        public void GivenNotAllMandatoryFieldsAreFilled()
        {
            quotePage.EnterDetails(new Customer(string.Empty));
            quotePage.AgreePolicy();
        }

        [Then("an error {string} should be displayed")]
        public void ThenAnErrorShouldBeDisplayed(string error)
        {
            Assert.Equal(error, quotePage.GetEmailError());
        }

        [Then("the quote should not be submitted")]
        public void ThenTheQuoteShouldNotBeSubmitted()
        {
      
        }

        [Given("entered valid data into all required fields except the Email field")]
        public void GivenEnteredValidDataIntoAllRequiredFieldsExceptTheEmailField()
        {
            quotePage.EnterDetails(new Customer("deepak12345"));
            quotePage.AgreePolicy();
        }
    }
}