using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DevExpress.XtraReports.UI;
using Newtonsoft.Json;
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

        public static XtraReport CreateNewReport()
        {
            var report = new XtraReport
            {
                ReportUnit = ReportUnit.TenthsOfAMillimeter,
                PageWidth = DefaultPageWidthTenthsMm,
                PageHeight = DefaultPageHeightTenthsMm,
                Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0),
            };
            BindDesignTimeDataSource(report);
            return report;
        }

        public static void BindDesignTimeDataSource(XtraReport report)
        {
            if (report == null)
                throw new ArgumentNullException(nameof(report));
            report.DataSource = CreateDesignSampleData();
            report.DataMember = string.Empty;
        }

        public static IList<WorkOrderDto> CreateDesignSampleData()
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
                    CavityQty = 2,
                    Memo = "备注示例",
                    OpUserName = "操作员",
                }
            };
        }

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

            ExportTemplate(new RptStandardContainer(), PrintTemplateCatalog.StandardPack);
            ExportTemplate(new RptDuplexContainer(), PrintTemplateCatalog.DuplexContainer);
            ExportTemplate(new RptSimpleContainer(), PrintTemplateCatalog.SimpleContainer);
            ExportTemplate(new RptMwContainer(), PrintTemplateCatalog.MwPack);
            ExportTemplate(new RptSimpleOldContainer(), PrintTemplateCatalog.SimpleOldContainer);
            ExportTemplate(new RptSimple2Container(), PrintTemplateCatalog.Simple2Container);
        }

        private static void ExportTemplate(XtraReport source, string name)
        {
            var path = LabelTemplateStorage.GetTemplatePath(name);
            if (File.Exists(path))
                return;

            BindDesignTimeDataSource(source);
            source.SaveLayout(path);
        }

        public static XtraReport LoadForPrint(string templateName, IList<WorkOrderDto> data)
        {
            var path = PrintTemplateSyncService.GetLocalPath(templateName);
            var report = new XtraReport();
            report.LoadLayout(path);
            report.DataSource = data ?? new List<WorkOrderDto>();
            report.DataMember = string.Empty;
            report.RequestParameters = false;
            report.ShowPrintMarginsWarning = false;
            return report;
        }
    }
}
