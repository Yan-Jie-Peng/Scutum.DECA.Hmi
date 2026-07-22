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
    /// 标签报表创建、设计期绑定与打印加载。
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
