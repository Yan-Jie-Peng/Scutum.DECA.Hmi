using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using Scutum.Hmi.Dtos;

namespace Scutum.Hmi
{
    public partial class UcSimple2Container : DevExpress.XtraEditors.XtraUserControl
    {
        public UcSimple2Container()
        {
            InitializeComponent();
        }

        private void UcSimple2Container_Load(object sender, EventArgs e)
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

        private RptSimpleOldContainer BuildReport()
        {
            if (!TryGetInput(out string invCode, out string bacthNo, out string userName, out string userDefine1, out int quantity, out string userDefine2, out int labelCount))
                return null;

            var workOrders = new List<WorkOrder>(labelCount);
            for (int i = 0; i < labelCount; i++)
            {
                workOrders.Add(new WorkOrder
                {
                    ProductCode = invCode,
                    OrderProp1 = bacthNo,
                    AuditUserName = userName,
                    UserDefine1 = userDefine1,
                    Quantity = quantity,
                    UserDefine2 = userDefine2,
                });
            }

            var report = new RptSimpleOldContainer();
            report.RequestParameters = false;
            report.ShowPrintMarginsWarning = false;
            report.DataSource = workOrders;
            return report;
        }

        private bool TryGetInput(out string invCode, out string bacthNo, out string userName, out string userDefine1, out int quantity, out string userDefine2, out int labelCount)
        {
            invCode = txtInvCode.Text.Trim();
            bacthNo = txtBatchNo.Text.Trim();
            userName = txtUserName.Text.Trim();
            userDefine1 = txtUserDefine1.Text.Trim();
            quantity = 0;
            userDefine2 = txtUserDefine2.Text.Trim();
            labelCount = 0;

            if (string.IsNullOrEmpty(invCode))
            {
                XtraMessageBox.Show(this, "请输入料号。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInvCode.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(bacthNo))
            {
                XtraMessageBox.Show(this, "请输入批号。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBatchNo.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(userName))
            {
                XtraMessageBox.Show(this, "请输入作业员。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBatchNo.Focus();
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
