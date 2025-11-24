using OpenQA.Selenium.DevTools.V140.Accessibility;
using QuoteFormAutomation.Framework.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoteFormAutomation.Framework.Helpers
{
    public sealed class IOHelper
    {
        public static string GetRoot()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            DirectoryInfo dir = new DirectoryInfo(baseDir);
            return dir.Parent.Parent.Parent.FullName;
        }

        public static string GetFileContent(string path)
        {
            return File.ReadAllText(path);
        }

        public static void WriteToFile(string content, FrameworkConfig config)
        {
            string filePath = GetRoot() + Path.DirectorySeparatorChar + config.framework.reportPath + Path.DirectorySeparatorChar + "TestResult.txt";

            using (StreamWriter writer = new StreamWriter(filePath, append: true))
            {
                writer.WriteLine(content);
            }
        }
    }
}




    
