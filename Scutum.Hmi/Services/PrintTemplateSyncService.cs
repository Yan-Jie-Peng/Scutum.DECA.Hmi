using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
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
                var listResult = ApiClient.Post<QueryResult<PrintTemplateDto>>(
                    "api/Reporting/GetPrintTemplateList",
                    new QueryCondition(
                        new List<QueryFilter>
                        {
                            new QueryFilter
                            {
                                FieldName = "DataSourceName",
                                FieldValues = new List<string> { PrintTemplateCatalog.DataSourceWorkOrder },
                                Operator = QueryFilterOperator.Equals,
                            },
                        },
                        null,
                        new QueryPager { PageIndex = 1, PageSize = 100 }));

                if (!listResult.IsSuccess)
                    throw new InvalidOperationException(listResult.ExMsg ?? "获取模板列表失败");

                var templates = listResult.Data?.Collection ?? new List<PrintTemplateDto>();
                _cachedTemplates = templates;

                LabelTemplateStorage.EnsureDirectoryExists();
                var manifest = new TemplateManifest { Items = new List<TemplateManifestItem>() };

                foreach (var name in PrintTemplateCatalog.AllTemplateNames)
                {
                    var tpl = templates.FirstOrDefault(t =>
                        string.Equals(t.PrintTemplateName, name, StringComparison.OrdinalIgnoreCase));

                    if (tpl == null || tpl.PrintTemplateId <= 0)
                    {
                        progress?.Invoke("云端缺少模板：" + name);
                        continue;
                    }

                    progress?.Invoke("正在下载：" + name);
                    var detail = ApiClient.Get<PrintTemplateDto>(
                        "api/Reporting/GetPrintTemplateById?id=" + tpl.PrintTemplateId);

                    if (!detail.IsSuccess || detail.Data?.TemplateFile == null || detail.Data.TemplateFile.Length == 0)
                    {
                        progress?.Invoke("下载失败：" + name + " " + (detail.ExMsg ?? ""));
                        continue;
                    }

                    var path = LabelTemplateStorage.GetCloudTemplatePath(tpl.PrintTemplateId, name);
                    File.WriteAllBytes(path, detail.Data.TemplateFile);
                    manifest.Items.Add(new TemplateManifestItem
                    {
                        PrintTemplateId = tpl.PrintTemplateId,
                        PrintTemplateName = name,
                        LocalPath = path,
                        UploadDateTime = detail.Data.UploadDateTime,
                        FileMD5 = ComputeMd5(detail.Data.TemplateFile),
                    });
                }

                LabelTemplateStorage.SaveManifest(manifest);
            }
        }

        public static string GetLocalPath(string templateName)
        {
            var manifest = LabelTemplateStorage.LoadManifest();
            var item = manifest.Items?.FirstOrDefault(i =>
                string.Equals(i.PrintTemplateName, templateName, StringComparison.OrdinalIgnoreCase));
            if (item != null && File.Exists(item.LocalPath))
                return item.LocalPath;

            var tpl = _cachedTemplates.FirstOrDefault(t =>
                string.Equals(t.PrintTemplateName, templateName, StringComparison.OrdinalIgnoreCase));
            if (tpl != null)
            {
                var path = LabelTemplateStorage.GetCloudTemplatePath(tpl.PrintTemplateId, templateName);
                if (File.Exists(path))
                    return path;
            }

            var legacy = LabelTemplateStorage.GetTemplatePath(templateName);
            if (File.Exists(legacy))
                return legacy;

            throw new FileNotFoundException("找不到模板：" + templateName + "，请先同步云端模板。");
        }

        public static void UploadTemplate(string templateName, byte[] repxBytes)
        {
            var tpl = _cachedTemplates.FirstOrDefault(t =>
                string.Equals(t.PrintTemplateName, templateName, StringComparison.OrdinalIgnoreCase));

            if (tpl == null || tpl.PrintTemplateId <= 0)
                throw new InvalidOperationException("云端未注册模板：" + templateName);

            var result = ApiClient.PostBytes(
                "api/Reporting/UpdateReportTemplateFile?id=" + tpl.PrintTemplateId,
                repxBytes);

            if (!result.IsSuccess)
                throw new InvalidOperationException(result.ExMsg ?? "上传模板失败");
        }

        public static void EnsureCloudTemplatesSeeded()
        {
            var listResult = ApiClient.Post<QueryResult<PrintTemplateDto>>(
                "api/Reporting/GetPrintTemplateList",
                new QueryCondition(null, null, new QueryPager { PageIndex = 1, PageSize = 100 }));

            if (!listResult.IsSuccess)
                return;

            var existing = listResult.Data?.Collection ?? new List<PrintTemplateDto>();
            LabelReportHelper.SeedDefaultTemplatesIfEmpty();

            foreach (var name in PrintTemplateCatalog.AllTemplateNames)
            {
                if (existing.Any(t => string.Equals(t.PrintTemplateName, name, StringComparison.OrdinalIgnoreCase)))
                    continue;

                var localPath = LabelTemplateStorage.GetTemplatePath(name);
                if (!File.Exists(localPath))
                    continue;

                ApiClient.Post("api/Reporting/CreatePrintTemplate", new PrintTemplateDto
                {
                    PrintTemplateName = name,
                    DataSourceName = PrintTemplateCatalog.DataSourceWorkOrder,
                    Memo = "HMI seed",
                });

                listResult = ApiClient.Post<QueryResult<PrintTemplateDto>>(
                    "api/Reporting/GetPrintTemplateList",
                    new QueryCondition(
                        new List<QueryFilter>
                        {
                            new QueryFilter
                            {
                                FieldName = "PrintTemplateName",
                                FieldValues = new List<string> { name },
                                Operator = QueryFilterOperator.Equals,
                            },
                        },
                        null,
                        new QueryPager { PageIndex = 1, PageSize = 1 }));

                var created = listResult.Data?.Collection?.FirstOrDefault();
                if (created == null)
                    continue;

                var bytes = File.ReadAllBytes(localPath);
                ApiClient.PostBytes("api/Reporting/UpdateReportTemplateFile?id=" + created.PrintTemplateId, bytes);
            }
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
