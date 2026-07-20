using System;
using System.Configuration;

namespace Scutum.Hmi.Loader
{
    internal static class LoaderConfig
    {
        public static string UpdateServerBaseUrl =>
            NormalizeBaseUrl(GetSetting("UpdateServerBaseUrl", "http://192.168.76.113:10086/"));

        public static string ManifestRelativePath =>
            GetSetting("ManifestRelativePath", "hmi/latest.json").TrimStart('/');

        public static string MainExeRelativePath =>
            GetSetting("MainExeRelativePath", @"app\Scutum.Hmi.exe");

        public static Uri ManifestUri =>
            new Uri(new Uri(UpdateServerBaseUrl), ManifestRelativePath);

        public static int UpdateCheckTimeoutSeconds =>
            GetIntSetting("UpdateCheckTimeoutSeconds", 15);

        public static int DownloadTimeoutSeconds =>
            GetIntSetting("DownloadTimeoutSeconds", 600);

        private static string GetSetting(string key, string defaultValue)
        {
            var value = ConfigurationManager.AppSettings[key];
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value.Trim();
        }

        private static int GetIntSetting(string key, int defaultValue)
        {
            var text = ConfigurationManager.AppSettings[key];
            return int.TryParse(text, out var value) && value > 0 ? value : defaultValue;
        }

        private static string NormalizeBaseUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return "http://192.168.76.113:10086/";
            return url.EndsWith("/", StringComparison.Ordinal) ? url : url + "/";
        }
    }
}
