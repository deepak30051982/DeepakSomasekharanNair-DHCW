using Newtonsoft.Json;
using QuoteFormAutomation.Framework.Entities;
using QuoteFormAutomation.Framework.Helpers;
using QuoteFormAutomation.FrameworkLayer.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoteFormAutomation.Framework.Helpers
{
    public sealed class ConfigHelper
    {
        public static DriverConfig GetDriverConfig(FrameworkConfig frConfig)
        {
            var configFilePath = IOHelper.GetRoot() + frConfig.framework.driverPath;
            DriverConfig config;
            
            var json = IOHelper.GetFileContent(configFilePath);
            config = JasonHelper<DriverConfig>.ConvertJasonToObj(json);

            return config;
        }

        public static FrameworkConfig GetFrameworkConfig()
        {
            var configFilePath = IOHelper.GetRoot() + "/FrameworkLayer/Config/Framework.json";
            FrameworkConfig config;

            var json = IOHelper.GetFileContent(configFilePath);
            config = JasonHelper<FrameworkConfig>.ConvertJasonToObj(json);

            return config;
        }
    }
}