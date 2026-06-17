using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    public partial class FormWorkOrderPicker : XtraForm
    {
        public WorkOrderDto SelectedWorkOrder { get; private set; }

        public FormWorkOrderPicker()
        {
            InitializeComponent();
        }

        private void FormWorkOrderPicker_Load(object sender, EventArgs e)
        {
            ConfigureGridColumns();
            Search("");
        }

        private void ConfigureGridColumns()
        {
            gridView1.Columns.Clear();
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.WorkOrderNo), "工单号");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.ProductCode), "产品编码");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.ProductName), "产品名称");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.MfgOrderNo), "批号");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.Qty), "数量");
            gridView1.Columns.AddVisible(nameof(WorkOrderDto.OpUserName), "操作员");
            gridView1.BestFitColumns();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search(txtKeyword.Text.Trim());
        }

        private void Search(string keyword)
        {
            try
            {
                gridControl1.DataSource = WorkOrderService.Search(keyword);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, ex.Message, "查询工单", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            var row = gridView1.GetFocusedRow() as WorkOrderDto;
            if (row == null)
            {
                XtraMessageBox.Show(this, "请选择一条工单。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            SelectedWorkOrder = row;
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            btnOk_Click(sender, e);
        }
    }
}
