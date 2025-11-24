using AventStack.ExtentReports;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using QuoteFormAutomation.Framework.Driver;
using QuoteFormAutomation.Framework.Entities;
using QuoteFormAutomation.Framework.Helpers;
using QuoteFormAutomation.Framework.Reporting;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoteFormAutomation.FrameworkLayer.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly ScenarioContext _scenarioContext;
        private IWebDriver _driver;
        private FrameworkConfig _config;

        public Hooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario]
        public void SetupWebDriver()
        {
            _config = ConfigHelper.GetFrameworkConfig();
            _driver = DriverFactory.GetDriver(_config, "firefox");
            _scenarioContext.Set(_driver, "WebDriver");
            _scenarioContext.Set(_config, "FrConfig");
        }


        [AfterScenario]
        public void TearDownWebDriver()
        {
            if (_scenarioContext.TryGetValue("WebDriver", out IWebDriver driver))
            {
                driver.Quit();
            }
        }         
    }
}
