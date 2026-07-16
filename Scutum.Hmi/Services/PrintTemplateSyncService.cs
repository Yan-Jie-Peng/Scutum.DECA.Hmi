using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Scutum.Hmi.Api;

namespace Scutum.Hmi.Services
{
    public static class PrintTemplateSyncService
    {
        private static readonly object SyncLock = new object();
        private static List<PrintTemplateDto> _cachedTemplates = new List<PrintTemplateDto>();

        public static IReadOnlyList<PrintTemplateDto> CachedTemplates => _cachedTemplates;

        public static void SyncAll(Action<string> progress = null)
        {
            lock (SyncLock)
            {
                progress?.Invoke("正在获取模板列表…");
                var listResult = PrintTemplateService.Search(pageSize: 200);
                var templates = listResult.Collection ?? new List<PrintTemplateDto>();
                _cachedTemplates = templates;

                LabelTemplateStorage.EnsureDirectoryExists();
                var manifest = new TemplateManifest { Items = new List<TemplateManifestItem>() };

                foreach (var tpl in templates)
                {
                    if (tpl == null || tpl.PrintTemplateId <= 0)
                        continue;

                    progress?.Invoke("正在下载：" + tpl.PrintTemplateName);
                    PrintTemplateDto detail;
                    try
                    {
                        detail = PrintTemplateService.GetById(tpl.PrintTemplateId);
                    }
                    catch (Exception ex)
                    {
                        progress?.Invoke("下载失败：" + tpl.PrintTemplateName + " " + ex.Message);
                        continue;
                    }

                    if (detail?.TemplateFile == null || detail.TemplateFile.Length == 0)
                    {
                        progress?.Invoke("暂无模板文件：" + tpl.PrintTemplateName);
                        continue;
                    }

                    var path = LabelTemplateStorage.GetCloudTemplatePath(tpl.PrintTemplateId, tpl.PrintTemplateName);
                    File.WriteAllBytes(path, detail.TemplateFile);
                    manifest.Items.Add(new TemplateManifestItem
                    {
                        PrintTemplateId = tpl.PrintTemplateId,
                        PrintTemplateName = tpl.PrintTemplateName,
                        LocalPath = path,
                        UploadDateTime = detail.UploadDateTime,
                        FileMD5 = ComputeMd5(detail.TemplateFile),
                    });
                }

                LabelTemplateStorage.SaveManifest(manifest);
            }
        }

        public static string GetLocalPath(string templateName)
        {
            var manifest = LabelTemplateStorage.LoadManifest();
            var item = manifest.Items?.Find(i =>
                string.Equals(i.PrintTemplateName, templateName, StringComparison.OrdinalIgnoreCase));
            if (item != null && File.Exists(item.LocalPath))
                return item.LocalPath;

            var tpl = _cachedTemplates.Find(t =>
                string.Equals(t.PrintTemplateName, templateName, StringComparison.OrdinalIgnoreCase));
            if (tpl != null)
            {
                var path = LabelTemplateStorage.GetCloudTemplatePath(tpl.PrintTemplateId, templateName);
                if (File.Exists(path))
                    return path;

                // 缓存未命中时尝试即时下载
                try
                {
                    var detail = PrintTemplateService.GetById(tpl.PrintTemplateId);
                    if (detail?.TemplateFile != null && detail.TemplateFile.Length > 0)
                    {
                        File.WriteAllBytes(path, detail.TemplateFile);
                        return path;
                    }
                }
                catch
                {
                    // fall through
                }
            }

            var legacy = LabelTemplateStorage.GetTemplatePath(templateName);
            if (File.Exists(legacy))
                return legacy;

            throw new FileNotFoundException("找不到模板：" + templateName + "，请先在打印模板中设计并保存。");
        }

        public static void EnsureCached(string templateName)
        {
            if (_cachedTemplates.Exists(t =>
                    string.Equals(t.PrintTemplateName, templateName, StringComparison.OrdinalIgnoreCase)))
                return;

            try
            {
                var list = PrintTemplateService.Search(printTemplateName: templateName, pageSize: 20);
                foreach (var t in list.Collection ?? new List<PrintTemplateDto>())
                {
                    if (!_cachedTemplates.Exists(x => x.PrintTemplateId == t.PrintTemplateId))
                        _cachedTemplates.Add(t);
                }
            }
            catch
            {
                // ignore
            }
        }

        public static void UploadTemplate(string templateName, byte[] repxBytes)
        {
            EnsureCached(templateName);
            var tpl = _cachedTemplates.Find(t =>
                string.Equals(t.PrintTemplateName, templateName, StringComparison.OrdinalIgnoreCase));
            if (tpl == null || tpl.PrintTemplateId <= 0)
                throw new InvalidOperationException("云端未注册模板：" + templateName);

            PrintTemplateService.SaveTemplateFile(tpl.PrintTemplateId, repxBytes);
        }

        private static string ComputeMd5(byte[] data)
        {
            using (var md5 = MD5.Create())
            {
                return BitConverter.ToString(md5.ComputeHash(data)).Replace("-", "");
            }
        }
    }

    public class TemplateManifest
    {
        public List<TemplateManifestItem> Items { get; set; } = new List<TemplateManifestItem>();
    }

    public class TemplateManifestItem
    {
        public int PrintTemplateId { get; set; }
        public string PrintTemplateName { get; set; }
        public string LocalPath { get; set; }
        public DateTime? UploadDateTime { get; set; }
        public string FileMD5 { get; set; }
    }
}
