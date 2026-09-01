using System;
using System.IO;
using Newtonsoft.Json;

namespace Scutum.Hmi
{
    /// <summary>
    /// 本地缓存：记住周转箱 / 包装箱上次选用的标签模板。
    /// </summary>
    public static class LabelTemplatePreferenceStore
    {
        private static readonly object SyncLock = new object();

        private static string FilePath =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Scutum.Hmi",
                "label-template-preference.json");

        public static int? GetLastContainerTemplateId() => Load().LastContainerTemplateId;

        public static int? GetLastPackageTemplateId() => Load().LastPackageTemplateId;

        public static int? GetLastFixedLabelTemplateId() => Load().LastFixedLabelTemplateId;

        public static void SetLastContainerTemplateId(int printTemplateId)
        {
            if (printTemplateId <= 0)
                return;

            lock (SyncLock)
            {
                var data = LoadUnlocked();
                if (data.LastContainerTemplateId == printTemplateId)
                    return;
                data.LastContainerTemplateId = printTemplateId;
                SaveUnlocked(data);
            }
        }

        public static void SetLastPackageTemplateId(int printTemplateId)
        {
            if (printTemplateId <= 0)
                return;

            lock (SyncLock)
            {
                var data = LoadUnlocked();
                if (data.LastPackageTemplateId == printTemplateId)
                    return;
                data.LastPackageTemplateId = printTemplateId;
                SaveUnlocked(data);
            }
        }

        public static void SetLastFixedLabelTemplateId(int printTemplateId)
        {
            if (printTemplateId <= 0)
                return;

            lock (SyncLock)
            {
                var data = LoadUnlocked();
                if (data.LastFixedLabelTemplateId == printTemplateId)
                    return;
                data.LastFixedLabelTemplateId = printTemplateId;
                SaveUnlocked(data);
            }
        }

        private static PreferenceData Load()
        {
            lock (SyncLock)
                return LoadUnlocked();
        }

        private static PreferenceData LoadUnlocked()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return new PreferenceData();

                return JsonConvert.DeserializeObject<PreferenceData>(File.ReadAllText(FilePath))
                       ?? new PreferenceData();
            }
            catch
            {
                return new PreferenceData();
            }
        }

        private static void SaveUnlocked(PreferenceData data)
        {
            var dir = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllText(FilePath, JsonConvert.SerializeObject(data, Formatting.Indented));
        }

        private sealed class PreferenceData
        {
            public int? LastContainerTemplateId { get; set; }
            public int? LastPackageTemplateId { get; set; }
            public int? LastFixedLabelTemplateId { get; set; }
        }
    }
}
