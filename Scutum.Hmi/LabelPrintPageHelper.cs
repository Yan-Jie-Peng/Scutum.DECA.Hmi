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
        public static WorkOrderDto PickWorkOrder(IWin32Window owner)
        {
            using (var form = new FormWorkOrderPicker())
            {
                return form.ShowDialog(owner) == DialogResult.OK ? form.SelectedWorkOrder : null;
            }
        }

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

        public static bool TryGetLabelCount(IWin32Window owner, string text, out int labelCount)
        {
            labelCount = 0;
            if (int.TryParse(text?.Trim(), out labelCount) && labelCount > 0)
                return true;

            XtraMessageBox.Show(owner, "请输入有效的标签数量。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        public static XtraReport LoadPrintReport(string templateName, WorkOrderDto workOrder, int labelCount)
        {
            if (workOrder == null)
                return null;

            var data = WorkOrderPrintHelper.CloneForPrint(workOrder, labelCount);
            return LabelReportHelper.LoadForPrint(templateName, data);
        }

        public static void AddPickWorkOrderButton(Control parent, EventHandler onClick, int left = 8, int top = 8)
        {
            var btn = new SimpleButton
            {
                Text = "查询工单",
                Width = 90,
                Height = 28,
                Location = new System.Drawing.Point(left, top),
            };
            btn.Click += onClick;
            parent.Controls.Add(btn);
            btn.BringToFront();
        }
    }
}
