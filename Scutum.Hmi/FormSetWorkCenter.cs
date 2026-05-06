using Newtonsoft.Json;
using Scutum.Hmi.Dtos;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Scutum.Hmi
{
    public partial class FormSetWorkCenter : DevExpress.XtraEditors.XtraForm
    {
        public FormSetWorkCenter()
        {
            InitializeComponent();
        }

        private void FormSetWorkCenter_Load(object sender, EventArgs e)
        {
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers.Add("Authorization", "Bearer " + GlobalArgs.Token);
            QueryCondition queryCondition = new QueryCondition();
            QueryFilter filter = new QueryFilter();
            QuerySorter sorter = new QuerySorter();
            var postData = JsonConvert.SerializeObject(queryCondition);
            try
            {
                //调用生产工单的查询接口
                var result = HttpHelper.HttpPost(GlobalArgs.Host + @"api/WorkCenter/GetList", postData, "application/json", headers);
                //判断接口返回的值
                var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                if (execResult.Status.ToString() == "Success")
                {
                    var dataResult = JsonConvert.DeserializeObject<QueryResult<WorkCenter>>(execResult.Data);
                    cbxWorkCenter.Properties.DataSource = dataResult.Collection;
                }
                else
                {
                    MessageBox.Show("查询工作中心失败：" + execResult.Message.MsgContent, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("查询工作中心异常：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            GlobalArgs.WorkCenterID = cbxWorkCenter.EditValue.ToString();
            GlobalArgs.WorkCenterName = cbxWorkCenter.Text;
            this.DialogResult= DialogResult.OK;
        }
    }
}