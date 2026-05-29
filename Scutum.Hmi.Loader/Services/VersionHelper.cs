using System;

namespace Scutum.Hmi.Loader.Services
{
    internal static class VersionHelper
    {
        public static Version ParseOrZero(string versionText)
        {
            if (string.IsNullOrWhiteSpace(versionText))
                return new Version(0, 0, 0, 0);

            versionText = versionText.Trim();
            if (Version.TryParse(versionText, out var version))
                return version;

            var parts = versionText.Split('.');
            if (parts.Length >= 2
                && int.TryParse(parts[0], out var major)
                && int.TryParse(parts[1], out var minor))
            {
                var build = parts.Length > 2 && int.TryParse(parts[2], out var b) ? b : 0;
                var revision = parts.Length > 3 && int.TryParse(parts[3], out var r) ? r : 0;
                return new Version(major, minor, build, revision);
            }

            return new Version(0, 0, 0, 0);
        }

        public static bool IsNewer(string remoteVersion, string localVersion) =>
            ParseOrZero(remoteVersion) > ParseOrZero(localVersion);

        public static bool IsBelowMinimum(string currentVersion, string minSupportedVersion)
        {
            if (string.IsNullOrWhiteSpace(minSupportedVersion))
                return false;
            return ParseOrZero(currentVersion) < ParseOrZero(minSupportedVersion);
        }
    }
}
