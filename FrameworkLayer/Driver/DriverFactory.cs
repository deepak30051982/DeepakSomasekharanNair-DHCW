using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using QuoteFormAutomation.Framework.Entities;
using QuoteFormAutomation.Framework.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoteFormAutomation.Framework.Driver
{
    public sealed class DriverFactory
    {
        private static IWebDriver _driver;
        private static readonly object lockObj = new object();

        public static IWebDriver GetDriver(FrameworkConfig frConfig, string browser = "chrome" )
        {
            if (_driver == null)
            {
                lock (lockObj)
                {
                    if (_driver == null)
                    {
                        var config = ConfigHelper.GetDriverConfig(frConfig);

                        _driver = CreateDriver(browser.ToLower(), config);

                        if (config.common.maximizeWindow)
                        {
                            _driver.Manage().Window.Maximize();
                        }
                        _driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(config.common.pageLoadTimeoutInSeconds);
                    }
                }
            }
            return _driver;
        }

        private static IWebDriver CreateDriver(string browser, DriverConfig config)
        {
            if (!config.drivers.ContainsKey(browser))
            {
                throw new Exception($" Passed browser is not configured in driver configuration. pLease check the configuration jason file");
            }

            var browserConfig = config.drivers[browser];

            switch (browser)
            {
                case "chrome":
                    return CreateChromeDriver(config.common, browserConfig);
                case "firefox":
                    return CreateFirefoxDriver(config.common, browserConfig);
                default:
                    throw new Exception($" Passed browser is not configured in driver factory. Please check driver factory class");
            }
        }

        private static IWebDriver CreateChromeDriver(CommonConfig commonConfig, BrowserConfig browserConfig)
        {
            var options = new ChromeOptions();

            if (commonConfig.headless)
            {
                options.AddArgument("--headless");
            }

            if (browserConfig.args != null)
            {
                foreach (var arg in browserConfig.args)
                {
                    options.AddArgument(arg);
                }
            }

            return new ChromeDriver(options);
        }

        private static IWebDriver CreateFirefoxDriver(CommonConfig commonConfig, BrowserConfig browserConfig)
        {
            var options = new FirefoxOptions();

            if (commonConfig.headless)
            {
                options.AddArgument("-headless");
            }

            if (browserConfig.args != null)
            {
                foreach (var arg in browserConfig.args)
                {
                    options.AddArgument(arg);
                }
            }

            return new FirefoxDriver(options);
        }

        public static void QuitDriver()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver = null;
            }
        }

        public static void QuitDriver(IWebDriver driver)
        {
            driver.Quit();
            driver = null;          
        }
    }
}
