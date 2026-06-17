using System;
using System.Drawing.Printing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using Scutum.Hmi.Api;

namespace Scutum.Hmi
{
    public partial class UcSimple2Container : XtraUserControl
    {
        private readonly string _templateName;
        private WorkOrderDto _workOrder;

        public UcSimple2Container()
            : this(PrintTemplateCatalog.SimpleOldContainer)
        {
        }

        public UcSimple2Container(string templateName)
        {
            _templateName = templateName;
            InitializeComponent();
        }

        private void UcSimple2Container_Load(object sender, EventArgs e)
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
            txtInvCode.Text = wo.ProductCode;
            txtBatchNo.Text = wo.MfgOrderNo;
            txtUserName.Text = wo.OpUserName;
            txtUserDefine1.Text = wo.ProductName;
            txtQty.Text = wo.Qty.ToString("G29");
            txtUserDefine2.Text = wo.Memo;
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

            return LabelPrintPageHelper.LoadPrintReport(_templateName, CloneCurrent(), labelCount);
        }

        private WorkOrderDto CloneCurrent()
        {
            var dto = _workOrder;
            dto.ProductCode = txtInvCode.Text.Trim();
            dto.MfgOrderNo = txtBatchNo.Text.Trim();
            dto.OpUserName = txtUserName.Text.Trim();
            dto.ProductName = txtUserDefine1.Text.Trim();
            dto.Memo = txtUserDefine2.Text.Trim();
            if (decimal.TryParse(txtQty.Text.Trim(), out var qty))
                dto.Qty = qty;
            return dto;
        }
    }
}
