using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    public static class LabelPrintPageHelper
    {
        public static WorkOrderDto LoadByWorkOrderNo(IWin32Window owner, string workOrderNo)
        {
            try
            {
                var wo = WorkOrderService.GetByNo(workOrderNo);
                if (wo == null)
                {
                    XtraMessageBox.Show(owner, "未找到工单：" + workOrderNo, "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return wo;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(owner, ex.Message, "查询工单", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }

        public static WorkOrderDto LoadByMfgOrderNo(IWin32Window owner, string mfgOrderNo)
        {
            try
            {
                var mo = MfgOrderService.GetByNo(mfgOrderNo);
                if (mo == null)
                {
                    XtraMessageBox.Show(owner, "未找到制造订单：" + mfgOrderNo, "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return null;
                }
                return MfgOrderPrintMapper.ToWorkOrderDto(mo);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(owner, ex.Message, "查询制造订单", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }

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

            var data = WorkOrderPrintHelper.CloneForPrint(workOrder, labelCount);
            return LabelReportHelper.LoadForPrint(templateName, data);
        }
    }
}
