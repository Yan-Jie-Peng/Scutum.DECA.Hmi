using System;
using System.Drawing.Printing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using Scutum.Hmi.Api;

namespace Scutum.Hmi
{
    public partial class UcDuplexContainer : XtraUserControl
    {
        private WorkOrderDto _workOrder;

        public UcDuplexContainer()
        {
            InitializeComponent();
        }

        private void UcDuplexContainer_Load(object sender, EventArgs e)
        {
            dtDate.DateTime = DateTime.Now;
            txtRptQty.Text = "1";
            LabelPrintPageHelper.AddPickWorkOrderButton(layoutControl1, btnPickWorkOrder_Click, 800, 12);
        }

        private void btnPickWorkOrder_Click(object sender, EventArgs e)
        {
            var wo = string.IsNullOrWhiteSpace(txtWoNo.Text)
                ? LabelPrintPageHelper.PickWorkOrder(FindForm())
                : LabelPrintPageHelper.LoadByWorkOrderNo(FindForm(), txtWoNo.Text.Trim());
            if (wo != null) ApplyWorkOrder(wo);
        }

        private void ApplyWorkOrder(WorkOrderDto wo)
        {
            _workOrder = wo;
            txtWoNo.Text = wo.WorkOrderNo;
            txtInvCode.Text = wo.ProductCode;
            txtQty1.Text = wo.Qty.ToString("G29");
            txtQty2.Text = wo.CavityQty.ToString();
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
            return LabelPrintPageHelper.LoadPrintReport(PrintTemplateCatalog.DuplexContainer, dto, labelCount);
        }

        private WorkOrderDto CloneCurrent()
        {
            var dto = _workOrder;
            dto.WorkOrderNo = txtWoNo.Text.Trim();
            dto.ProductCode = txtInvCode.Text.Trim();
            dto.WorkOrderDate = dtDate.DateTime.Date;
            if (decimal.TryParse(txtQty1.Text.Trim(), out var qty))
                dto.Qty = qty;
            if (int.TryParse(txtQty2.Text.Trim(), out var cavity))
                dto.CavityQty = cavity;
            return dto;
        }
    }
}
