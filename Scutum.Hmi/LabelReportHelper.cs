using System;
using System.Collections.Generic;
using System.IO;
using DevExpress.XtraReports.UI;
using Scutum.Hmi.Dtos;

namespace Scutum.Hmi
{
    /// <summary>
    /// 标签报表创建、加载与保存。
    /// </summary>
    public static class LabelReportHelper
    {
        /// <summary>默认标签尺寸（0.1mm），与现有 Rpt* 一致：100mm × 60mm。</summary>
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

        public static IList<WorkOrder> CreateDesignSampleData()
        {
            return new List<WorkOrder>
            {
                new WorkOrder
                {
                    OrderDate = DateTime.Today,
                    OrderNO = "WO-SAMPLE-001",
                    ProductCode = "P-SAMPLE",
                    ProductName = "示例产品",
                    ProductSpc = "规格示例",
                    Quantity = "100",
                    UserDefine1 = "客户示例",
                    UserDefine2 = "品名示例",
                    UserDefine3 = "备注示例",
                    OrderProp1 = "扩展字段1",
                    OrderProp2 = "扩展字段2",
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

        /// <summary>
        /// 首次运行时从内置报表导出默认 .repx，便于在设计器中修改。
        /// </summary>
        public static void SeedDefaultTemplatesIfEmpty()
        {
            LabelTemplateStorage.EnsureDirectoryExists();
            if (LabelTemplateStorage.GetTemplateFiles().Count > 0)
                return;

            ExportTemplate(new RptStandardContainer(), "标准产品包装箱");
            ExportTemplate(new RptDuplexContainer(), "双联周转箱");
            ExportTemplate(new RptSimpleContainer(), "单联周转箱");
            ExportTemplate(new RptMwContainer(), "明纬产品包装箱");
        }

        private static void ExportTemplate(XtraReport source, string name)
        {
            var path = LabelTemplateStorage.GetTemplatePath(name);
            if (File.Exists(path))
                return;

            BindDesignTimeDataSource(source);
            source.SaveLayout(path);
        }

        /// <summary>
        /// 运行时打印：从 .repx 加载并绑定实际数据。
        /// </summary>
        public static XtraReport LoadForPrint(string templatePath, IList<WorkOrder> data)
        {
            var report = new XtraReport();
            report.LoadLayout(templatePath);
            report.DataSource = data ?? new List<WorkOrder>();
            report.DataMember = string.Empty;
            return report;
        }
    }
}
