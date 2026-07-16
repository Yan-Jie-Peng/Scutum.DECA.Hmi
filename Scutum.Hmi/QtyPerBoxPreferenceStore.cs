using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace Scutum.Hmi
{
    /// <summary>
    /// 本地缓存：按产品编码记住每箱数量。
    /// </summary>
    public static class QtyPerBoxPreferenceStore
    {
        private static readonly object SyncLock = new object();

        private static string FilePath =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Scutum.Hmi",
                "qty-per-box-preference.json");

        public static bool TryGet(string productCode, out decimal qtyPerBox)
        {
            qtyPerBox = 0;
            var key = NormalizeKey(productCode);
            if (key == null)
                return false;

            lock (SyncLock)
            {
                var map = LoadUnlocked();
                return map.TryGetValue(key, out qtyPerBox);
            }
        }

        public static void Set(string productCode, decimal qtyPerBox)
        {
            var key = NormalizeKey(productCode);
            if (key == null)
                return;

            lock (SyncLock)
            {
                var map = LoadUnlocked();
                if (map.TryGetValue(key, out var existing) && existing == qtyPerBox)
                    return;

                map[key] = qtyPerBox;
                SaveUnlocked(map);
            }
        }

        public static void SetFromText(string productCode, string qtyPerBoxText)
        {
            if (!decimal.TryParse(qtyPerBoxText?.Trim(), out var qtyPerBox))
                return;
            Set(productCode, qtyPerBox);
        }

        private static string NormalizeKey(string productCode)
        {
            if (string.IsNullOrWhiteSpace(productCode))
                return null;
            return productCode.Trim();
        }

        private static Dictionary<string, decimal> LoadUnlocked()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

                var map = JsonConvert.DeserializeObject<Dictionary<string, decimal>>(File.ReadAllText(FilePath));
                if (map == null || map.Count == 0)
                    return new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

                return new Dictionary<string, decimal>(map, StringComparer.OrdinalIgnoreCase);
            }
            catch
            {
                return new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            }
        }

        private static void SaveUnlocked(Dictionary<string, decimal> map)
        {
            var dir = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllText(FilePath, JsonConvert.SerializeObject(map, Formatting.Indented));
        }
    }
}
