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
    public partial class UcPackage : XtraUserControl
    {
        private bool _loadingRow;

        public UcPackage()
        {
            InitializeComponent();
        }

        private void UcPackage_Load(object sender, EventArgs e)
        {
            dtDate.DateTime = DateTime.Now;
            edtDate.DateTime = DateTime.Now;
            txtRptQty.Text = "1";

            LabelLookupHelper.BindStatusLookUp(cbxWorkOrderStatus, OrderStatusCatalog.MfgOrderStatuses);
            LabelLookupHelper.BindTemplateLookUp(cbxLabelTemplate, PrintTemplateCatalog.PackageTemplateNames);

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
            cbxLabelTemplate.EditValueChanged += cbxLabelTemplate_EditValueChanged;
            SearchMfgOrders();
            UpdateTemplateFieldVisibility();
        }

        private void SetupGridColumns()
        {
            gridView1.Columns.Clear();
            gridView1.Columns.AddVisible(nameof(MfgOrderDto.MfgOrderNo), "制造订单号");
            gridView1.Columns.AddVisible(nameof(MfgOrderDto.ProductCode), "产品编码");
            gridView1.Columns.AddVisible(nameof(MfgOrderDto.ProductModelNo), "产品型号");
            gridView1.Columns.AddVisible(nameof(MfgOrderDto.Qty), "数量");
            gridView1.Columns.AddVisible(nameof(MfgOrderDto.MfgOrderDate), "订单日期");
            gridView1.Columns.AddVisible(nameof(MfgOrderDto.AreaName), "车间");
            gridView1.Columns.AddVisible(nameof(MfgOrderDto.MfgOrderStatus), "状态");
        }

        private void btnSearch_Click(object sender, EventArgs e) => SearchMfgOrders();

        private void SearchMfgOrders()
        {
            try
            {
                int? areaId = GetSelectedAreaId();
                int? status = GetSelectedStatus(cbxWorkOrderStatus);
                DateTime? date = edtDate.EditValue is DateTime d ? d : (DateTime?)null;
                var list = MfgOrderService.Search(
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
                XtraMessageBox.Show(this, ex.Message, "查询制造订单", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void gridView1_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            if (_loadingRow)
                return;

            if (gridView1.GetFocusedRow() is MfgOrderDto mo)
                ApplyMfgOrder(mo);
        }

        private void ApplyMfgOrder(MfgOrderDto mo)
        {
            _loadingRow = true;
            try
            {
                var dto = MfgOrderPrintMapper.ToWorkOrderDto(mo);
                txtWoNo.Text = dto.MfgOrderNo;
                txtInvCode.Text = dto.ProductModelNo;
                txtQty1.Text = dto.Qty.ToString("G29");
                txtQty2.Text = dto.Memo;
                dtDate.DateTime = dto.WorkOrderDate == default ? DateTime.Now : dto.WorkOrderDate;
            }
            finally
            {
                _loadingRow = false;
            }
        }

        private void cbxLabelTemplate_EditValueChanged(object sender, EventArgs e) =>
            UpdateTemplateFieldVisibility();

        private void UpdateTemplateFieldVisibility()
        {
            var isMwPack = string.Equals(
                cbxLabelTemplate.EditValue as string,
                PrintTemplateCatalog.MwPack,
                StringComparison.OrdinalIgnoreCase);
            layoutControlItem3.Visibility = isMwPack
                ? DevExpress.XtraLayout.Utils.LayoutVisibility.Never
                : DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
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

            var dto = LabelPrintPageHelper.BuildPackageWorkOrder(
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
