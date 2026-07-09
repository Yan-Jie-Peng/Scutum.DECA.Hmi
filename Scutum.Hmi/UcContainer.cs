using System;
using System.Drawing.Printing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraReports.UI;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    public partial class UcContainer : XtraUserControl
    {
        private bool _loadingRow;

        public UcContainer()
        {
            InitializeComponent();
        }

        private void UcContainer_Load(object sender, EventArgs e)
        {
            dtDate.DateTime = DateTime.Now;
            edtDate.DateTime = DateTime.Now;
            txtRptQty.Text = "1";

            LabelLookupHelper.BindStatusLookUp(cbxWorkOrderStatus, OrderStatusCatalog.WorkOrderStatuses);
            LabelLookupHelper.BindTemplateLookUp(cbxLabelTemplate, PrintTemplateCatalog.ContainerTemplateNames);

            try
            {
                LabelLookupHelper.BindAreaLookUp(cbxArea, FactoryModelService.GetAreas());
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, "加载车间", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LabelLookupHelper.BindAreaLookUp(cbxArea, null);
            }

            SetupGridColumns();
            gridView1.FocusedRowChanged += gridView1_FocusedRowChanged;
            SearchWorkOrders();
        }

        private void SetupGridColumns()
        {
            gridView1.Columns.Clear();
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.WorkOrderNo), "工单号");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.ProductCode), "料号");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.Qty), "数量");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.CavityQty), "穴数");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.WorkOrderDate), "工单日期");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.AreaName), "车间");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.WorkOrderStatus), "状态");
        }

        private void btnSearch_Click(object sender, EventArgs e) => SearchWorkOrders();

        private void SearchWorkOrders()
        {
            try
            {
                int? areaId = GetSelectedAreaId();
                int? status = GetSelectedStatus(cbxWorkOrderStatus);
                DateTime? date = edtDate.EditValue is DateTime d ? d : (DateTime?)null;
                var list = WorkOrderService.Search(
                    txtWoNo.Text.Trim(),
                    areaId,
                    status,
                    date,
                    1,
                    200);
                gridControl1.DataSource = list;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, "查询工单", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void gridView1_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            if (_loadingRow)
                return;

            if (gridView1.GetFocusedRow() is WorkOrderDto wo)
                ApplyWorkOrder(wo);
        }

        private void ApplyWorkOrder(WorkOrderDto wo)
        {
            _loadingRow = true;
            try
            {
                txtWoNo.Text = wo.WorkOrderNo;
                txtInvCode.Text = wo.ProductCode;
                txtQty1.Text = wo.Qty.ToString("G29");
                txtQty2.Text = wo.CavityQty.ToString();
                dtDate.DateTime = wo.WorkOrderDate == default ? DateTime.Now : wo.WorkOrderDate;
            }
            finally
            {
                _loadingRow = false;
            }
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
            if (!LabelPrintPageHelper.TryGetSelectedTemplate(this, cbxLabelTemplate.EditValue, out string templateName))
                return null;
            if (!LabelPrintPageHelper.TryGetLabelCount(this, txtRptQty.Text, out int labelCount))
                return null;

            var dto = LabelPrintPageHelper.BuildContainerWorkOrder(
                txtWoNo.Text,
                txtInvCode.Text,
                txtQty1.Text,
                txtQty2.Text,
                dtDate.DateTime);

            return LabelPrintPageHelper.LoadPrintReport(templateName, dto, labelCount);
        }

        private int? GetSelectedAreaId()
        {
            if (cbxArea.EditValue == null)
                return null;
            if (int.TryParse(cbxArea.EditValue.ToString(), out var areaId) && areaId > 0)
                return areaId;
            return null;
        }

        private int? GetSelectedStatus(LookUpEdit lookUp)
        {
            if (lookUp.EditValue == null || lookUp.EditValue == DBNull.Value)
                return null;
            if (lookUp.EditValue is int status)
                return status;
            return int.TryParse(lookUp.EditValue.ToString(), out var parsed) ? parsed : (int?)null;
        }
    }
}
