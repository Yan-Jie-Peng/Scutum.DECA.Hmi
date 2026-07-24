using System.Diagnostics;
using System.Reflection;

namespace Scutum.Hmi
{
    /// <summary>
    /// 当前程序版本（与 Loader 比对用的 FileVersion 一致）。
    /// </summary>
    public static class AppVersion
    {
        private static string _cached;

        public static string Current
        {
            get
            {
                if (_cached != null)
                    return _cached;

                try
                {
                    var path = Assembly.GetExecutingAssembly().Location;
                    if (!string.IsNullOrEmpty(path))
                    {
                        var fileVersion = FileVersionInfo.GetVersionInfo(path).FileVersion;
                        if (!string.IsNullOrWhiteSpace(fileVersion))
                        {
                            _cached = fileVersion.Trim();
                            return _cached;
                        }
                    }
                }
                catch
                {
                    // fall through
                }

                var asm = Assembly.GetExecutingAssembly().GetName().Version;
                _cached = asm == null ? "0.0.0.0" : asm.ToString();
                return _cached;
            }
        }

        public static string Display => "v" + Current;
    }
}
