using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoteFormAutomation.Framework.Entities
{
    public class FrameworkConfig
    {
        public Framework framework { get; set; }
    }

    public class Framework
    {
        public string driverPath { get; set; }
        public string reportPath { get; set; }
        public string screenshotPath { get; set; }
    }
}
