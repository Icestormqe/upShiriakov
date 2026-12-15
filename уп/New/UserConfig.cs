
using System;
using System.Configuration;
using System.IO;

namespace FormsTZ
{
    public static class UserConfigs
    {
        private static string configPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"SportPit","user.config");

        private static Configuration OpenConfig()
        {
            string folder = Path.GetDirectoryName(configPath);

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            ExeConfigurationFileMap map = new ExeConfigurationFileMap();
            map.ExeConfigFilename = configPath;

            return ConfigurationManager.OpenMappedExeConfiguration(map, ConfigurationUserLevel.None);
        }

        public static string Get(string key)
        {
            Configuration config = OpenConfig();

            if (config.AppSettings.Settings[key] != null)
                return config.AppSettings.Settings[key].Value;

            return ConfigurationManager.AppSettings[key] ?? "";
        }

        public static void Set(string host, string database, string uid, string pwd)
        {
            Configuration config = OpenConfig();

            config.AppSettings.Settings.Remove("host");
            config.AppSettings.Settings.Remove("database");
            config.AppSettings.Settings.Remove("uid");
            config.AppSettings.Settings.Remove("pwd");

            config.AppSettings.Settings.Add("host", host);
            config.AppSettings.Settings.Add("database", database);
            config.AppSettings.Settings.Add("uid", uid);
            config.AppSettings.Settings.Add("pwd", pwd);

            config.Save(ConfigurationSaveMode.Modified);
        }
    }
}
