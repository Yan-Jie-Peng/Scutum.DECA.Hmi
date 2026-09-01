using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using Scutum.Hmi.Api;

namespace Scutum.Hmi
{
    public static class LabelPrintPageHelper
    {
        public static bool TryGetLabelCount(IWin32Window owner, string text, out int labelCount)
        {
            labelCount = 0;
            if (int.TryParse(text?.Trim(), out labelCount) && labelCount > 0)
                return true;

            XtraMessageBox.Show(owner, "请输入有效的标签数量。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        public static bool TryGetSelectedTemplate(IWin32Window owner, object templateValue, out int printTemplateId)
        {
            printTemplateId = 0;
            if (templateValue is PrintTemplateDto dto)
                printTemplateId = dto.PrintTemplateId;
            else if (templateValue != null && int.TryParse(templateValue.ToString(), out var id))
                printTemplateId = id;

            if (printTemplateId > 0)
                return true;

            XtraMessageBox.Show(owner, "请选择标签模板。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        public static WorkOrderDto BuildContainerWorkOrder(
            string mfgOrderNo,
            string workOrderNo,
            string productCode,
            string productName,
            string qtyText,
            string cpltQtyText,
            DateTime? workOrderDate)
        {
            var dto = new WorkOrderDto
            {
                MfgOrderNo = mfgOrderNo?.Trim() ?? string.Empty,
                WorkOrderNo = workOrderNo?.Trim() ?? string.Empty,
                ProductCode = productCode?.Trim() ?? string.Empty,
                ProductName = productName?.Trim() ?? string.Empty,
                WorkOrderDate = workOrderDate?.Date ?? DateTime.Today,
                CurrentUserName = GlobalArgs.UserName ?? string.Empty,
            };

            if (decimal.TryParse(qtyText?.Trim(), out var qty))
                dto.Qty = qty;
            if (decimal.TryParse(cpltQtyText?.Trim(), out var cpltQty))
                dto.CpltQty = cpltQty;

            return dto;
        }

        public static MfgOrderDto BuildPackageMfgOrder(
            string prodOrderNo,
            string mfgOrderNo,
            string productCode,
            string productName,
            string qtyText,
            string cpltQtyText,
            DateTime? mfgOrderDate)
        {
            var dto = new MfgOrderDto
            {
                ProdOrderNo = prodOrderNo?.Trim() ?? string.Empty,
                MfgOrderNo = mfgOrderNo?.Trim() ?? string.Empty,
                ProductCode = productCode?.Trim() ?? string.Empty,
                ProductName = productName?.Trim() ?? string.Empty,
                MfgOrderDate = mfgOrderDate?.Date ?? DateTime.Today,
                CurrentUserName = GlobalArgs.UserName ?? string.Empty,
            };

            if (decimal.TryParse(qtyText?.Trim(), out var qty))
                dto.Qty = qty;
            if (decimal.TryParse(cpltQtyText?.Trim(), out var cpltQty))
                dto.CpltQty = cpltQty;

            return dto;
        }

        [Obsolete("包装箱请使用 BuildPackageMfgOrder")]
        public static WorkOrderDto BuildPackageWorkOrder(
            string prodOrderNo,
            string mfgOrderNo,
            string productCode,
            string productName,
            string qtyText,
            string cpltQtyText,
            DateTime? workOrderDate)
        {
            var dto = new WorkOrderDto
            {
                ProdOrderNo = prodOrderNo?.Trim() ?? string.Empty,
                MfgOrderNo = mfgOrderNo?.Trim() ?? string.Empty,
                ProductCode = productCode?.Trim() ?? string.Empty,
                ProductName = productName?.Trim() ?? string.Empty,
                WorkOrderDate = workOrderDate?.Date ?? DateTime.Today,
            };

            if (decimal.TryParse(qtyText?.Trim(), out var qty))
                dto.Qty = qty;
            if (decimal.TryParse(cpltQtyText?.Trim(), out var cpltQty))
                dto.CpltQty = cpltQty;

            return dto;
        }

        public static FixedLabelDto BuildFixedLabel(DateTime? printDate = null)
        {
            return new FixedLabelDto
            {
                PrintDate = (printDate ?? DateTime.Now).Date,
                CurrentUserName = GlobalArgs.UserName ?? string.Empty,
            };
        }

        public static XtraReport LoadPrintReport(
            int printTemplateId,
            string dataSourceName,
            int labelCount,
            IList<LabelCustomFieldPrintValue> customFields = null)
        {
            if (LabelReportHelper.IsFixedLabelDataSource(dataSourceName))
            {
                var dto = BuildFixedLabel();
                var table = LabelCustomFieldPrintHelper.BuildPrintTable(dto, customFields, labelCount);
                return LabelReportHelper.LoadForPrint(printTemplateId, table);
            }

            if (LabelReportHelper.IsMfgOrderDataSource(dataSourceName))
            {
                var dto = BuildPackageMfgOrder(
                    string.Empty, string.Empty, string.Empty, string.Empty,
                    string.Empty, string.Empty, DateTime.Today);
                return LoadPrintReport(printTemplateId, dto, labelCount, customFields);
            }

            var workOrder = BuildContainerWorkOrder(
                string.Empty, string.Empty, string.Empty, string.Empty,
                string.Empty, string.Empty, DateTime.Today);
            return LoadPrintReport(printTemplateId, workOrder, labelCount, customFields);
        }

        public static XtraReport LoadPrintReport(
            int printTemplateId,
            WorkOrderDto workOrder,
            int labelCount,
            IList<LabelCustomFieldPrintValue> customFields = null)
        {
            if (workOrder == null)
                return null;

            var table = LabelCustomFieldPrintHelper.BuildPrintTable(workOrder, customFields, labelCount);
            return LabelReportHelper.LoadForPrint(printTemplateId, table);
        }

        public static XtraReport LoadPrintReport(
            int printTemplateId,
            MfgOrderDto mfgOrder,
            int labelCount,
            IList<LabelCustomFieldPrintValue> customFields = null)
        {
            if (mfgOrder == null)
                return null;

            var table = LabelCustomFieldPrintHelper.BuildPrintTable(mfgOrder, customFields, labelCount);
            return LabelReportHelper.LoadForPrint(printTemplateId, table);
        }
    }
}
