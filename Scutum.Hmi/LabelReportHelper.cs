using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
            report.LoadLayout(filePath);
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
            if (detail?.TemplateFile == null || detail.TemplateFile.Length == 0)
                throw new InvalidOperationException(
                    "模板「" + (detail?.PrintTemplateName ?? printTemplateId.ToString()) + "」尚未设计保存，请先在打印模板中设计。");

            var report = new XtraReport();
            using (var ms = new MemoryStream(detail.TemplateFile))
                report.LoadLayout(ms);

            report.DataSource = data;
            report.DataMember = string.Empty;
            report.RequestParameters = false;
            report.ShowPrintMarginsWarning = false;
            return report;
        }
    }
}
