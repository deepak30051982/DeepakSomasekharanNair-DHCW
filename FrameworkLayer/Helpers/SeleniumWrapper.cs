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
        IJavaScriptExecutor js;

        public SeleniumWrapper(IWebDriver driver, int defaultWaitSeconds)
        {
            _driver = driver;
            _defaultWaitSeconds = defaultWaitSeconds;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(_defaultWaitSeconds));
            js = (IJavaScriptExecutor)_driver;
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

        public string GetText(By locator)
        {
            var element = _driver.FindElement(locator);
             
            string text  = element.Text;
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
                        text = (string)js.ExecuteScript("return arguments[0].value;", element);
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
                selected = (bool)js.ExecuteScript("return arguments[0].checked;", element);
            }

            return selected;
        }
    }
}
