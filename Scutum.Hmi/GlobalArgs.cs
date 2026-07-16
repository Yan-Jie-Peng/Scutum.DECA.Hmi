using System;
using System.Configuration;
using System.Linq;

namespace Scutum.Hmi
{
    internal class GlobalArgs
    {
        // Debug 下 App.Development.config 会覆盖 App.config；会话字段以内存为准，避免空值盖住登录结果
        private static string _token;
        private static string _userId;
        private static string _userCode;
        private static string _userName;

        public static string Host
        {
            get
            {
                return AppConfiguration.Get("Host");
            }
            set { SetToCfg("Host", value); }
        }

        public static string Token
        {
            get
            {
                return !string.IsNullOrEmpty(_token) ? _token : AppConfiguration.Get("Token");
            }
            set
            {
                _token = value ?? "";
                SetToCfg("Token", _token);
            }
        }

        public static string UserID
        {
            get { return UserId; }
            set { UserId = value; }
        }

        public static string UserId
        {
            get
            {
                if (!string.IsNullOrEmpty(_userId))
                    return _userId;
                return FirstNonEmpty(AppConfiguration.Get("UserId"), AppConfiguration.Get("UserID"));
            }
            set
            {
                _userId = value ?? "";
                SetToCfg("UserId", _userId);
                SetToCfg("UserID", _userId);
            }
        }

        public static DateTime TokenExpireAt
        {
            get
            {
                var s = AppConfiguration.Get("TokenExpireAt");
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
                return !string.IsNullOrEmpty(_userCode) ? _userCode : AppConfiguration.Get("UserCode");
            }
            set
            {
                _userCode = value ?? "";
                SetToCfg("UserCode", _userCode);
            }
        }

        public static string UserName
        {
            get
            {
                return !string.IsNullOrEmpty(_userName) ? _userName : AppConfiguration.Get("UserName");
            }
            set
            {
                _userName = value ?? "";
                SetToCfg("UserName", _userName);
            }
        }

        private static DateTime _LoginDateTime = DateTime.Now;
        public static DateTime LoginDateTime
        {
            get { return _LoginDateTime; }
            set { _LoginDateTime = value; }
        }

        /// <summary>退出程序时清除登录会话，下次需重新输入账号密码。</summary>
        public static void ClearSession()
        {
            _token = "";
            _userId = "";
            _userCode = "";
            _userName = "";
            SetToCfg("Token", "");
            SetToCfg("UserId", "");
            SetToCfg("UserID", "");
            SetToCfg("UserCode", "");
            SetToCfg("UserName", "");
            SetToCfg("TokenExpireAt", "");
        }

        private static string FirstNonEmpty(params string[] values)
        {
            foreach (var v in values)
            {
                if (!string.IsNullOrWhiteSpace(v))
                    return v;
            }
            return "";
        }

        private static void SetToCfg(string key, string value)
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
