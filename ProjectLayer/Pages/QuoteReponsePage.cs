using OpenQA.Selenium;
using QuoteFormAutomation.Framework.Entities;
using QuoteFormAutomation.Framework.Helpers;
using Reqnroll;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoteFormAutomation.Pages
{
    public class QuoteReponsePage
    {
        private readonly IWebDriver _driver;
        SeleniumWrapper _wrapper;


        private readonly By OuterDiv = By.CssSelector("#quotePageResult .form-container .row > div");
        private readonly By RowLoc = By.CssSelector("div[ng-repeat]");
        private readonly By LabelLoc = By.TagName("span");
        private readonly By ValueLoc = By.TagName("b");
        private readonly By ApplicationSubmitLoc = By.CssSelector("#quotePageResult fieldset > legend.applicationResult");

        public QuoteReponsePage(IWebDriver driver)
        {
            _driver = driver;
            _wrapper = new SeleniumWrapper(_driver, 10);
        }

        public void WriteResponseToFile(FrameworkConfig _config)
        {
            Dictionary<string, string> contents = _wrapper.ReadBoostrapTableCells(OuterDiv, RowLoc, LabelLoc, ValueLoc);

            IOHelper.WriteToFile($"---------", _config);
            IOHelper.WriteToFile($"{DateTime.Now.ToLocalTime}", _config);
            IOHelper.WriteToFile($"---------", _config);

            foreach (var kvp in contents)
            {
                IOHelper.WriteToFile($"{kvp.Key} : {kvp.Value}", _config);
            }
        }

        public string GetApplicationSubmissionResult() => _wrapper.GetText(ApplicationSubmitLoc);

    }
}
