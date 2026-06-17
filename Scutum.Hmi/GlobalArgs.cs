using DevExpress.Utils.Extensions;
using System;
using System.Configuration;
using System.Linq;

namespace Scutum.Hmi
{
    internal class GlobalArgs
    {
        public static string Host
        {
            get
            {
                return ConfigurationManager.AppSettings["Host"];
            }
            set { SetToCfg("Host", value); }
        }

        public static string Token
        {
            get
            {
                return ConfigurationManager.AppSettings["Token"];
            }
            set { SetToCfg("Token", value); }
        }

        public static string UserID
        {
            get { return ConfigurationManager.AppSettings["UserID"]; }
            set { SetToCfg("UserID", value); UserId = value; }
        }

        public static string UserId
        {
            get { return ConfigurationManager.AppSettings["UserId"] ?? ConfigurationManager.AppSettings["UserID"]; }
            set { SetToCfg("UserId", value); SetToCfg("UserID", value); }
        }

        public static DateTime TokenExpireAt
        {
            get
            {
                var s = ConfigurationManager.AppSettings["TokenExpireAt"];
                if (DateTime.TryParse(s, out var dt))
                    return dt;
                return DateTime.MinValue;
            }
            set { SetToCfg("TokenExpireAt", value.ToString("O")); }
        }

        public static string UserCode
        {
            get
            {
                return ConfigurationManager.AppSettings["UserCode"];
            }
            set { SetToCfg("UserCode", value); }
        }

        public static string UserName
        {
            get
            {
                return ConfigurationManager.AppSettings["UserName"];
            }
            set 
            {
                SetToCfg("UserName", value);
            }
        }
        private static DateTime _LoginDateTime = DateTime.Now;
        public static DateTime LoginDateTime
        {
            get { return _LoginDateTime; }
            set { _LoginDateTime = value; }
        }

        public static string WorkCenterID
        {
            get
            {
                return ConfigurationManager.AppSettings["WorkCenterID"];
            }
            set 
            {
                SetToCfg("WorkCenterID", value);
            }
        }

        public static string WorkCenterName
        {
            get
            {
                return ConfigurationManager.AppSettings["WorkCenterName"];
            }
            set 
            {
                SetToCfg("WorkCenterName", value);
            }
        }

        private static void SetToCfg(string key,string value)
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            var settings = config.AppSettings.Settings;
            if (settings.AllKeys.Contains(key) == false)
                settings.Add(key, value);
            else
                settings[key].Value = value;
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

    }
}
