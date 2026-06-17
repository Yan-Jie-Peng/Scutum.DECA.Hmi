using System;
using System.Drawing.Printing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using Scutum.Hmi.Api;

namespace Scutum.Hmi
{
    public partial class UcMwContainer : XtraUserControl
    {
        private WorkOrderDto _workOrder;

        public UcMwContainer()
        {
            InitializeComponent();
        }

        private void UcMwContainer_Load(object sender, EventArgs e)
        {
            txtRptQty.Text = "1";
            LabelPrintPageHelper.AddPickWorkOrderButton(layoutControl1, btnPickWorkOrder_Click, 800, 12);
        }

        private void btnPickWorkOrder_Click(object sender, EventArgs e)
        {
            var wo = LabelPrintPageHelper.PickWorkOrder(FindForm());
            if (wo != null) ApplyWorkOrder(wo);
        }

        private void ApplyWorkOrder(WorkOrderDto wo)
        {
            _workOrder = wo;
            txtItem.Text = wo.ProductModelNo;
            txtQty.Text = wo.Qty.ToString("G29");
            txtRemark.Text = wo.Memo;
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

            return LabelPrintPageHelper.LoadPrintReport(PrintTemplateCatalog.MwPack, CloneCurrent(), labelCount);
        }

        private WorkOrderDto CloneCurrent()
        {
            var dto = _workOrder;
            dto.ProductModelNo = txtItem.Text.Trim();
            dto.Memo = txtRemark.Text.Trim();
            dto.WorkOrderDate = DateTime.Now.Date;
            if (decimal.TryParse(txtQty.Text.Trim(), out var qty))
                dto.Qty = qty;
            return dto;
        }
    }
}
