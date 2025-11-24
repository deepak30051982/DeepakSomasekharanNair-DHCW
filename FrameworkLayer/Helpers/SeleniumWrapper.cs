using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;


namespace QuoteFormAutomation.Framework.Helpers
{
    public class SeleniumWrapper
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private readonly int _defaultWaitSeconds;
        IJavaScriptExecutor _js;

        public SeleniumWrapper(IWebDriver driver, int defaultWaitSeconds)
        {
            _driver = driver;
            _defaultWaitSeconds = defaultWaitSeconds;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(_defaultWaitSeconds));
            _js = (IJavaScriptExecutor)_driver;
        }

        public void Navigate(string url)
        {
            _driver.Navigate().GoToUrl(url);
        }
        public void Click(By locator)
        {
            var element = _wait.Until(ExpectedConditions.ElementToBeClickable(locator));
            element.Click();
        }

        public void Type(By locator, string text)
        {
            var element = _wait.Until(ExpectedConditions.ElementIsVisible(locator));
            element.Clear();
            element.SendKeys(text);
        }

        public string GetValue(By locator)
        {
            return GetText(locator);
        }

        public Dictionary<string, string> ReadBoostrapTableCells(By locator, By rowLovc, By labelLoc, By valueLoc)
        {
            var outerdiv = _driver.FindElement(locator);
            IReadOnlyCollection<IWebElement> rows = outerdiv.FindElements(By.CssSelector("div[ng-repeat]"));
            Dictionary<string, string> contents = new Dictionary<string, string>();

            foreach (var row in rows)
            {
                string label = GetText(row.FindElement(labelLoc));
                string value = GetText(row.FindElement(valueLoc));

                contents.Add(label, value);
            }

            return contents;
        }

        public string GetText(By locator)
        {
            var element = _driver.FindElement(locator);
            return GetText(element);
        }
        public string GetText(IWebElement element)
        {
            string text = element.Text;
            if (String.IsNullOrEmpty(text))
            {
                text = element.GetAttribute("innerText");
                if (String.IsNullOrEmpty(text))
                {
                    text = element.GetAttribute("innerHTML");

                    if (String.IsNullOrEmpty(text))
                    {
                        text = element.GetAttribute("value");
                    }

                    if (String.IsNullOrEmpty(text))
                    {
                        text = (string)_js.ExecuteScript("return arguments[0].value;", element);
                    }
                }
            }
            return text ?? string.Empty;
        }

        public bool IsSelected(By locator)
        {
            var element = _driver.FindElement(locator);

            bool selected;
            try
            {
                selected = element.Selected;
            }
            catch
            {
                selected = (bool)_js.ExecuteScript("return arguments[0].checked;", element);
            }

            return selected;
        }
    }
}
