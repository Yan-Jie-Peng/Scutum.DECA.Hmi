using Newtonsoft.Json;
using Scutum.Hmi.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Scutum.Hmi
{
    public partial class FormBindEquipment : DevExpress.XtraEditors.XtraForm
    {
        private int Page;
        private List<Equipment> EquipmentList;

        public string EquipmentID;
        public string EquipmentCode;

        public FormBindEquipment()
        {
            InitializeComponent();
        }

        public FormBindEquipment(int page)
        {
            InitializeComponent();
            Page = page;
        }

        private void FormBindEquipment_Load(object sender, EventArgs e)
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
                var result = HttpHelper.HttpPost(GlobalArgs.Host + @"api/Equipment/GetList", postData, "application/json", headers);
                //判断接口返回的值
                var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                if (execResult.Status.ToString() == "Success")
                {
                    var dataResult = JsonConvert.DeserializeObject<QueryResult<Equipment>>(execResult.Data);

                    if (EquipmentList != null)
                        EquipmentList.Clear();

                    EquipmentList = dataResult.Collection;

                    if (Page == 1)
                        EquipmentList = EquipmentList.Where(a => a.EquipmentCode.StartsWith("rcl-")).ToList();
                    else if (Page == 2)
                        EquipmentList = EquipmentList.Where(a => a.EquipmentCode.StartsWith("ls-")).ToList();
                    else if (Page == 3)
                        EquipmentList = EquipmentList.Where(a => a.EquipmentCode.StartsWith("dx-")).ToList();
                    else if (Page == 4)
                        EquipmentList = EquipmentList.Where(a => a.EquipmentCode.StartsWith("ng-")).ToList();
                    else if (Page == 5)
                        EquipmentList = EquipmentList.Where(a => a.EquipmentCode.StartsWith("hs-")).ToList();

                    foreach (var item in EquipmentList)
                    {
                        int startIndex = item.EquipmentCode.LastIndexOf('-') + 1;
                        item.EquipmentCode = item.EquipmentCode.Substring(startIndex, item.EquipmentCode.Length - startIndex);
                    }

                    cbxEquipment.Properties.DataSource = EquipmentList.OrderBy(a => a.EquipmentCode);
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
            EquipmentID = cbxEquipment.EditValue.ToString();
            EquipmentCode = cbxEquipment.Text;
            this.DialogResult = DialogResult.OK;
        }
    }
}