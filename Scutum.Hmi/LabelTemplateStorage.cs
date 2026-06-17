using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    /// <summary>
    /// 标签模板本地存储
    /// </summary>
    public static class LabelTemplateStorage
    {
        public const string TemplateExtension = ".repx";

        public static string TemplatesDirectory =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Scutum.Hmi",
                "LabelTemplates");

        public static string CloudTemplatesDirectory =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Scutum.Hmi",
                "CloudTemplates");

        private static string ManifestPath =>
            Path.Combine(TemplatesDirectory, "manifest.json");

        public static void EnsureDirectoryExists()
        {
            Directory.CreateDirectory(TemplatesDirectory);
            Directory.CreateDirectory(CloudTemplatesDirectory);
        }

        public static IReadOnlyList<string> GetTemplateFiles()
        {
            EnsureDirectoryExists();
            var files = Directory
                .GetFiles(TemplatesDirectory, "*" + TemplateExtension, SearchOption.TopDirectoryOnly)
                .Concat(Directory.GetFiles(CloudTemplatesDirectory, "*" + TemplateExtension, SearchOption.TopDirectoryOnly))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase)
                .ToList();
            return files;
        }

        public static string GetTemplatePath(string fileNameWithoutExtension)
        {
            EnsureDirectoryExists();
            var name = fileNameWithoutExtension;
            if (!name.EndsWith(TemplateExtension, StringComparison.OrdinalIgnoreCase))
                name += TemplateExtension;
            return Path.Combine(TemplatesDirectory, name);
        }

        public static string GetCloudTemplatePath(int printTemplateId, string templateName)
        {
            EnsureDirectoryExists();
            var safeName = string.Join("_", templateName.Split(Path.GetInvalidFileNameChars()));
            return Path.Combine(CloudTemplatesDirectory, printTemplateId + "_" + safeName + TemplateExtension);
        }

        public static bool TemplateExists(string filePath)
        {
            return !string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath);
        }

        public static TemplateManifest LoadManifest()
        {
            EnsureDirectoryExists();
            if (!File.Exists(ManifestPath))
                return new TemplateManifest();
            try
            {
                return JsonConvert.DeserializeObject<TemplateManifest>(File.ReadAllText(ManifestPath))
                       ?? new TemplateManifest();
            }
            catch
            {
                return new TemplateManifest();
            }
        }

        public static void SaveManifest(TemplateManifest manifest)
        {
            EnsureDirectoryExists();
            File.WriteAllText(ManifestPath, JsonConvert.SerializeObject(manifest, Formatting.Indented));
        }
    }
}
