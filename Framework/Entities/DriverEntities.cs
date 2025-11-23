using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoteFormAutomation.Framework.Entities
{
    public class DriverConfig
    {
        public CommonConfig common { get; set; }
        public Dictionary<string, BrowserConfig> drivers { get; set; }
    }

    public class CommonConfig
    {
        public bool headless { get; set; }
        public int explicitWaitInSeconds { get; set; }
        public bool maximizeWindow { get; set; }
        public int pageLoadTimeoutInSeconds { get; set; }
    }

    public class BrowserConfig
    {
        public List<string> args { get; set; }
        public string binaryPath { get; set; }
    }
}
