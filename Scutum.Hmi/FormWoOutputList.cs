using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Office;
using DevExpress.XtraEditors;
using Newtonsoft.Json;
using Scutum.Hmi.Dtos;

namespace Scutum.Hmi
{
    public partial class FormWoOutputList : DevExpress.XtraEditors.XtraForm
    {
        private int _Page;
        private WorkOrder _WorkOrder;

        public FormWoOutputList()
        {
            InitializeComponent();
        }

        public FormWoOutputList(int page, WorkOrder workOrder)
        {
            InitializeComponent();
            _WorkOrder = workOrder;
            _Page = page;
        }

        private void FormWoOutputList_Load(object sender, EventArgs e)
        {
            txtWoNo.Text = _WorkOrder.OrderNO;
            txtMoNo.Text = _WorkOrder.ManufacturingOrderNO;
            dtOrderDate.EditValue = _WorkOrder.OrderDate;
            txtEq.Text = _WorkOrder.EquipmentName;
            txtProductCode.Text = _WorkOrder.ProductCode;
            txtProductName.Text = _WorkOrder.ProductName;
            txtMemo.Text = _WorkOrder.Memo;

            //根据workorderid查询报工记录
            LoadWorkOrderOutputData();
        }

        private void LoadWorkOrderOutputData()
        {
            try
            {
                //查询条件
                QueryCondition queryCondition = new QueryCondition(new List<QueryFilter>
                {
                    new QueryFilter
                    {
                        FieldName = "WorkOrderID",
                        Operator = QueryFilterOperator.Equals,
                        FieldValues = new List<string>{ _WorkOrder.WorkOrderID.ToString() }
                    }
                });
                var postData = JsonConvert.SerializeObject(queryCondition);
                //调用生产工单的查询接口
                var result = HttpHelper.HttpPostDefault(@"api/WorkOrder/GetWoOutputList", postData);
                //判断接口返回的值
                var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                if (execResult.Status.ToString() == "Success")
                {
                    var dataResult = JsonConvert.DeserializeObject<QueryResult<WoOutputRecord>>(execResult.Data);
                    gridWoOutPut.DataSource = dataResult.Collection;
                }
                else
                {
                    MessageBox.Show("查询报工记录失败：" + execResult.Message.MsgContent, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("查询报工记录异常：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (_Page == 1)
            {
                FormWoOutput workOrderOutput = new FormWoOutput(_WorkOrder);
                workOrderOutput.ShowDialog();
            }
            else
            {
                FormWoOutputForCom workOrderOutputForCom = new FormWoOutputForCom(_WorkOrder);
                workOrderOutputForCom.ShowDialog();
            }

            LoadWorkOrderOutputData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (viewWoOutput.GetFocusedRow() == null) return;
            DialogResult dialogCloseResult = MessageBox.Show("是否确定修改当前选中的报工记录", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogCloseResult != DialogResult.Yes)
                return;

            var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/DeleteOutput?id=" + viewWoOutput.GetFocusedRowCellValue("WoOutputRecordID").ToString());
            //判断接口返回的值
            var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
            if (execResult.Status.ToString() != "Success")
            {
                MessageBox.Show("删除失败：" + execResult.Message.MsgContent, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
            else
            {
                MessageBox.Show("删除成功", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                LoadWorkOrderOutputData();
            }
        }
    }
}