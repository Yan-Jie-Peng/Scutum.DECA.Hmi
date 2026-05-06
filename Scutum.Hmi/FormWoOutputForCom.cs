using DevExpress.XtraBars.Docking2010;
using Newtonsoft.Json;
using Scutum.Hmi.Dtos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Windows.Forms;

namespace Scutum.Hmi
{
    public partial class FormWoOutputForCom : DevExpress.XtraEditors.XtraForm
    {
        private WorkOrder _WorkOrder;

        public FormWoOutputForCom()
        {
            InitializeComponent();
        }

        public FormWoOutputForCom(WorkOrder workOrder)
        {
            InitializeComponent();
            _WorkOrder = workOrder;
        }

        private void FormWorkOrder_Load(object sender, System.EventArgs e)
        {
            txtWorkOrder.Text = _WorkOrder.OrderNO;
            txtProduct.Text = _WorkOrder.ProductName;
            dateOrderDate.EditValue = DateTime.Now;

            //班组
            try
            {
                //调用班组的查询接口
                var result = HttpHelper.HttpPostDefault(@"api/WorkGroup/GetList");
                //判断接口返回的值
                var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                if (execResult.Status.ToString() == "Success")
                {
                    var dataResult = JsonConvert.DeserializeObject<QueryResult<WorkGroup>>(execResult.Data);
                    checkWorkGroup.Properties.DataSource = dataResult.Collection;
                    checkWorkGroup.Properties.DisplayMember = "WorkGroupName";
                    checkWorkGroup.Properties.ValueMember = "WorkGroupID";
                }
                else
                {
                    MessageBox.Show("班组初始化失败：" + execResult.Message.MsgContent, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("班组初始化异常：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }

            //班次
            try
            {
                //调用班次的查询接口
                var result = HttpHelper.HttpPostDefault(@"api/WorkShift/GetList");
                //判断接口返回的值
                var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                if (execResult.Status.ToString() == "Success")
                {
                    var dataResult = JsonConvert.DeserializeObject<QueryResult<WorkShift>>(execResult.Data);
                    checkWorkShift.Properties.DataSource = dataResult.Collection;
                    checkWorkShift.Properties.DisplayMember = "WorkShiftName";
                    checkWorkShift.Properties.ValueMember = "WorkShiftID";
                }
                else
                {
                    MessageBox.Show("班次初始化失败：" + execResult.Message.MsgContent, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("班次初始化异常：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtQualifiedQty.Value <= 0)
                MessageBox.Show("合格数量不能为0，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);

            //header
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers.Add("Authorization", "Bearer " + GlobalArgs.Token);
            //postData即entity
            List<WoOutputRecord> woOutputRecords = new List<WoOutputRecord>();
            //界面取值-工序产出
            WoOutputRecord woOutputRecord = new WoOutputRecord();
            woOutputRecord.WorkOrderID = _WorkOrder.WorkOrderID;
            woOutputRecord.WorkShiftID = Convert.ToInt32(checkWorkShift.EditValue);
            woOutputRecord.WorkGroupID = Convert.ToInt32(checkWorkGroup.EditValue);
            woOutputRecord.ProductID = _WorkOrder.ProductID;
            woOutputRecord.LotNO = textLotNo.Text;
            woOutputRecord.QualifiedQty = Convert.ToDecimal(txtCalQualifiedQty.EditValue);
            woOutputRecord.UnQualifiedQty = txtUnQualifiedQty.Value;
            woOutputRecord.Quantity = txtQualifiedQty.Value + txtUnQualifiedQty.Value;
            woOutputRecord.OperateUserID = Convert.ToInt32(GlobalArgs.UserID);
            woOutputRecord.OperateDateTime = Convert.ToDateTime(dateOrderDate.EditValue);
            woOutputRecord.Memo = txtMemo.EditValue == null ? "" : txtMemo.EditValue.ToString();
            //放到List中去
            woOutputRecords.Add(woOutputRecord);
            var postData = JsonConvert.SerializeObject(woOutputRecords);

            try
            {
                //调用工序产出的创建接口
                var result = HttpHelper.HttpPost(GlobalArgs.Host + @"api/WorkOrder/CreateOutputForHL", postData, "application/json", headers);
                //判断接口返回的值
                var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                if (execResult.Status.ToString() != "Success")
                {
                    MessageBox.Show("报产失败：" + execResult.Message.MsgContent, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    MessageBox.Show("报产成功", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                }

                //关闭当前窗口
                this.Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("报产异常：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void txtQualifiedQty_EditValueChanged(object sender, EventArgs e)
        {
            txtCalQualifiedQty.EditValue = Convert.ToInt32(_WorkOrder.OrderProp7) * txtQualifiedQty.Value / 1000;
        }
    }
}