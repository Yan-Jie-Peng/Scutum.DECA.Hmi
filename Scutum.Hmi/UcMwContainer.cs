using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using Scutum.Hmi.Dtos;

namespace Scutum.Hmi
{
    public partial class UcMwContainer : DevExpress.XtraEditors.XtraUserControl
    {
        public UcMwContainer()
        {
            InitializeComponent();
        }

        private void UcMwContainer_Load(object sender, EventArgs e)
        {
            txtRptQty.Text = "1";
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            ShowReportPreview();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintReport();
        }

        private void ShowReportPreview()
        {
            var report = BuildReport();
            if (report == null)
                return;
            report.CreateDocument();
            documentViewer1.DocumentSource = report;
        }

        private void PrintReport()
        {
            var report = BuildReport();
            if (report == null)
                return;

            report.CreateDocument();

            using (var printDialog = new PrintDialog())
            {
                printDialog.UseEXDialog = true;
                printDialog.AllowSomePages = false;
                printDialog.AllowSelection = false;
                if (printDialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;

                report.PrintingSystem.PageSettings.PrinterName = printDialog.PrinterSettings.PrinterName;
                report.Print();
            }
        }

        private RptMwContainer BuildReport()
        {
            if (!TryGetInput(out string item, out int quantity, out string remark, out DateTime rptDate, out int labelCount))
                return null;

            var workOrders = new List<WorkOrder>(labelCount);
            for (int i = 0; i < labelCount; i++)
            {
                workOrders.Add(new WorkOrder
                {
                    UserDefine1 = item,
                    Quantity = quantity,
                    UserDefine2 = remark,
                    OrderDate = rptDate,
                });
            }

            var report = new RptMwContainer();
            report.RequestParameters = false;
            report.ShowPrintMarginsWarning = false;
            report.DataSource = workOrders;
            return report;
        }

        private bool TryGetInput(out string item, out int quantity, out string remark, out DateTime rptDate, out int labelCount)
        {
            item = txtItem.Text.Trim();
            quantity = 0;
            remark = txtRemark.Text.Trim();
            rptDate = DateTime.Now.Date;
            labelCount = 0;

            if (string.IsNullOrEmpty(item))
            {
                XtraMessageBox.Show(this, "请输入ITEM。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtItem.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(remark))
            {
                XtraMessageBox.Show(this, "请输入REMARK。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRemark.Focus();
                return false;
            }

            if (!int.TryParse(txtQty.Text.Trim(), out quantity) || quantity <= 0)
            {
                XtraMessageBox.Show(this, "请输入有效的数量。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQty.Focus();
                return false;
            }

            if (!int.TryParse(txtRptQty.Text.Trim(), out labelCount) || labelCount <= 0)
            {
                XtraMessageBox.Show(this, "请输入有效的标签数量。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRptQty.Focus();
                return false;
            }

            return true;
        }
    }
}
