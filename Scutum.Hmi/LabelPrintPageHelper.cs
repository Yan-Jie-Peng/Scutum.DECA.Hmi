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
            string qtyPerBoxText,
            DateTime? workOrderDate)
        {
            var dto = new WorkOrderDto
            {
                MfgOrderNo = mfgOrderNo?.Trim() ?? string.Empty,
                WorkOrderNo = workOrderNo?.Trim() ?? string.Empty,
                ProductCode = productCode?.Trim() ?? string.Empty,
                ProductName = productName?.Trim() ?? string.Empty,
                WorkOrderDate = workOrderDate?.Date ?? DateTime.Today,
            };

            if (decimal.TryParse(qtyText?.Trim(), out var qty))
                dto.Qty = qty;
            if (decimal.TryParse(cpltQtyText?.Trim(), out var cpltQty))
                dto.CpltQty = cpltQty;
            if (decimal.TryParse(qtyPerBoxText?.Trim(), out var qtyPerBox))
                dto.QtyPerBox = qtyPerBox;

            return dto;
        }

        public static MfgOrderDto BuildPackageMfgOrder(
            string prodOrderNo,
            string mfgOrderNo,
            string productCode,
            string productName,
            string qtyText,
            string cpltQtyText,
            string qtyPerBoxText,
            DateTime? mfgOrderDate)
        {
            var dto = new MfgOrderDto
            {
                ProdOrderNo = prodOrderNo?.Trim() ?? string.Empty,
                MfgOrderNo = mfgOrderNo?.Trim() ?? string.Empty,
                ProductCode = productCode?.Trim() ?? string.Empty,
                ProductName = productName?.Trim() ?? string.Empty,
                MfgOrderDate = mfgOrderDate?.Date ?? DateTime.Today,
            };

            if (decimal.TryParse(qtyText?.Trim(), out var qty))
                dto.Qty = qty;
            if (decimal.TryParse(cpltQtyText?.Trim(), out var cpltQty))
                dto.CpltQty = cpltQty;
            if (decimal.TryParse(qtyPerBoxText?.Trim(), out var qtyPerBox))
                dto.QtyPerBox = qtyPerBox;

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

        public static XtraReport LoadPrintReport(int printTemplateId, WorkOrderDto workOrder, int labelCount)
        {
            if (workOrder == null)
                return null;

            var data = new List<WorkOrderDto>();
            for (int i = 0; i < labelCount; i++)
                data.Add(workOrder);

            return LabelReportHelper.LoadForPrint(printTemplateId, data);
        }

        public static XtraReport LoadPrintReport(int printTemplateId, MfgOrderDto mfgOrder, int labelCount)
        {
            if (mfgOrder == null)
                return null;

            var data = new List<MfgOrderDto>();
            for (int i = 0; i < labelCount; i++)
                data.Add(mfgOrder);

            return LabelReportHelper.LoadForPrint(printTemplateId, data);
        }
    }
}
