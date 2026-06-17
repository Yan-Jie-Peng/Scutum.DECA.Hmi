using System;
using System.Configuration;
using System.IO;

namespace Scutum.Hmi
{
    /// <summary>
    /// 应用配置读取；Debug 下优先使用 App.Development.config 覆盖 App.config。
    /// </summary>
    internal static class AppConfiguration
    {
        private static KeyValueConfigurationCollection _developmentSettings;

        public static bool IsDevelopment =>
            string.Equals(Get("Environment"), "Development", StringComparison.OrdinalIgnoreCase);

        public static void LoadDevelopmentSettings()
        {
#if DEBUG
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App.Development.config");
            if (!File.Exists(path))
                return;

            var map = new ExeConfigurationFileMap { ExeConfigFilename = path };
            var config = ConfigurationManager.OpenMappedExeConfiguration(map, ConfigurationUserLevel.None);
            _developmentSettings = config.AppSettings.Settings;
#endif
        }

        public static string Get(string key)
        {
            if (_developmentSettings != null && _developmentSettings[key] != null)
                return _developmentSettings[key].Value;

            return ConfigurationManager.AppSettings[key];
        }
    }
}
