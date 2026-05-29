using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Scutum.Hmi
{
    /// <summary>
    /// 标签模板本地存储（.repx），目录：%LocalAppData%\Scutum.Hmi\LabelTemplates
    /// </summary>
    public static class LabelTemplateStorage
    {
        public const string TemplateExtension = ".repx";

        public static string TemplatesDirectory =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Scutum.Hmi",
                "LabelTemplates");

        public static void EnsureDirectoryExists()
        {
            Directory.CreateDirectory(TemplatesDirectory);
        }

        public static IReadOnlyList<string> GetTemplateFiles()
        {
            EnsureDirectoryExists();
            return Directory
                .GetFiles(TemplatesDirectory, "*" + TemplateExtension, SearchOption.TopDirectoryOnly)
                .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public static string GetTemplatePath(string fileNameWithoutExtension)
        {
            EnsureDirectoryExists();
            var name = fileNameWithoutExtension;
            if (!name.EndsWith(TemplateExtension, StringComparison.OrdinalIgnoreCase))
                name += TemplateExtension;
            return Path.Combine(TemplatesDirectory, name);
        }

        public static bool TemplateExists(string filePath)
        {
            return !string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath);
        }
    }
}
