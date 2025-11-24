using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using QuoteFormAutomation.Framework.Entities;
using QuoteFormAutomation.Framework.Helpers;

namespace QuoteFormAutomation.Framework.Reporting
{
    public class ExtentReportManager
    {
        private static ExtentReports _extent;
        private static ExtentHtmlReporter _htmlReporter;

        public static ExtentReports GetReporter(FrameworkConfig _config)
        {
            string repoTime = DateTime.Now.ToString("yyyyMMdd");


            if (_extent == null)
            {
                string reportPath = IOHelper.GetRoot() + _config.framework.reportPath + "/" + "Extent_" + repoTime + ".html";
            
                _htmlReporter = new ExtentHtmlReporter(reportPath);
                _htmlReporter.LoadConfig(IOHelper.GetRoot() + "/extent-config.xml");
                _extent = new ExtentReports();
                _extent.AttachReporter(_htmlReporter);
            }
            return _extent;
        }

    }
}
