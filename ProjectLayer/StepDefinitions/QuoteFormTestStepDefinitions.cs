using System;
using OpenQA.Selenium;
using QuoteFormAutomation.Framework.Entities;
using QuoteFormAutomation.Framework.Helpers;
using QuoteFormAutomation.Pages;
using Reqnroll;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace QuoteFormAutomation.ProjectLayer.StepDefinitions
{
    [Binding]
    public class QuoteFormTestStepDefinitions
    {

        private readonly ScenarioContext _scenarioContext;
        private IWebDriver _driver;
        private GetAQuotePage _quotePage;
        private FrameworkConfig _config;
        private QuoteReponsePage _responsePage;

        public QuoteFormTestStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            _driver = _scenarioContext.Get<IWebDriver>("WebDriver");
            _quotePage = new GetAQuotePage(_driver);
            _responsePage = new QuoteReponsePage(_driver);
            _config = _scenarioContext.Get<FrameworkConfig>("FrConfig");
        }

        [Given("the user is on the {string} page")]
        public void GivenTheUserIsOnThePage(string getaQuote)
        {
            _quotePage.OpenUrl(getaQuote);
        }

        [Given("entered valid data into all required fields")]
        public void GivenEnteredValidDataIntoAllRequiredFields()
        {
            _quotePage.EnterDetails(new Customer());
        }

        [When("the user clicks the Reset button")]
        public void WhenTheUserClicksTheResetButton()
        {
            _quotePage.ResetPage();
        }

        [Then("all fields should be cleared and the form should return to its initial state")]
        public void ThenAllFieldsShouldBeClearedAndTheFormShouldReturnToItsInitialState()
        {
            Assert.Empty(_quotePage.GetUsername());
            Assert.Empty(_quotePage.GetEmail());
            Assert.Empty(_quotePage.GetPassword());
            Assert.Empty(_quotePage.GetConfirmPassword());
            Assert.False(_quotePage.IsPolicyAgreed());
            Assert.Empty(_quotePage.GetName());
        }

        [When("the user clicks the Refresh button")]
        public void WhenTheUserClicksTheRefreshButton()
        {
            _quotePage.RefreshPage();
        }

        [Then("the page should reload fully and any previously entered data is cleared")]
        public void ThenThePageShouldReloadFullyAndAnyPreviouslyEnteredDataIsCleared()
        {
            Assert.Empty(_quotePage.GetUsername());
            Assert.Empty(_quotePage.GetEmail());
            Assert.Empty(_quotePage.GetPassword());
            Assert.Empty(_quotePage.GetConfirmPassword());
            Assert.False(_quotePage.IsPolicyAgreed());
            Assert.Empty(_quotePage.GetName());
        }

        [Given("entered valid data into all required fields and accepted the Privacy Policy")]
        public void GivenEnteredValidDataIntoAllRequiredFieldsAndAcceptedThePrivacyPolicy()
        {
            _quotePage.EnterDetails(new Customer());
            _quotePage.AgreePolicy();
        }

        [When("the user clicks the Submit button")]
        public void WhenTheUserClicksTheSubmitButton()
        {
            _quotePage.SubmitQuote();
        }

        [Then("the quote should be successfully submitted")]
        public void ThenTheQuoteShouldBeSuccessfullySubmitted()
        {
            Assert.Equal("Submitted Application", _responsePage.GetApplicationSubmissionResult());
        }

        [Then("the system should display a Quote Number")]
        public void ThenTheSystemShouldDisplayAQuoteNumber()
        {
          //Not applicable
        }

        [Then("the Quote Number should be stored in a Notepad file")]
        public void ThenTheQuoteNumberShouldBeStoredInANotepadFile()
        {
            _responsePage.WriteResponseToFile(_config);

        }

        [Given("not all mandatory fields are filled")]
        public void GivenNotAllMandatoryFieldsAreFilled()
        {
            _quotePage.EnterDetails(new Customer(string.Empty));
            _quotePage.AgreePolicy();
        }

        [Then("an error {string} should be displayed")]
        public void ThenAnErrorShouldBeDisplayed(string error)
        {
            Assert.Equal(error, _quotePage.GetEmailError());
        }

        [Then("the quote should not be submitted")]
        public void ThenTheQuoteShouldNotBeSubmitted()
        {
      
        }

        [Given("entered valid data into all required fields except the Email field")]
        public void GivenEnteredValidDataIntoAllRequiredFieldsExceptTheEmailField()
        {
            _quotePage.EnterDetails(new Customer("deepak12345"));
            _quotePage.AgreePolicy();
        }
    }
}