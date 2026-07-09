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

        public static bool TryGetSelectedTemplate(IWin32Window owner, object templateValue, out string templateName)
        {
            templateName = templateValue as string;
            if (!string.IsNullOrWhiteSpace(templateName))
                return true;

            XtraMessageBox.Show(owner, "请选择标签模板。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        public static WorkOrderDto BuildContainerWorkOrder(
            string workOrderNo,
            string productCode,
            string qtyText,
            string cavityQtyText,
            DateTime? workOrderDate)
        {
            var dto = new WorkOrderDto
            {
                WorkOrderNo = workOrderNo?.Trim() ?? string.Empty,
                ProductCode = productCode?.Trim() ?? string.Empty,
                WorkOrderDate = workOrderDate?.Date ?? DateTime.Today,
            };

            if (decimal.TryParse(qtyText?.Trim(), out var qty))
                dto.Qty = qty;
            if (int.TryParse(cavityQtyText?.Trim(), out var cavity))
                dto.CavityQty = cavity;

            return dto;
        }

        public static WorkOrderDto BuildPackageWorkOrder(
            string mfgOrderNo,
            string productModelNo,
            string qtyText,
            string memo,
            DateTime? workOrderDate)
        {
            var dto = new WorkOrderDto
            {
                MfgOrderNo = mfgOrderNo?.Trim() ?? string.Empty,
                ProductModelNo = productModelNo?.Trim() ?? string.Empty,
                Memo = memo?.Trim() ?? string.Empty,
                WorkOrderDate = workOrderDate?.Date ?? DateTime.Today,
            };

            if (decimal.TryParse(qtyText?.Trim(), out var qty))
                dto.Qty = qty;

            return dto;
        }

        public static XtraReport LoadPrintReport(string templateName, WorkOrderDto workOrder, int labelCount)
        {
            if (workOrder == null)
                return null;

            var data = new List<WorkOrderDto>();
            for (int i = 0; i < labelCount; i++)
                data.Add(workOrder);

            return LabelReportHelper.LoadForPrint(templateName, data);
        }
    }
}
