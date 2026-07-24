using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using DevExpress.XtraReports.UI;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    /// <summary>
    /// 标签报表创建、加载与保存。
    /// </summary>
    public static class LabelReportHelper
    {
        public const int DefaultPageWidthTenthsMm = 1000;
        public const int DefaultPageHeightTenthsMm = 600;

        /// <summary>
        /// .repx 会把 ObjectDataSource 的 typeof(...) 编译进布局，并写入设计时绝对路径的程序集引用。
        /// 加载前：1) 改写本地程序集引用到当前运行目录；2) 迁移已更名的旧数据类型。
        /// </summary>
        private static readonly Regex LocalAssemblyReferencePath = new Regex(
            @"Reference Path=""(?<path>[^""]*[\\/])(?<name>Scutum\.Hmi\.exe|Newtonsoft\.Json\.dll)""",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex LocalAssemblyLocation = new Regex(
            @"<AssemblyLocation>(?<path>[^<]*[\\/])(?<name>Scutum\.Hmi\.exe)</AssemblyLocation>",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>历史 .repx 中的数据类型 → 当前类型（重构 Dtos→Api 后）。</summary>
        private static readonly string[][] ObsoleteTypeNameMap =
        {
            new[] { "Scutum.Hmi.Dtos.WorkOrder", "Scutum.Hmi.Api.WorkOrderDto" },
            new[] { "Scutum.Hmi.Dtos.ManufacturingOrder", "Scutum.Hmi.Api.MfgOrderDto" },
        };

        public static void LoadLayoutSafe(XtraReport report, byte[] repxBytes)
        {
            if (report == null)
                throw new ArgumentNullException(nameof(report));
            if (repxBytes == null || repxBytes.Length == 0)
                throw new ArgumentException("模板文件为空。", nameof(repxBytes));

            var normalized = NormalizeRepxAssemblyReferences(repxBytes);
            using (var ms = new MemoryStream(normalized))
                report.LoadLayout(ms);
        }

        public static void LoadLayoutSafe(XtraReport report, string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("模板路径不能为空。", nameof(filePath));
            if (!File.Exists(filePath))
                throw new FileNotFoundException("找不到标签模板文件。", filePath);

            LoadLayoutSafe(report, File.ReadAllBytes(filePath));
        }

        public static byte[] NormalizeRepxAssemblyReferences(byte[] repxBytes)
        {
            if (repxBytes == null || repxBytes.Length == 0)
                return repxBytes;

            if (!LooksLikeTextRepx(repxBytes))
                return repxBytes;

            var text = Encoding.UTF8.GetString(repxBytes);
            var patched = text;

            foreach (var pair in ObsoleteTypeNameMap)
            {
                if (patched.IndexOf(pair[0], StringComparison.Ordinal) >= 0)
                    patched = patched.Replace(pair[0], pair[1]);
            }

            if (patched.IndexOf("Reference Path=", StringComparison.OrdinalIgnoreCase) >= 0
                || patched.IndexOf("<AssemblyLocation>", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                var baseDir = Path.GetDirectoryName(typeof(LabelReportHelper).Assembly.Location)
                              ?? AppDomain.CurrentDomain.BaseDirectory;
                baseDir = baseDir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

                patched = LocalAssemblyReferencePath.Replace(patched, m =>
                {
                    var fullPath = Path.Combine(baseDir, m.Groups["name"].Value);
                    return "Reference Path=\"" + fullPath + "\"";
                });

                patched = LocalAssemblyLocation.Replace(patched, m =>
                {
                    var fullPath = Path.Combine(baseDir, m.Groups["name"].Value);
                    return "<AssemblyLocation>" + fullPath + "</AssemblyLocation>";
                });
            }

            if (string.Equals(patched, text, StringComparison.Ordinal))
                return repxBytes;

            return Encoding.UTF8.GetBytes(patched);
        }

        private static bool LooksLikeTextRepx(byte[] bytes)
        {
            var len = Math.Min(bytes.Length, 64);
            var head = Encoding.UTF8.GetString(bytes, 0, len).TrimStart('\uFEFF', ' ', '\t', '\r', '\n');
            return head.StartsWith("///", StringComparison.Ordinal)
                   || head.StartsWith("<?xml", StringComparison.OrdinalIgnoreCase)
                   || head.StartsWith("<", StringComparison.Ordinal);
        }

        public static XtraReport CreateNewReport(string dataSourceName = null)
        {
            var report = new XtraReport
            {
                ReportUnit = ReportUnit.TenthsOfAMillimeter,
                PageWidth = DefaultPageWidthTenthsMm,
                PageHeight = DefaultPageHeightTenthsMm,
                Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
            };
            BindDesignTimeDataSource(report, dataSourceName);
            return report;
        }

        public static void BindDesignTimeDataSource(XtraReport report, string dataSourceName = null)
        {
            if (report == null)
                throw new ArgumentNullException(nameof(report));

            if (IsMfgOrderDataSource(dataSourceName))
                report.DataSource = CreateMfgOrderSampleData();
            else
                report.DataSource = CreateWorkOrderSampleData();

            report.DataMember = string.Empty;
        }

        public static bool IsMfgOrderDataSource(string dataSourceName)
        {
            return string.Equals(dataSourceName, PrintTemplateCatalog.DataSourceMfgOrder, StringComparison.OrdinalIgnoreCase)
                   || string.Equals(dataSourceName, nameof(MfgOrderDto), StringComparison.OrdinalIgnoreCase);
        }

        public static IList<WorkOrderDto> CreateWorkOrderSampleData()
        {
            return new List<WorkOrderDto>
            {
                new WorkOrderDto
                {
                    WorkOrderDate = DateTime.Today,
                    WorkOrderNo = "WO-SAMPLE-001",
                    MfgOrderNo = "MO-SAMPLE-001",
                    ProductCode = "P-SAMPLE",
                    ProductName = "示例产品",
                    ProductModelNo = "MODEL-SAMPLE",
                    Qty = 100,
                    CpltQty = 0,
                    CurrentUserName = "当前用户",
                    CavityQty = 2,
                    Memo = "备注示例",
                    OpUserName = "操作员",
                }
            };
        }

        public static IList<MfgOrderDto> CreateMfgOrderSampleData()
        {
            return new List<MfgOrderDto>
            {
                new MfgOrderDto
                {
                    MfgOrderDate = DateTime.Today,
                    ProdOrderNo = "SO-SAMPLE-001",
                    MfgOrderNo = "MO-SAMPLE-001",
                    ProductCode = "P-SAMPLE",
                    ProductName = "示例产品",
                    ProductModelNo = "MODEL-SAMPLE",
                    Qty = 100,
                    CpltQty = 0,
                    CurrentUserName = "当前用户",
                    Memo = "备注示例",
                }
            };
        }

        /// <summary>兼容旧调用，默认 WorkOrder 示例数据。</summary>
        public static IList<WorkOrderDto> CreateDesignSampleData() => CreateWorkOrderSampleData();

        public static void BindDesignTimeDataSource(XtraReport report) =>
            BindDesignTimeDataSource(report, PrintTemplateCatalog.DataSourceWorkOrder);

        public static XtraReport LoadFromFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("模板路径不能为空。", nameof(filePath));
            if (!File.Exists(filePath))
                throw new FileNotFoundException("找不到标签模板文件。", filePath);

            var report = new XtraReport();
            LoadLayoutSafe(report, filePath);
            BindDesignTimeDataSource(report);
            return report;
        }

        public static void SaveToFile(XtraReport report, string filePath)
        {
            if (report == null)
                throw new ArgumentNullException(nameof(report));
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("保存路径不能为空。", nameof(filePath));

            LabelTemplateStorage.EnsureDirectoryExists();
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            report.SaveLayout(filePath);
        }

        public static void SeedDefaultTemplatesIfEmpty()
        {
            LabelTemplateStorage.EnsureDirectoryExists();
            if (LabelTemplateStorage.GetTemplateFiles().Count > 0)
                return;

            ExportTemplate(new RptStandardContainer(), PrintTemplateCatalog.StandardPack, PrintTemplateCatalog.DataSourceMfgOrder);
            ExportTemplate(new RptDuplexContainer(), PrintTemplateCatalog.DuplexContainer, PrintTemplateCatalog.DataSourceWorkOrder);
            ExportTemplate(new RptSimpleContainer(), PrintTemplateCatalog.SimpleContainer, PrintTemplateCatalog.DataSourceWorkOrder);
            ExportTemplate(new RptMwContainer(), PrintTemplateCatalog.MwPack, PrintTemplateCatalog.DataSourceMfgOrder);
            ExportTemplate(new RptSimpleOldContainer(), PrintTemplateCatalog.SimpleOldContainer, PrintTemplateCatalog.DataSourceWorkOrder);
            ExportTemplate(new RptSimple2Container(), PrintTemplateCatalog.Simple2Container, PrintTemplateCatalog.DataSourceWorkOrder);
        }

        private static void ExportTemplate(XtraReport source, string name, string dataSourceName = null)
        {
            var path = LabelTemplateStorage.GetTemplatePath(name);
            if (File.Exists(path))
                return;

            BindDesignTimeDataSource(source, dataSourceName);
            source.SaveLayout(path);
        }

        public static XtraReport LoadForPrint(int printTemplateId, IList<WorkOrderDto> data)
        {
            return LoadForPrintInternal(printTemplateId, data ?? new List<WorkOrderDto>());
        }

        public static XtraReport LoadForPrint(int printTemplateId, IList<MfgOrderDto> data)
        {
            return LoadForPrintInternal(printTemplateId, data ?? new List<MfgOrderDto>());
        }

        public static XtraReport LoadForPrint(int printTemplateId, DataTable data)
        {
            return LoadForPrintInternal(printTemplateId, data ?? new DataTable());
        }

        /// <summary>
        /// 打印前仅通过接口获取模板设计文件（Attachment），不读本地缓存。
        /// </summary>
        private static XtraReport LoadForPrintInternal(int printTemplateId, object data)
        {
            if (printTemplateId <= 0)
                throw new ArgumentException("无效的打印模板。", nameof(printTemplateId));

            var detail = PrintTemplateService.GetById(printTemplateId);
            PrintTemplateAccess.EnsureAllowed(detail);
            if (detail?.TemplateFile == null || detail.TemplateFile.Length == 0)
                throw new InvalidOperationException(
                    "模板「" + (detail?.PrintTemplateName ?? printTemplateId.ToString()) + "」尚未设计保存，请先在打印模板中设计。");

            var report = new XtraReport();
            LoadLayoutSafe(report, detail.TemplateFile);

            report.DataSource = data;
            report.DataMember = string.Empty;
            report.RequestParameters = false;
            report.ShowPrintMarginsWarning = false;
            return report;
        }
    }
}
