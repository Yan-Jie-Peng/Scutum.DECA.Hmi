using DevExpress.Office;
using DevExpress.PivotGrid.OLAP;
using DevExpress.XtraBars.Docking2010;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using Newtonsoft.Json;
using Scutum.Hmi.Dtos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Policy;
using System.Windows.Forms;
using static DevExpress.Xpo.Helpers.AssociatedCollectionCriteriaHelper;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Scutum.Hmi
{
    public partial class FormMainEx : DevExpress.XtraEditors.XtraForm
    {
        private bool _IsLoggedIn = false;
        private Timer _Timer;
        private List<WorkOrder> _WorkOrders;

        public DateTime _StartDateTime;
        public DateTime _EndDateTime;

        public string EquipmentID;
        public string EquipmentCode;

        public FormMainEx()
        {
            //如果没有登录，先打开登录窗口
            if (_IsLoggedIn == false)
            {
                FormLogin formLogin = new FormLogin();
                if (formLogin.ShowDialog() == DialogResult.OK)
                {
                    _IsLoggedIn = true;
                }
            }
            //默认进来就是最大化
            this.WindowState = FormWindowState.Maximized;
            //初始化
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            if (_IsLoggedIn == false)
                this.Close();
            else
            {
                //显示时间
                _Timer = new Timer();
                _Timer.Interval = 1000;
                _Timer.Tick += new EventHandler(delegate (object obj, EventArgs arg)
                {
                    lblTime.Invoke(new MethodInvoker(delegate () { lblTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); }));

                });
                _Timer.Enabled = true;
                //显示辅助信息
                ShowAuxInfo();
                //默认进去的第一个界面是生产工单
                tbMain.SelectedItem = tbiWorkOrderExecution;
                //加载基础档案
                cbxOrderStatus.DataSource = EnumHelper.ConvertToEntryList<OrderStatus>();
            }
        }

        private void ShowAuxInfo()
        {
            lblUser.Text = GlobalArgs.UserID == string.Empty ? "未登录" : GlobalArgs.UserName;
            lblWorkCenter.Text = GlobalArgs.WorkCenterID == string.Empty ? "未设定" : GlobalArgs.WorkCenterName;
        }

        /// <summary>
        /// 菜单切换
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tileBar_SelectedItemChanged(object sender, TileItemEventArgs e)
        {
            //跳转到当前选择的页面
            if (e.Item.Name == tbiWorkOrderExecution.Name)
            {
                nvfMain.SelectedPage = nvpWorkOrderExecution;
                LoadWorkOrderExecutionData();
            }
           
        }

        /// <summary>
        /// 加载工单
        /// </summary>
        private void LoadWorkOrderExecutionData()
        {
            try
            {
                if (string.IsNullOrEmpty(GlobalArgs.WorkCenterID))
                {
                    MessageBox.Show("查询生产工单失败：请先选择所在车间", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return;
                }

                //查询条件
                QueryCondition queryCondition = new QueryCondition(new List<QueryFilter>
                {
                    new QueryFilter
                    {
                        FieldName = "SiteID",
                        Operator = QueryFilterOperator.Equals,
                        FieldValues = new List<string>{ GlobalArgs.WorkCenterID }
                    },
                    new QueryFilter
                    {
                        FieldName = "WorkOrderTypeID",
                        Operator = QueryFilterOperator.Equals,
                        FieldValues = new List<string>{ "1" }
                    },
                    new QueryFilter {
                        FieldName  = "OrderStatus",
                        Operator = QueryFilterOperator.Or,
                        FieldValues = new List<string>{ Convert.ToInt32(OrderStatus.Checked).ToString(),
                            Convert.ToInt32(OrderStatus.Execution).ToString(),
                            Convert.ToInt32(OrderStatus.Suspended).ToString()}
                    }
                });
                var postData = JsonConvert.SerializeObject(queryCondition);
                //调用生产工单的查询接口
                var result = HttpHelper.HttpPostDefault(@"api/OrderMgmt/GetWorkOrderList", postData);
                //判断接口返回的值
                var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                if (execResult.Status.ToString() == "Success")
                {
                    var dataResult = JsonConvert.DeserializeObject<QueryResult<WorkOrder>>(execResult.Data);
                    if (_WorkOrders != null)
                        _WorkOrders.Clear();
                    _WorkOrders = dataResult.Collection;
                    gridWorkOrder.DataSource = _WorkOrders;
                }
                else
                {
                    MessageBox.Show("查询生产工单失败：" + execResult.Message.MsgContent, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("查询生产工单异常：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
        }

        private void LoadWorkOrderData(DateTime startTime, DateTime endTime)
        {
            try
            {
                if (string.IsNullOrEmpty(GlobalArgs.WorkCenterID))
                {
                    MessageBox.Show("查询生产工单失败：请先选择所在车间", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return;
                }

                //查询条件
                QueryCondition queryCondition = new QueryCondition(new List<QueryFilter>
                {
                    new QueryFilter
                    {
                        FieldName = "WorkCenterID",
                        Operator = QueryFilterOperator.Equals,
                        FieldValues = new List<string>{ GlobalArgs.WorkCenterID }
                    },
                    new QueryFilter
                    {
                        FieldName = "WorkOrderTypeID",
                        Operator = QueryFilterOperator.Equals,
                        FieldValues = new List<string>{ "1" }
                    },
                    new QueryFilter
                    {
                        FieldName = "OrderDate",
                        Operator = QueryFilterOperator.IsGreaterThan,
                        FieldValues = new List<string>{ startTime.ToString() }
                    },
                    new QueryFilter {
                        FieldName  = "OrderDate",
                        Operator = QueryFilterOperator.IsLessThan,
                        FieldValues = new List<string>{ endTime.ToString() }
                    }
                });
                var postData = JsonConvert.SerializeObject(queryCondition);
                //调用生产工单的查询接口
                var result = HttpHelper.HttpPostDefault(@"api/WorkOrder/GetList", postData);
                //判断接口返回的值
                var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                if (execResult.Status.ToString() == "Success")
                {
                    var dataResult = JsonConvert.DeserializeObject<QueryResult<WorkOrder>>(execResult.Data);

                    //对工单属性进行简单的处理
                    _WorkOrders.Clear();
                    _WorkOrders = dataResult.Collection;
                    gridWorkOrder.DataSource = _WorkOrders;
                }
                else
                {
                    MessageBox.Show("查询生产工单失败：" + execResult.Message.MsgContent, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("查询生产工单异常：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
        }

        private void LockSystem()
        {
            _IsLoggedIn = false;
            //清除登陆信息
            GlobalArgs.UserID = "";
            GlobalArgs.UserCode = "";
            GlobalArgs.UserName = "";
            ShowAuxInfo();
            //锁定按钮
            bpnlWorkOrder.Enabled = false;
        }

        private void UnlockSystem()
        {
            _IsLoggedIn = true;
            ShowAuxInfo();
            //解锁按钮
            bpnlWorkOrder.Enabled = true;
        }

        private void lblWorkCenter_Click(object sender, EventArgs e)
        {
            if (GlobalArgs.UserCode != "admin")
            {
                MessageBox.Show("只有系统管理员可以设定工位机管理车间。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            FormSetWorkCenter formSetWorkCenter = new FormSetWorkCenter();
            if (formSetWorkCenter.ShowDialog() == DialogResult.OK)
                ShowAuxInfo();
        }

        private void lblUser_Click(object sender, EventArgs e)
        {
            //锁定界面
            LockSystem();
            //显示登录窗口
            FormLogin formLogin = new FormLogin();
            if (formLogin.ShowDialog() == DialogResult.OK)
            {
                UnlockSystem();
            }
        }

        private void lblTime_Click(object sender, EventArgs e)
        {

        }

        private void bpnlWorkOrder_ButtonClick(object sender, ButtonEventArgs e)
        {
            //执行相应的操作
            WindowsUIButton windowsUIButton = (WindowsUIButton)e.Button;
            //获取当前选中对象
            WorkOrder workOrder = null;
            if (viewWorkOrder.GetFocusedRow() != null)
                workOrder = viewWorkOrder.GetFocusedRow() as WorkOrder;
            switch (windowsUIButton.Caption)
            {
                case "过滤":
                    FormWoFilter filter = new FormWoFilter();
                    if (filter.ShowDialog() == DialogResult.OK)
                    {
                        _StartDateTime = filter._StartDateTime;
                        _EndDateTime = filter._EndDateTime;

                        LoadWorkOrderData(_StartDateTime, _EndDateTime);
                    }
                    break;
               
                case "打印":
                    //未选中任何生产工单，不做任何处理
                    if (viewWorkOrder.GetFocusedRow() == null)
                        return;
                    //调用打印对话框
                    FormPrintLabel formPrintLabel = new FormPrintLabel(workOrder.Quantity);
                    LabelSetting labelSetting = null;
                    if (formPrintLabel.ShowDialog() == DialogResult.OK)
                        labelSetting = formPrintLabel.LabelSettingItem;
                    //调用打印模板
                    List<WorkOrder> workOrders = new List<WorkOrder>();
                    if (labelSetting != null)
                    {
                        for (int i = 0; i < labelSetting.LabelCount; ++i)
                        {
                            WorkOrder workOrderTemp = new WorkOrder()
                            {
                                OrderNO = workOrder.OrderNO,
                                ProductID = workOrder.ProductID,
                                ProductCode = workOrder.ProductCode,
                                ProductName = workOrder.ProductName,
                                Quantity = labelSetting.LabelQty,
                            };
                            workOrders.Add(workOrderTemp);
                        }
                        if (labelSetting.NeedPrintRemain)
                            workOrders.Add(new WorkOrder()
                            {
                                OrderNO = workOrder.OrderNO,
                                ProductID = workOrder.ProductID,
                                ProductCode = workOrder.ProductCode,
                                ProductName = workOrder.ProductName,
                                Quantity = labelSetting.RemainQty,
                            });
                    }
                    else
                    {
                        workOrders.Add(workOrder);
                    }

                    RptDuplexContainer rptLabel = new RptDuplexContainer();
                    rptLabel.Parameters["PrintUserName"].Value = GlobalArgs.UserName;
                    rptLabel.ShowPrintMarginsWarning = false;
                    rptLabel.DataSource = workOrders;
                    rptLabel.ShowPreview();
                    break;
                case "退出":
                    this.Close();
                    break;
                default:
                    break;
            }
        }

        private void viewWorkOrder_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.FieldName == "OrderStatus")
            {
                Enum orderStatus = Enum.Parse(typeof(OrderStatus), e.CellValue.ToString()) as Enum;
                if (orderStatus != null)
                {
                    OrderStatus os = (OrderStatus)orderStatus;
                    switch (os)
                    {
                        case OrderStatus.Created:
                            e.Appearance.BackColor = System.Drawing.Color.Gray;
                            e.Appearance.ForeColor = System.Drawing.Color.White;
                            break;
                        case OrderStatus.Checked:
                            e.Appearance.BackColor = System.Drawing.Color.Green;
                            e.Appearance.ForeColor = System.Drawing.Color.Black;
                            break;
                        case OrderStatus.Execution:
                            e.Appearance.BackColor = System.Drawing.Color.Yellow;
                            e.Appearance.ForeColor = System.Drawing.Color.Black;
                            break;
                        case OrderStatus.Suspended:
                            e.Appearance.BackColor = System.Drawing.Color.Red;
                            e.Appearance.ForeColor = System.Drawing.Color.White;
                            break;
                        case OrderStatus.Completed:
                        case OrderStatus.Closed:
                            e.Appearance.BackColor = System.Drawing.Color.Blue;
                            e.Appearance.ForeColor = System.Drawing.Color.White;
                            break;
                        default:
                            break;
                    }
                }
            }

            if (e.Column.FieldName == "EquipmentName")
            {
                e.Appearance.BackColor = System.Drawing.Color.Yellow;
                e.Appearance.ForeColor = System.Drawing.Color.Black;
            }

            if (e.Column.FieldName == "CompletionQuantity")
            {
                e.Appearance.BackColor = System.Drawing.Color.Yellow;
                e.Appearance.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void viewWorkOrder_CustomUnboundColumnData(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDataEventArgs e)
        {
            WorkOrder workOrder = e.Row as WorkOrder;
            if (e.Column.FieldName == "Photo")
            {
                try
                {
                    QueryCondition queryCondition = new QueryCondition(new List<QueryFilter>
                    {
                        new QueryFilter
                        {
                            FieldName = "InventoryID",
                            Operator = QueryFilterOperator.Equals,
                            FieldValues = new List<string>{ workOrder.ProductID.ToString() }
                        }
                    });
                    var postData = JsonConvert.SerializeObject(queryCondition);
                    var result = HttpHelper.HttpPostDefault(@"api/Inventory/GetList", postData);
                    var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                    if (execResult != null && execResult.Status.ToString() == "Success")
                    {
                        var invs = JsonConvert.DeserializeObject<QueryResult<Dtos.Inventory>>(execResult.Data).Collection;
                        if (invs != null && invs.Count > 0)
                        {
                            //读取图片路径
                            if (invs[0].InventoryImage != null && invs[0].InventoryImage.Count > 0)
                                workOrder.ImageUrl = GlobalArgs.Host + "Files/" + invs[0].InventoryImage[0].ServerPath.Replace("/Upload/Attachment/", "");
                            else
                            {
                                if (!string.IsNullOrEmpty(invs[0].InventoryTypeIcon))
                                {
                                    workOrder.ImageUrl = GlobalArgs.Host + "DefaultImage/" + invs[0].InventoryTypeIcon;
                                }
                            }
                        }
                    }
                }
                catch { }
                //读取图片
                WebRequest imgRequest = WebRequest.Create(workOrder.ImageUrl);
                HttpWebResponse res;
                try
                {
                    res = (HttpWebResponse)imgRequest.GetResponse();
                }
                catch (WebException ex)
                {
                    res = (HttpWebResponse)ex.Response;
                }
                if (res.StatusCode.ToString() == "OK")
                {
                    System.Drawing.Image downImage = System.Drawing.Image.FromStream(imgRequest.GetResponse().GetResponseStream());
                    e.Value = downImage;
                }
            }
        }

    }
}