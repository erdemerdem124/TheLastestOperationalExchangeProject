using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMS.Common.Utilities.Utility
{
    public static class ConfigurationHelper
    {
        private static IConfigurationRoot _configuration = null;
        
        public static IConfigurationRoot Configuration {
            get {

                if( _configuration == null)
                {
                    //LoggingUtility.ConsoleLog(Directory.GetCurrentDirectory());
                   _configuration = new ConfigurationBuilder()
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", true)
                        .Build();
                }
                return _configuration;
            
            } 
        }

        public static IConfigurationRoot GetConfiguration(string jsonFullPath)
        {
            var configurationBuilder = new ConfigurationBuilder();
            configurationBuilder.AddJsonFile(jsonFullPath, false);

            var root = configurationBuilder.Build();

            return root;
        }

        public static string GetConfigurationValue(string sectionName)
        {
            return ConfigurationHelper.Configuration.GetSection(sectionName).Value;
        }
        
        //public static T GetConfigurationValue<T>(string sectionName)
        //{
        //    return ConfigurationHelper.Configuration.GetValue<T>(sectionName);
        //}
        
        public static Dictionary<string,string> GetConfigurationSet(string sectionName)
        {
            return ConfigurationHelper.Configuration.GetSection(sectionName).GetChildren()
                  .ToDictionary(x => x.Key, x => x.Value);
        }

    }
}
