using Newtonsoft.Json;
using QuoteFormAutomation.Framework.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoteFormAutomation.Framework.Helpers
{
    public static class ConfigHelper
    {
        private static readonly string configFilePath = IOHelper.GetRoot() + "//Framework//Config//driverConfig.json";
        private static DriverConfig config;

        public static DriverConfig GetConfig()
        {
            if (config == null)
            {
                var json = File.ReadAllText(configFilePath);
                config = JsonConvert.DeserializeObject<DriverConfig>(json);
            }
            return config;
        }
    }
}
