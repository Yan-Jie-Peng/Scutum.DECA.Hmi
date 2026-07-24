using System;
using System.IO;

namespace Scutum.Hmi
{
    /// <summary>
    /// 标签模板本地路径（导出/临时缓存目录）。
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

        public static void EnsureDirectoryExists()
        {
            Directory.CreateDirectory(TemplatesDirectory);
            Directory.CreateDirectory(CloudTemplatesDirectory);
        }

        public static string GetCloudTemplatePath(int printTemplateId, string templateName)
        {
            EnsureDirectoryExists();
            var safeName = string.Join("_", templateName.Split(Path.GetInvalidFileNameChars()));
            return Path.Combine(CloudTemplatesDirectory, printTemplateId + "_" + safeName + TemplateExtension);
        }
    }
}
