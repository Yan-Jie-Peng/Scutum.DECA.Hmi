using System;
using System.Drawing.Printing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using Scutum.Hmi.Api;

namespace Scutum.Hmi
{
    public partial class UcStandardContainer : XtraUserControl
    {
        private WorkOrderDto _workOrder;

        public UcStandardContainer()
        {
            InitializeComponent();
        }

        private void UcStandardContainer_Load(object sender, EventArgs e)
        {
            dtDate.DateTime = DateTime.Now;
            txtRptQty.Text = "1";
            LabelPrintPageHelper.AddPickWorkOrderButton(layoutControl1, btnPickWorkOrder_Click, 800, 12);
        }

        private void btnPickWorkOrder_Click(object sender, EventArgs e)
        {
            var wo = LabelPrintPageHelper.PickWorkOrder(FindForm());
            if (wo == null) return;
            ApplyWorkOrder(wo);
        }

        private void ApplyWorkOrder(WorkOrderDto wo)
        {
            _workOrder = wo;
            txtClient.Text = wo.MfgOrderNo;
            txtItem.Text = wo.ProductModelNo;
            txtQty.Text = wo.Qty.ToString("G29");
            txtRemark.Text = wo.Memo;
            dtDate.DateTime = wo.WorkOrderDate == default ? DateTime.Now : wo.WorkOrderDate;
        }

        private void btnPreview_Click(object sender, EventArgs e) => ShowReportPreview();
        private void btnPrint_Click(object sender, EventArgs e) => PrintReport();

        private void ShowReportPreview()
        {
            var report = BuildReport();
            if (report == null) return;
            report.CreateDocument();
            documentViewer1.DocumentSource = report;
        }

        private void PrintReport()
        {
            var report = BuildReport();
            if (report == null) return;
            report.CreateDocument();
            using (var printDialog = new PrintDialog())
            {
                printDialog.UseEXDialog = true;
                if (printDialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                report.PrintingSystem.PageSettings.PrinterName = printDialog.PrinterSettings.PrinterName;
                report.Print();
            }
        }

        private XtraReport BuildReport()
        {
            if (_workOrder == null)
            {
                XtraMessageBox.Show(this, "请先查询并选择工单。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            if (!LabelPrintPageHelper.TryGetLabelCount(this, txtRptQty.Text, out int labelCount))
                return null;

            var dto = CloneCurrent();
            return LabelPrintPageHelper.LoadPrintReport(PrintTemplateCatalog.StandardPack, dto, labelCount);
        }

        private WorkOrderDto CloneCurrent()
        {
            var dto = _workOrder;
            dto.MfgOrderNo = txtClient.Text.Trim();
            dto.ProductModelNo = txtItem.Text.Trim();
            dto.Memo = txtRemark.Text.Trim();
            dto.WorkOrderDate = dtDate.DateTime.Date;
            if (decimal.TryParse(txtQty.Text.Trim(), out var qty))
                dto.Qty = qty;
            return dto;
        }
    }
}
