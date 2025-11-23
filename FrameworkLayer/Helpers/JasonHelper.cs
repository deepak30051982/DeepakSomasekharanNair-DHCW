using Newtonsoft.Json;
using QuoteFormAutomation.Framework.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoteFormAutomation.FrameworkLayer.Helpers
{
    public sealed class JasonHelper<T> where T : class
    {
        public static T ConvertJasonToObj(string json)
        {
            T config;         
            config = JsonConvert.DeserializeObject<T>(json);
            return config;
        }
    }
}
