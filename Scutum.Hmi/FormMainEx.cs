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
                cbxLaSiOrderStatus.DataSource = EnumHelper.ConvertToEntryList<OrderStatus>();
                cbxDuXinOrderStatus.DataSource = EnumHelper.ConvertToEntryList<OrderStatus>();
                cbxNianGuOrderStatus.DataSource = EnumHelper.ConvertToEntryList<OrderStatus>();
                cbxHeShengOrderStatus.DataSource = EnumHelper.ConvertToEntryList<OrderStatus>();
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
                //热处理
                nvfMain.SelectedPage = nvpWorkOrderExecution;
                LoadWorkOrderExecutionData();
            }
            else if (e.Item.Name == tbiLaSiWorkOrderExecution.Name)
            {
                //拉丝
                nvfMain.SelectedPage = nvpLaSiWorkOrderExecution;
                LoadLaSiWorkOrderExecutionData();
            }
            else if (e.Item.Name == tbiDuXinWorkOrderExecution.Name)
            {
                //镀锌
                nvfMain.SelectedPage = nvpDuXinWorkOrderExecution;
                LoadDuXinWorkOrderExecutionData();
            }
            else if (e.Item.Name == tbiNianGuWorkOrderExecution.Name)
            {
                //捻股
                nvfMain.SelectedPage = nvpNianGuWorkOrderExecution;
                LoadNianGuWorkOrderExecutionData();
            }
            else if (e.Item.Name == tbiHeShengWorkOrderExecution.Name)
            {
                //合绳
                nvfMain.SelectedPage = nvpHeShengWorkOrderExecution;
                LoadHeShengWorkOrderExecutionData();
            }
        }

        /// <summary>
        /// 热处理工单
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
                var result = HttpHelper.HttpPostDefault(@"api/WorkOrder/GetList", postData);
                //判断接口返回的值
                var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                if (execResult.Status.ToString() == "Success")
                {
                    var dataResult = JsonConvert.DeserializeObject<QueryResult<WorkOrder>>(execResult.Data);

                    //对工单属性进行简单的处理
                    if (_WorkOrders != null)
                        _WorkOrders.Clear();
                    _WorkOrders = dataResult.Collection;
                    if (_WorkOrders != null && _WorkOrders.Count > 0)
                    {
                        foreach (var item in _WorkOrders)
                        {
                            //拆分产品名称ProductName,按照/拆分
                            var invProps = item.ProductName.Split('/');
                            item.ProductProp1 = invProps.Length < 1 ? "" : invProps[0];
                            item.ProductProp2 = invProps.Length < 2 ? "" : invProps[1];
                            item.ProductProp3 = invProps.Length < 3 ? "" : invProps[2];

                            //读取Prop
                            if (item.WorkOrderPropItem != null && item.WorkOrderPropItem.Count > 0)
                            {
                                var items = item.WorkOrderPropItem.ToList();
                                item.OrderProp1 = items.FirstOrDefault(a => a.WorkOrderPropName == "带头根数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "带头根数").WorkOrderPropValue;
                                item.OrderProp2 = items.FirstOrDefault(a => a.WorkOrderPropName == "加热1段") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "加热1段").WorkOrderPropValue;
                                item.OrderProp3 = items.FirstOrDefault(a => a.WorkOrderPropName == "加热2段") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "加热2段").WorkOrderPropValue;
                                item.OrderProp4 = items.FirstOrDefault(a => a.WorkOrderPropName == "加热3段") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "加热3段").WorkOrderPropValue;
                                item.OrderProp5 = items.FirstOrDefault(a => a.WorkOrderPropName == "均热段") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "均热段").WorkOrderPropValue;
                                item.OrderProp6 = items.FirstOrDefault(a => a.WorkOrderPropName == "线温") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "线温").WorkOrderPropValue;
                                item.OrderProp7 = items.FirstOrDefault(a => a.WorkOrderPropName == "铅温") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "铅温").WorkOrderPropValue;
                                item.OrderProp8 = items.FirstOrDefault(a => a.WorkOrderPropName == "车速") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "车速").WorkOrderPropValue;
                            }
                        }
                    }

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

        private void LoadWorkOrderHistoryData(DateTime startTime, DateTime endTime)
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
                    if (_WorkOrders != null && _WorkOrders.Count > 0)
                    {
                        foreach (var item in _WorkOrders)
                        {
                            //拆分产品名称ProductName,按照/拆分
                            var invProps = item.ProductName.Split('/');
                            item.ProductProp1 = invProps.Length < 1 ? "" : invProps[0];
                            item.ProductProp2 = invProps.Length < 2 ? "" : invProps[1];
                            item.ProductProp3 = invProps.Length < 3 ? "" : invProps[2];

                            //读取Prop
                            if (item.WorkOrderPropItem != null && item.WorkOrderPropItem.Count > 0)
                            {
                                var items = item.WorkOrderPropItem.ToList();
                                item.OrderProp1 = items.FirstOrDefault(a => a.WorkOrderPropName == "带头根数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "带头根数").WorkOrderPropValue;
                                item.OrderProp2 = items.FirstOrDefault(a => a.WorkOrderPropName == "加热1段") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "加热1段").WorkOrderPropValue;
                                item.OrderProp3 = items.FirstOrDefault(a => a.WorkOrderPropName == "加热2段") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "加热2段").WorkOrderPropValue;
                                item.OrderProp4 = items.FirstOrDefault(a => a.WorkOrderPropName == "加热3段") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "加热3段").WorkOrderPropValue;
                                item.OrderProp5 = items.FirstOrDefault(a => a.WorkOrderPropName == "均热段") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "均热段").WorkOrderPropValue;
                                item.OrderProp6 = items.FirstOrDefault(a => a.WorkOrderPropName == "线温") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "线温").WorkOrderPropValue;
                                item.OrderProp7 = items.FirstOrDefault(a => a.WorkOrderPropName == "铅温") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "铅温").WorkOrderPropValue;
                                item.OrderProp8 = items.FirstOrDefault(a => a.WorkOrderPropName == "车速") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "车速").WorkOrderPropValue;
                            }
                        }
                    }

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

        /// <summary>
        /// 拉丝工单
        /// </summary>
        private void LoadLaSiWorkOrderExecutionData()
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
                        FieldValues = new List<string>{ "3" }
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
                var result = HttpHelper.HttpPostDefault(@"api/WorkOrder/GetList", postData);
                //判断接口返回的值
                var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                if (execResult.Status.ToString() == "Success")
                {
                    var dataResult = JsonConvert.DeserializeObject<QueryResult<WorkOrder>>(execResult.Data);

                    //对工单属性进行简单的处理
                    if (_WorkOrders != null)
                        _WorkOrders.Clear();
                    _WorkOrders = dataResult.Collection;
                    if (_WorkOrders != null && _WorkOrders.Count > 0)
                    {
                        foreach (var item in _WorkOrders)
                        {
                            //拆分产品名称MOProductName,按照/拆分
                            var moInvProps = item.MOProductName.Split('/');
                            item.ProductProp1 = moInvProps.Length < 1 ? "" : moInvProps[0];
                            item.ProductProp2 = moInvProps.Length < 2 ? "" : moInvProps[1];
                            item.ProductProp4 = moInvProps.Length < 3 ? "" : moInvProps[2];
                            item.ProductProp3 = moInvProps.Length < 4 ? "" : moInvProps[3];

                            //拆分产品名称ProductName,按照/拆分
                            var invProps = item.ProductName.Split('/');
                            item.ProductProp6 = invProps.Length < 1 ? "" : invProps[0];
                            item.ProductProp5 = invProps.Length < 3 ? "" : invProps[2];

                            //读取Prop
                            if (item.WorkOrderPropItem != null && item.WorkOrderPropItem.Count > 0)
                            {
                                var items = item.WorkOrderPropItem.ToList();
                                item.OrderProp1 = items.FirstOrDefault(a => a.WorkOrderPropName == "票号") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "票号").WorkOrderPropValue;
                                item.OrderProp2 = items.FirstOrDefault(a => a.WorkOrderPropName == "原料") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "原料").WorkOrderPropValue;
                                item.OrderProp3 = items.FirstOrDefault(a => a.WorkOrderPropName == "原料产地") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "原料产地").WorkOrderPropValue;
                                item.OrderProp4 = items.FirstOrDefault(a => a.WorkOrderPropName == "直供轮") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "直供轮").WorkOrderPropValue;
                                item.OrderProp5 = items.FirstOrDefault(a => a.WorkOrderPropName == "轮数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "轮数").WorkOrderPropValue;
                                item.OrderProp6 = items.FirstOrDefault(a => a.WorkOrderPropName == "米长") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "米长").WorkOrderPropValue;
                                item.OrderProp7 = items.FirstOrDefault(a => a.WorkOrderPropName == "单轮重量") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "单轮重量").WorkOrderPropValue;
                                item.OrderProp8 = items.FirstOrDefault(a => a.WorkOrderPropName == "钢丝号") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "钢丝号").WorkOrderPropValue;
                                item.OrderProp9 = items.FirstOrDefault(a => a.WorkOrderPropName == "总米长") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "总米长").WorkOrderPropValue;
                                item.OrderProp10 = items.FirstOrDefault(a => a.WorkOrderPropName == "复绕轮数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "复绕轮数").WorkOrderPropValue;
                                item.OrderProp11 = items.FirstOrDefault(a => a.WorkOrderPropName == "单重") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "单重").WorkOrderPropValue;
                                item.OrderProp12 = items.FirstOrDefault(a => a.WorkOrderPropName == "镀后强度") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "镀后强度").WorkOrderPropValue;
                                item.OrderProp13 = items.FirstOrDefault(a => a.WorkOrderPropName == "韧性") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "韧性").WorkOrderPropValue;
                                item.OrderProp14 = items.FirstOrDefault(a => a.WorkOrderPropName == "公差上限") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "公差上限").WorkOrderPropValue;
                                item.OrderProp15 = items.FirstOrDefault(a => a.WorkOrderPropName == "公差下限") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "公差下限").WorkOrderPropValue;
                            }
                        }
                    }

                    gridLaSiWorkOrder.DataSource = _WorkOrders;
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

        private void LoadLaSiWorkOrderHistoryData(DateTime startTime, DateTime endTime)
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
                        FieldValues = new List<string>{ "3" }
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
                    if (_WorkOrders != null && _WorkOrders.Count > 0)
                    {
                        foreach (var item in _WorkOrders)
                        {
                            //拆分产品名称MOProductName,按照/拆分
                            var moInvProps = item.MOProductName.Split('/');
                            item.ProductProp1 = moInvProps.Length < 1 ? "" : moInvProps[0];
                            item.ProductProp2 = moInvProps.Length < 2 ? "" : moInvProps[1];
                            item.ProductProp4 = moInvProps.Length < 3 ? "" : moInvProps[2];
                            item.ProductProp3 = moInvProps.Length < 4 ? "" : moInvProps[3];

                            //拆分产品名称ProductName,按照/拆分
                            var invProps = item.ProductName.Split('/');
                            item.ProductProp6 = invProps.Length < 1 ? "" : invProps[0];
                            item.ProductProp5 = invProps.Length < 3 ? "" : invProps[2];

                            //读取Prop
                            if (item.WorkOrderPropItem != null && item.WorkOrderPropItem.Count > 0)
                            {
                                var items = item.WorkOrderPropItem.ToList();
                                item.OrderProp1 = items.FirstOrDefault(a => a.WorkOrderPropName == "票号") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "票号").WorkOrderPropValue;
                                item.OrderProp2 = items.FirstOrDefault(a => a.WorkOrderPropName == "原料") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "原料").WorkOrderPropValue;
                                item.OrderProp3 = items.FirstOrDefault(a => a.WorkOrderPropName == "原料产地") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "原料产地").WorkOrderPropValue;
                                item.OrderProp4 = items.FirstOrDefault(a => a.WorkOrderPropName == "直供轮") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "直供轮").WorkOrderPropValue;
                                item.OrderProp5 = items.FirstOrDefault(a => a.WorkOrderPropName == "轮数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "轮数").WorkOrderPropValue;
                                item.OrderProp6 = items.FirstOrDefault(a => a.WorkOrderPropName == "米长") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "米长").WorkOrderPropValue;
                                item.OrderProp7 = items.FirstOrDefault(a => a.WorkOrderPropName == "单轮重量") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "单轮重量").WorkOrderPropValue;
                                item.OrderProp8 = items.FirstOrDefault(a => a.WorkOrderPropName == "钢丝号") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "钢丝号").WorkOrderPropValue;
                                item.OrderProp9 = items.FirstOrDefault(a => a.WorkOrderPropName == "总米长") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "总米长").WorkOrderPropValue;
                                item.OrderProp10 = items.FirstOrDefault(a => a.WorkOrderPropName == "复绕轮数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "复绕轮数").WorkOrderPropValue;
                                item.OrderProp11 = items.FirstOrDefault(a => a.WorkOrderPropName == "单重") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "单重").WorkOrderPropValue;
                                item.OrderProp12 = items.FirstOrDefault(a => a.WorkOrderPropName == "镀后强度") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "镀后强度").WorkOrderPropValue;
                                item.OrderProp13 = items.FirstOrDefault(a => a.WorkOrderPropName == "韧性") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "韧性").WorkOrderPropValue;
                                item.OrderProp14 = items.FirstOrDefault(a => a.WorkOrderPropName == "公差上限") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "公差上限").WorkOrderPropValue;
                                item.OrderProp15 = items.FirstOrDefault(a => a.WorkOrderPropName == "公差下限") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "公差下限").WorkOrderPropValue;
                            }
                        }
                    }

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

        /// <summary>
        /// 镀锌工单
        /// </summary>
        private void LoadDuXinWorkOrderExecutionData()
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
                        FieldValues = new List<string>{ "4" }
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
                var result = HttpHelper.HttpPostDefault(@"api/WorkOrder/GetList", postData);
                //判断接口返回的值
                var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                if (execResult.Status.ToString() == "Success")
                {
                    var dataResult = JsonConvert.DeserializeObject<QueryResult<WorkOrder>>(execResult.Data);

                    //对工单属性进行简单的处理
                    if (_WorkOrders != null)
                        _WorkOrders.Clear();
                    _WorkOrders = dataResult.Collection;
                    if (_WorkOrders != null && _WorkOrders.Count > 0)
                    {
                        foreach (var item in _WorkOrders)
                        {
                            //拆分产品名称MOProductName,按照/拆分
                            var moInvProps = item.MOProductName.Split('/');
                            item.ProductProp1 = moInvProps.Length < 1 ? "" : moInvProps[0];
                            item.ProductProp2 = moInvProps.Length < 2 ? "" : moInvProps[1];
                            item.ProductProp4 = moInvProps.Length < 3 ? "" : moInvProps[2];
                            item.ProductProp3 = moInvProps.Length < 4 ? "" : moInvProps[3];

                            //拆分产品名称ProductName,按照/拆分
                            var invProps = item.ProductName.Split('/');
                            item.ProductProp6 = invProps.Length < 1 ? "" : invProps[0];
                            item.ProductProp5 = invProps.Length < 3 ? "" : invProps[2];

                            //读取Prop
                            if (item.WorkOrderPropItem != null && item.WorkOrderPropItem.Count > 0)
                            {
                                var items = item.WorkOrderPropItem.ToList();
                                item.OrderProp1 = items.FirstOrDefault(a => a.WorkOrderPropName == "票号") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "票号").WorkOrderPropValue;
                                item.OrderProp2 = items.FirstOrDefault(a => a.WorkOrderPropName == "原料") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "原料").WorkOrderPropValue;
                                item.OrderProp3 = items.FirstOrDefault(a => a.WorkOrderPropName == "原料产地") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "原料产地").WorkOrderPropValue;
                                item.OrderProp4 = items.FirstOrDefault(a => a.WorkOrderPropName == "直供轮") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "直供轮").WorkOrderPropValue;
                                item.OrderProp5 = items.FirstOrDefault(a => a.WorkOrderPropName == "轮数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "轮数").WorkOrderPropValue;
                                item.OrderProp6 = items.FirstOrDefault(a => a.WorkOrderPropName == "米长") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "米长").WorkOrderPropValue;
                                item.OrderProp7 = items.FirstOrDefault(a => a.WorkOrderPropName == "单轮重量") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "单轮重量").WorkOrderPropValue;
                                item.OrderProp8 = items.FirstOrDefault(a => a.WorkOrderPropName == "钢丝号") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "钢丝号").WorkOrderPropValue;
                                item.OrderProp10 = items.FirstOrDefault(a => a.WorkOrderPropName == "韧性") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "韧性").WorkOrderPropValue;
                                item.OrderProp11 = items.FirstOrDefault(a => a.WorkOrderPropName == "复饶轮数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "复饶轮数").WorkOrderPropValue;
                                item.OrderProp12 = items.FirstOrDefault(a => a.WorkOrderPropName == "总米长") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "总米长").WorkOrderPropValue;
                                item.OrderProp13 = items.FirstOrDefault(a => a.WorkOrderPropName == "单重") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "单重").WorkOrderPropValue;
                                item.OrderProp14 = items.FirstOrDefault(a => a.WorkOrderPropName == "镀后强度") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "镀后强度").WorkOrderPropValue;
                            }
                        }
                    }

                    gridDuXinWorkOrder.DataSource = _WorkOrders;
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

        private void LoadDuXinWorkOrderHistoryData(DateTime startTime, DateTime endTime)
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
                        FieldValues = new List<string>{ "4" }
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
                    if (_WorkOrders != null && _WorkOrders.Count > 0)
                    {
                        foreach (var item in _WorkOrders)
                        {
                            //拆分产品名称MOProductName,按照/拆分
                            var moInvProps = item.MOProductName.Split('/');
                            item.ProductProp1 = moInvProps.Length < 1 ? "" : moInvProps[0];
                            item.ProductProp2 = moInvProps.Length < 2 ? "" : moInvProps[1];
                            item.ProductProp4 = moInvProps.Length < 3 ? "" : moInvProps[2];
                            item.ProductProp3 = moInvProps.Length < 4 ? "" : moInvProps[3];

                            //拆分产品名称ProductName,按照/拆分
                            var invProps = item.ProductName.Split('/');
                            item.ProductProp6 = invProps.Length < 1 ? "" : invProps[0];
                            item.ProductProp5 = invProps.Length < 3 ? "" : invProps[2];

                            //读取Prop
                            if (item.WorkOrderPropItem != null && item.WorkOrderPropItem.Count > 0)
                            {
                                var items = item.WorkOrderPropItem.ToList();
                                item.OrderProp1 = items.FirstOrDefault(a => a.WorkOrderPropName == "票号") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "票号").WorkOrderPropValue;
                                item.OrderProp2 = items.FirstOrDefault(a => a.WorkOrderPropName == "原料") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "原料").WorkOrderPropValue;
                                item.OrderProp3 = items.FirstOrDefault(a => a.WorkOrderPropName == "原料产地") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "原料产地").WorkOrderPropValue;
                                item.OrderProp4 = items.FirstOrDefault(a => a.WorkOrderPropName == "直供轮") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "直供轮").WorkOrderPropValue;
                                item.OrderProp5 = items.FirstOrDefault(a => a.WorkOrderPropName == "轮数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "轮数").WorkOrderPropValue;
                                item.OrderProp6 = items.FirstOrDefault(a => a.WorkOrderPropName == "米长") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "米长").WorkOrderPropValue;
                                item.OrderProp7 = items.FirstOrDefault(a => a.WorkOrderPropName == "单轮重量") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "单轮重量").WorkOrderPropValue;
                                item.OrderProp8 = items.FirstOrDefault(a => a.WorkOrderPropName == "钢丝号") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "钢丝号").WorkOrderPropValue;
                                item.OrderProp10 = items.FirstOrDefault(a => a.WorkOrderPropName == "韧性") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "韧性").WorkOrderPropValue;
                                item.OrderProp11 = items.FirstOrDefault(a => a.WorkOrderPropName == "复饶轮数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "复饶轮数").WorkOrderPropValue;
                                item.OrderProp12 = items.FirstOrDefault(a => a.WorkOrderPropName == "总米长") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "总米长").WorkOrderPropValue;
                                item.OrderProp13 = items.FirstOrDefault(a => a.WorkOrderPropName == "单重") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "单重").WorkOrderPropValue;
                                item.OrderProp14 = items.FirstOrDefault(a => a.WorkOrderPropName == "镀后强度") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "镀后强度").WorkOrderPropValue;
                            }
                        }
                    }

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

        /// <summary>
        /// 捻股工单
        /// </summary>
        private void LoadNianGuWorkOrderExecutionData()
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
                        FieldValues = new List<string>{ "5" }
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
                var result = HttpHelper.HttpPostDefault(@"api/WorkOrder/GetList", postData);
                //判断接口返回的值
                var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                if (execResult.Status.ToString() == "Success")
                {
                    var dataResult = JsonConvert.DeserializeObject<QueryResult<WorkOrder>>(execResult.Data);

                    //对工单属性进行简单的处理
                    if (_WorkOrders != null)
                        _WorkOrders.Clear();
                    _WorkOrders = dataResult.Collection;
                    if (_WorkOrders != null && _WorkOrders.Count > 0)
                    {
                        foreach (var item in _WorkOrders)
                        {
                            //拆分产品名称MOProductName,按照/拆分
                            var invProps = item.ProductName.Split('/');
                            item.ProductProp1 = invProps.Length < 1 ? "" : invProps[0];
                            item.ProductProp2 = invProps.Length < 2 ? "" : invProps[1];
                            item.ProductProp4 = invProps.Length < 3 ? "" : invProps[2];
                            item.ProductProp3 = invProps.Length < 4 ? "" : invProps[3];

                            //读取Prop
                            if (item.WorkOrderPropItem != null && item.WorkOrderPropItem.Count > 0)
                            {
                                var items = item.WorkOrderPropItem.ToList();
                                item.OrderProp1 = items.FirstOrDefault(a => a.WorkOrderPropName == "米长") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "米长").WorkOrderPropValue;
                                item.OrderProp2 = items.FirstOrDefault(a => a.WorkOrderPropName == "单重") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "单重").WorkOrderPropValue;
                                item.OrderProp3 = items.FirstOrDefault(a => a.WorkOrderPropName == "订货单位") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "订货单位").WorkOrderPropValue;
                                item.OrderProp4 = items.FirstOrDefault(a => a.WorkOrderPropName == "件数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "件数").WorkOrderPropValue;
                                item.OrderProp5 = items.FirstOrDefault(a => a.WorkOrderPropName == "重量") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "重量").WorkOrderPropValue;
                                item.OrderProp6 = items.FirstOrDefault(a => a.WorkOrderPropName == "捻法") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "捻法").WorkOrderPropValue;
                                item.OrderProp7 = items.FirstOrDefault(a => a.WorkOrderPropName == "合同交货日期") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "合同交货日期").WorkOrderPropValue;
                                item.OrderProp8 = items.FirstOrDefault(a => a.WorkOrderPropName == "制造号码") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "制造号码").WorkOrderPropValue;
                                item.OrderProp9 = items.FirstOrDefault(a => a.WorkOrderPropName == "实际交货日期") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "实际交货日期").WorkOrderPropValue;
                                item.OrderProp10 = items.FirstOrDefault(a => a.WorkOrderPropName == "到达日期") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "到达日期").WorkOrderPropValue;
                                item.OrderProp11 = items.FirstOrDefault(a => a.WorkOrderPropName == "生产区域") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "生产区域").WorkOrderPropValue;
                                item.OrderProp12 = items.FirstOrDefault(a => a.WorkOrderPropName == "提报时间") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "提报时间").WorkOrderPropValue;
                                item.OrderProp13 = items.FirstOrDefault(a => a.WorkOrderPropName == "合同号") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "合同号").WorkOrderPropValue;
                                item.OrderProp14 = items.FirstOrDefault(a => a.WorkOrderPropName == "股长") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "股长").WorkOrderPropValue;
                                item.OrderProp15 = items.FirstOrDefault(a => a.WorkOrderPropName == "股数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "股数").WorkOrderPropValue;
                            }
                        }
                    }

                    gridNianGuWorkOrder.DataSource = _WorkOrders;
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

        private void LoadNianGuWorkOrderHistoryData(DateTime startTime, DateTime endTime)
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
                        FieldValues = new List<string>{ "5" }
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
                    if (_WorkOrders != null && _WorkOrders.Count > 0)
                    {
                        foreach (var item in _WorkOrders)
                        {
                            //拆分产品名称MOProductName,按照/拆分
                            var invProps = item.ProductName.Split('/');
                            item.ProductProp1 = invProps.Length < 1 ? "" : invProps[0];
                            item.ProductProp2 = invProps.Length < 2 ? "" : invProps[1];
                            item.ProductProp4 = invProps.Length < 3 ? "" : invProps[2];
                            item.ProductProp3 = invProps.Length < 4 ? "" : invProps[3];

                            //读取Prop
                            if (item.WorkOrderPropItem != null && item.WorkOrderPropItem.Count > 0)
                            {
                                var items = item.WorkOrderPropItem.ToList();
                                item.OrderProp1 = items.FirstOrDefault(a => a.WorkOrderPropName == "米长") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "米长").WorkOrderPropValue;
                                item.OrderProp2 = items.FirstOrDefault(a => a.WorkOrderPropName == "单重") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "单重").WorkOrderPropValue;
                                item.OrderProp3 = items.FirstOrDefault(a => a.WorkOrderPropName == "订货单位") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "订货单位").WorkOrderPropValue;
                                item.OrderProp4 = items.FirstOrDefault(a => a.WorkOrderPropName == "件数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "件数").WorkOrderPropValue;
                                item.OrderProp5 = items.FirstOrDefault(a => a.WorkOrderPropName == "重量") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "重量").WorkOrderPropValue;
                                item.OrderProp6 = items.FirstOrDefault(a => a.WorkOrderPropName == "捻法") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "捻法").WorkOrderPropValue;
                                item.OrderProp7 = items.FirstOrDefault(a => a.WorkOrderPropName == "合同交货日期") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "合同交货日期").WorkOrderPropValue;
                                item.OrderProp8 = items.FirstOrDefault(a => a.WorkOrderPropName == "制造号码") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "制造号码").WorkOrderPropValue;
                                item.OrderProp9 = items.FirstOrDefault(a => a.WorkOrderPropName == "实际交货日期") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "实际交货日期").WorkOrderPropValue;
                                item.OrderProp10 = items.FirstOrDefault(a => a.WorkOrderPropName == "到达日期") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "到达日期").WorkOrderPropValue;
                                item.OrderProp11 = items.FirstOrDefault(a => a.WorkOrderPropName == "生产区域") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "生产区域").WorkOrderPropValue;
                                item.OrderProp12 = items.FirstOrDefault(a => a.WorkOrderPropName == "提报时间") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "提报时间").WorkOrderPropValue;
                                item.OrderProp13 = items.FirstOrDefault(a => a.WorkOrderPropName == "合同号") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "合同号").WorkOrderPropValue;
                                item.OrderProp14 = items.FirstOrDefault(a => a.WorkOrderPropName == "股长") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "股长").WorkOrderPropValue;
                                item.OrderProp15 = items.FirstOrDefault(a => a.WorkOrderPropName == "股数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "股数").WorkOrderPropValue;
                            }
                        }
                    }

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

        /// <summary>
        /// 合绳工单
        /// </summary>
        private void LoadHeShengWorkOrderExecutionData()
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
                        FieldValues = new List<string>{ "6" }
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
                var result = HttpHelper.HttpPostDefault(@"api/WorkOrder/GetList", postData);
                //判断接口返回的值
                var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                if (execResult.Status.ToString() == "Success")
                {
                    var dataResult = JsonConvert.DeserializeObject<QueryResult<WorkOrder>>(execResult.Data);

                    //对工单属性进行简单的处理
                    if (_WorkOrders != null)
                        _WorkOrders.Clear();
                    _WorkOrders = dataResult.Collection;
                    if (_WorkOrders != null && _WorkOrders.Count > 0)
                    {
                        foreach (var item in _WorkOrders)
                        {
                            //拆分产品名称MOProductName,按照/拆分
                            var invProps = item.ProductName.Split('/');
                            item.ProductProp1 = invProps.Length < 1 ? "" : invProps[0];
                            item.ProductProp2 = invProps.Length < 2 ? "" : invProps[1];
                            item.ProductProp4 = invProps.Length < 3 ? "" : invProps[2];
                            item.ProductProp3 = invProps.Length < 4 ? "" : invProps[3];

                            //读取Prop
                            if (item.WorkOrderPropItem != null && item.WorkOrderPropItem.Count > 0)
                            {
                                var items = item.WorkOrderPropItem.ToList();
                                item.OrderProp1 = items.FirstOrDefault(a => a.WorkOrderPropName == "米长") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "米长").WorkOrderPropValue;
                                item.OrderProp2 = items.FirstOrDefault(a => a.WorkOrderPropName == "单重") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "单重").WorkOrderPropValue;
                                item.OrderProp3 = items.FirstOrDefault(a => a.WorkOrderPropName == "订货单位") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "订货单位").WorkOrderPropValue;
                                item.OrderProp4 = items.FirstOrDefault(a => a.WorkOrderPropName == "件数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "件数").WorkOrderPropValue;
                                item.OrderProp5 = items.FirstOrDefault(a => a.WorkOrderPropName == "重量") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "重量").WorkOrderPropValue;
                                item.OrderProp6 = items.FirstOrDefault(a => a.WorkOrderPropName == "捻法") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "捻法").WorkOrderPropValue;
                                item.OrderProp7 = items.FirstOrDefault(a => a.WorkOrderPropName == "合同交货日期") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "合同交货日期").WorkOrderPropValue;
                                item.OrderProp8 = items.FirstOrDefault(a => a.WorkOrderPropName == "制造号码") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "制造号码").WorkOrderPropValue;
                                item.OrderProp9 = items.FirstOrDefault(a => a.WorkOrderPropName == "实际交货日期") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "实际交货日期").WorkOrderPropValue;
                                item.OrderProp10 = items.FirstOrDefault(a => a.WorkOrderPropName == "到达日期") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "到达日期").WorkOrderPropValue;
                                item.OrderProp11 = items.FirstOrDefault(a => a.WorkOrderPropName == "生产区域") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "生产区域").WorkOrderPropValue;
                                item.OrderProp12 = items.FirstOrDefault(a => a.WorkOrderPropName == "提报时间") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "提报时间").WorkOrderPropValue;
                                item.OrderProp13 = items.FirstOrDefault(a => a.WorkOrderPropName == "合同号") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "合同号").WorkOrderPropValue;
                            }
                        }
                    }

                    gridHeShengWorkOrder.DataSource = _WorkOrders;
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

        private void LoadHeShengWorkOrderHistoryData(DateTime startTime, DateTime endTime)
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
                        FieldValues = new List<string>{ "6" }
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
                    if (_WorkOrders != null && _WorkOrders.Count > 0)
                    {
                        foreach (var item in _WorkOrders)
                        {
                            //拆分产品名称MOProductName,按照/拆分
                            var invProps = item.ProductName.Split('/');
                            item.ProductProp1 = invProps.Length < 1 ? "" : invProps[0];
                            item.ProductProp2 = invProps.Length < 2 ? "" : invProps[1];
                            item.ProductProp4 = invProps.Length < 3 ? "" : invProps[2];
                            item.ProductProp3 = invProps.Length < 4 ? "" : invProps[3];

                            //读取Prop
                            if (item.WorkOrderPropItem != null && item.WorkOrderPropItem.Count > 0)
                            {
                                var items = item.WorkOrderPropItem.ToList();
                                item.OrderProp1 = items.FirstOrDefault(a => a.WorkOrderPropName == "米长") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "米长").WorkOrderPropValue;
                                item.OrderProp2 = items.FirstOrDefault(a => a.WorkOrderPropName == "单重") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "单重").WorkOrderPropValue;
                                item.OrderProp3 = items.FirstOrDefault(a => a.WorkOrderPropName == "订货单位") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "订货单位").WorkOrderPropValue;
                                item.OrderProp4 = items.FirstOrDefault(a => a.WorkOrderPropName == "件数") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "件数").WorkOrderPropValue;
                                item.OrderProp5 = items.FirstOrDefault(a => a.WorkOrderPropName == "重量") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "重量").WorkOrderPropValue;
                                item.OrderProp6 = items.FirstOrDefault(a => a.WorkOrderPropName == "捻法") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "捻法").WorkOrderPropValue;
                                item.OrderProp7 = items.FirstOrDefault(a => a.WorkOrderPropName == "合同交货日期") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "合同交货日期").WorkOrderPropValue;
                                item.OrderProp8 = items.FirstOrDefault(a => a.WorkOrderPropName == "制造号码") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "制造号码").WorkOrderPropValue;
                                item.OrderProp9 = items.FirstOrDefault(a => a.WorkOrderPropName == "实际交货日期") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "实际交货日期").WorkOrderPropValue;
                                item.OrderProp10 = items.FirstOrDefault(a => a.WorkOrderPropName == "到达日期") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "到达日期").WorkOrderPropValue;
                                item.OrderProp11 = items.FirstOrDefault(a => a.WorkOrderPropName == "生产区域") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "生产区域").WorkOrderPropValue;
                                item.OrderProp12 = items.FirstOrDefault(a => a.WorkOrderPropName == "提报时间") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "提报时间").WorkOrderPropValue;
                                item.OrderProp13 = items.FirstOrDefault(a => a.WorkOrderPropName == "合同号") == null ? "" : items.FirstOrDefault(a => a.WorkOrderPropName == "合同号").WorkOrderPropValue;
                            }
                        }
                    }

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

        #region 热处理工单

        /// <summary>
        /// 热处理工单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
                case "数据刷新":
                    var id = 0;
                    if (viewWorkOrder.GetFocusedRowCellValue("WorkOrderID") != null)
                    {
                        id = Convert.ToInt32(viewWorkOrder.GetFocusedRowCellValue("WorkOrderID"));
                    }

                    LoadWorkOrderExecutionData();

                    if (id > 0)
                    {
                        for (int i = 0; i < viewWorkOrder.DataRowCount; i++)
                        {
                            object cellValue = viewWorkOrder.GetRowCellValue(i, "WorkOrderID");
                            if (cellValue != null && cellValue.ToString() == id.ToString())
                            {
                                int rowIndex = i;
                                viewWorkOrder.FocusedRowHandle = rowIndex;
                                break;
                            }
                        }
                    }
                    break;
                case "历史查找":
                    FormWoFilter filter = new FormWoFilter();
                    if (filter.ShowDialog() == DialogResult.OK)
                    {
                        _StartDateTime = filter._StartDateTime;
                        _EndDateTime = filter._EndDateTime;

                        LoadWorkOrderHistoryData(_StartDateTime, _EndDateTime);
                    }
                    break;
                case "绑定设备":
                    //未选中任何生产工单，不做任何处理
                    if (viewWorkOrder.GetFocusedRow() == null) return;
                    FormBindEquipment bindEquipment = new FormBindEquipment(1);
                    if (bindEquipment.ShowDialog() == DialogResult.OK)
                    {
                        EquipmentID = bindEquipment.EquipmentID;
                        EquipmentCode = bindEquipment.EquipmentCode;

                        try
                        {
                            var workOrderID = viewWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                            var operatorID = ConfigurationManager.AppSettings["UserID"];
                            //调用生产工单的启动接口
                            var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/BindEquipment?id=" + workOrderID + "&equipmentId=" + EquipmentID + "&operatorID=" + operatorID);
                            //判断接口返回的值
                            var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                            if (execResult.Status.ToString() != "Success")
                                throw new Exception(execResult.Message.MsgContent);
                        }
                        catch (System.Exception ex)
                        {
                            MessageBox.Show("启动生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    break;
                case "启动":
                    //未选中任何生产工单，不做任何处理
                    if (viewWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogStartResult = MessageBox.Show("是否确定启动当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogStartResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为审核
                    if (viewWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Checked).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是等待状态，不允许启动，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的启动接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Start?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("启动生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "暂停":
                    //未选中任何生产工单，不做任何处理
                    if (viewWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogSuspendResult = MessageBox.Show("是否确定暂停当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogSuspendResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为执行
                    if (viewWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Execution).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是执行状态，不允许暂停，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的暂停接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Suspend?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("暂停生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "恢复":
                    if (viewWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogResumeResult = MessageBox.Show("是否确定恢复当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogResumeResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为220
                    if (viewWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Suspended).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是暂停状态，不允许恢复，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的恢复接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Resume?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("恢复生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "报工报产":
                    if (viewWorkOrder.GetFocusedRow() == null) return;
                    if (viewWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Execution).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是执行状态，不允许报产，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    FormWoOutputList workOrderOutput = new FormWoOutputList(1, workOrder);
                    workOrderOutput.ShowDialog();
                    break;
                case "完工关闭":
                    if (viewWorkOrder.GetFocusedRow() == null) return;
                    DialogResult dialogCloseResult = MessageBox.Show("是否确定关闭当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogCloseResult != DialogResult.Yes)
                        return;
                    try
                    {
                        var workOrderID = viewWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的恢复接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Complete?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("关闭生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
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

                    RptLabel rptLabel = new RptLabel();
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

        /// <summary>
        /// 热处理工单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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

            if (e.Column.FieldName == "ProductProp1")
            {
                e.Appearance.BackColor = System.Drawing.Color.Yellow;
                e.Appearance.ForeColor = System.Drawing.Color.Black;
            }

            if (e.Column.FieldName == "ProductProp2")
            {
                e.Appearance.BackColor = System.Drawing.Color.Yellow;
                e.Appearance.ForeColor = System.Drawing.Color.Black;
            }

            if (e.Column.FieldName == "ProductProp3")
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

        /// <summary>
        /// 热处理工单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
                            //读取Prop
                            //if (invs[0].InventoryPropItem != null)
                            //{
                            //    var items = invs[0].InventoryPropItem.ToList();
                            //    workOrder.ProductProp1 = items.Count < 1 ? string.Empty : items[0].InventoryPropValue;
                            //    workOrder.ProductProp2 = items.Count < 2 ? string.Empty : items[1].InventoryPropValue;
                            //    workOrder.ProductProp3 = items.Count < 3 ? string.Empty : items[2].InventoryPropValue;
                            //    workOrder.ProductProp4 = items.Count < 4 ? string.Empty : items[3].InventoryPropValue;
                            //    workOrder.ProductProp5 = items.Count < 5 ? string.Empty : items[4].InventoryPropValue;
                            //    workOrder.ProductProp6 = items.Count < 6 ? string.Empty : items[5].InventoryPropValue;
                            //}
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

        #endregion

        #region 拉丝工单

        /// <summary>
        /// 拉丝工单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bpnlLaSiWorkOrder_ButtonClick(object sender, ButtonEventArgs e)
        {
            //执行相应的操作
            WindowsUIButton windowsUIButton = (WindowsUIButton)e.Button;
            //获取当前选中对象
            WorkOrder workOrder = null;
            if (viewLaSiWorkOrder.GetFocusedRow() != null)
                workOrder = viewLaSiWorkOrder.GetFocusedRow() as WorkOrder;
            switch (windowsUIButton.Caption)
            {
                case "数据刷新":
                    var id = 0;
                    if (viewLaSiWorkOrder.GetFocusedRowCellValue("WorkOrderID") != null)
                    {
                        id = Convert.ToInt32(viewLaSiWorkOrder.GetFocusedRowCellValue("WorkOrderID"));
                    }

                    LoadLaSiWorkOrderExecutionData();

                    if (id > 0)
                    {
                        for (int i = 0; i < viewLaSiWorkOrder.DataRowCount; i++)
                        {
                            object cellValue = viewLaSiWorkOrder.GetRowCellValue(i, "WorkOrderID");
                            if (cellValue != null && cellValue.ToString() == id.ToString())
                            {
                                int rowIndex = i;
                                viewLaSiWorkOrder.FocusedRowHandle = rowIndex;
                                break;
                            }
                        }
                    }
                    break;
                case "历史查找":
                    FormWoFilter filter = new FormWoFilter();
                    if (filter.ShowDialog() == DialogResult.OK)
                    {
                        _StartDateTime = filter._StartDateTime;
                        _EndDateTime = filter._EndDateTime;

                        LoadLaSiWorkOrderHistoryData(_StartDateTime, _EndDateTime);
                    }
                    break;
                case "绑定设备":
                    //未选中任何生产工单，不做任何处理
                    if (viewLaSiWorkOrder.GetFocusedRow() == null) return;
                    FormBindEquipment bindEquipment = new FormBindEquipment(2);
                    if (bindEquipment.ShowDialog() == DialogResult.OK)
                    {
                        EquipmentID = bindEquipment.EquipmentID;
                        EquipmentCode = bindEquipment.EquipmentCode;

                        try
                        {
                            var workOrderID = viewLaSiWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                            var operatorID = ConfigurationManager.AppSettings["UserID"];
                            //调用生产工单的启动接口
                            var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/BindEquipment?id=" + workOrderID + "&equipmentId=" + EquipmentID + "&operatorID=" + operatorID);
                            //判断接口返回的值
                            var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                            if (execResult.Status.ToString() != "Success")
                                throw new Exception(execResult.Message.MsgContent);
                        }
                        catch (System.Exception ex)
                        {
                            MessageBox.Show("启动生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    break;
                case "启动":
                    //未选中任何生产工单，不做任何处理
                    if (viewLaSiWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogStartResult = MessageBox.Show("是否确定启动当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogStartResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为审核
                    if (viewLaSiWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Checked).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是等待状态，不允许启动，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewLaSiWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的启动接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Start?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("启动生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "暂停":
                    //未选中任何生产工单，不做任何处理
                    if (viewLaSiWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogSuspendResult = MessageBox.Show("是否确定暂停当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogSuspendResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为执行
                    if (viewLaSiWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Execution).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是执行状态，不允许暂停，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewLaSiWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的暂停接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Suspend?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("暂停生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "恢复":
                    if (viewLaSiWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogResumeResult = MessageBox.Show("是否确定恢复当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogResumeResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为220
                    if (viewLaSiWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Suspended).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是暂停状态，不允许恢复，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewLaSiWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的恢复接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Resume?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("恢复生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "报工报产":
                    if (viewLaSiWorkOrder.GetFocusedRow() == null) return;
                    if (viewLaSiWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Execution).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是执行状态，不允许报产，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    FormWoOutputList workOrderOutput = new FormWoOutputList(2, workOrder);
                    workOrderOutput.ShowDialog();
                    break;
                case "完工关闭":
                    if (viewLaSiWorkOrder.GetFocusedRow() == null) return;
                    DialogResult dialogCloseResult = MessageBox.Show("是否确定关闭当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogCloseResult != DialogResult.Yes)
                        return;
                    try
                    {
                        var workOrderID = viewLaSiWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的恢复接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Complete?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("关闭生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "打印":
                    //未选中任何生产工单，不做任何处理
                    if (viewLaSiWorkOrder.GetFocusedRow() == null)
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

                    RptLabel rptLabel = new RptLabel();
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

        /// <summary>
        /// 拉丝工单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void viewLaSiWorkOrder_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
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

            if (e.Column.FieldName == "OrderProp1")
            {
                e.Appearance.BackColor = System.Drawing.Color.Yellow;
                e.Appearance.ForeColor = System.Drawing.Color.Black;
            }

            if (e.Column.FieldName == "OrderProp8")
            {
                e.Appearance.BackColor = System.Drawing.Color.Yellow;
                e.Appearance.ForeColor = System.Drawing.Color.Black;
            }

            if (e.Column.FieldName == "Quantity")
            {
                e.Appearance.BackColor = System.Drawing.Color.Yellow;
                e.Appearance.ForeColor = System.Drawing.Color.Black;
            }

            if (e.Column.FieldName == "ProductProp5")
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

        /// <summary>
        /// 拉丝工单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void viewLaSiWorkOrder_CustomUnboundColumnData(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDataEventArgs e)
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
                            //读取Prop
                            //if (invs[0].InventoryPropItem != null)
                            //{
                            //    var items = invs[0].InventoryPropItem.ToList();
                            //    workOrder.ProductProp1 = items.Count < 1 ? string.Empty : items[0].InventoryPropValue;
                            //    workOrder.ProductProp2 = items.Count < 2 ? string.Empty : items[1].InventoryPropValue;
                            //    workOrder.ProductProp3 = items.Count < 3 ? string.Empty : items[2].InventoryPropValue;
                            //    workOrder.ProductProp4 = items.Count < 4 ? string.Empty : items[3].InventoryPropValue;
                            //    workOrder.ProductProp5 = items.Count < 5 ? string.Empty : items[4].InventoryPropValue;
                            //    workOrder.ProductProp6 = items.Count < 6 ? string.Empty : items[5].InventoryPropValue;
                            //}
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

        #endregion

        #region 镀锌工单

        private void bpnlDuXinWorkOrder_ButtonClick(object sender, ButtonEventArgs e)
        {
            //执行相应的操作
            WindowsUIButton windowsUIButton = (WindowsUIButton)e.Button;
            //获取当前选中对象
            WorkOrder workOrder = null;
            if (viewDuXinWorkOrder.GetFocusedRow() != null)
                workOrder = viewDuXinWorkOrder.GetFocusedRow() as WorkOrder;
            switch (windowsUIButton.Caption)
            {
                case "数据刷新":
                    var id = 0;
                    if (viewDuXinWorkOrder.GetFocusedRowCellValue("WorkOrderID") != null)
                    {
                        id = Convert.ToInt32(viewDuXinWorkOrder.GetFocusedRowCellValue("WorkOrderID"));
                    }

                    LoadDuXinWorkOrderExecutionData();

                    if (id > 0)
                    {
                        for (int i = 0; i < viewDuXinWorkOrder.DataRowCount; i++)
                        {
                            object cellValue = viewDuXinWorkOrder.GetRowCellValue(i, "WorkOrderID");
                            if (cellValue != null && cellValue.ToString() == id.ToString())
                            {
                                int rowIndex = i;
                                viewDuXinWorkOrder.FocusedRowHandle = rowIndex;
                                break;
                            }
                        }
                    }
                    break;
                case "历史查找":
                    FormWoFilter filter = new FormWoFilter();
                    if (filter.ShowDialog() == DialogResult.OK)
                    {
                        _StartDateTime = filter._StartDateTime;
                        _EndDateTime = filter._EndDateTime;

                        LoadDuXinWorkOrderHistoryData(_StartDateTime, _EndDateTime);
                    }
                    break;
                case "绑定设备":
                    //未选中任何生产工单，不做任何处理
                    if (viewDuXinWorkOrder.GetFocusedRow() == null) return;
                    FormBindEquipment bindEquipment = new FormBindEquipment(3);
                    if (bindEquipment.ShowDialog() == DialogResult.OK)
                    {
                        EquipmentID = bindEquipment.EquipmentID;
                        EquipmentCode = bindEquipment.EquipmentCode;

                        try
                        {
                            var workOrderID = viewDuXinWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                            var operatorID = ConfigurationManager.AppSettings["UserID"];
                            //调用生产工单的启动接口
                            var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/BindEquipment?id=" + workOrderID + "&equipmentId=" + EquipmentID + "&operatorID=" + operatorID);
                            //判断接口返回的值
                            var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                            if (execResult.Status.ToString() != "Success")
                                throw new Exception(execResult.Message.MsgContent);
                        }
                        catch (System.Exception ex)
                        {
                            MessageBox.Show("启动生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    break;
                case "启动":
                    //未选中任何生产工单，不做任何处理
                    if (viewDuXinWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogStartResult = MessageBox.Show("是否确定启动当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogStartResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为审核
                    if (viewDuXinWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Checked).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是等待状态，不允许启动，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewDuXinWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的启动接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Start?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("启动生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "暂停":
                    //未选中任何生产工单，不做任何处理
                    if (viewDuXinWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogSuspendResult = MessageBox.Show("是否确定暂停当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogSuspendResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为执行
                    if (viewDuXinWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Execution).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是执行状态，不允许暂停，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewDuXinWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的暂停接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Suspend?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("暂停生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "恢复":
                    if (viewDuXinWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogResumeResult = MessageBox.Show("是否确定恢复当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogResumeResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为220
                    if (viewDuXinWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Suspended).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是暂停状态，不允许恢复，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewDuXinWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的恢复接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Resume?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("恢复生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "报工报产":
                    if (viewDuXinWorkOrder.GetFocusedRow() == null) return;
                    if (viewDuXinWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Execution).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是执行状态，不允许报产，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    FormWoOutputList workOrderOutput = new FormWoOutputList(1, workOrder);
                    workOrderOutput.ShowDialog();
                    break;
                case "完工关闭":
                    if (viewDuXinWorkOrder.GetFocusedRow() == null) return;
                    DialogResult dialogCloseResult = MessageBox.Show("是否确定关闭当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogCloseResult != DialogResult.Yes)
                        return;
                    try
                    {
                        var workOrderID = viewDuXinWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的恢复接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Complete?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("关闭生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "打印":
                    //未选中任何生产工单，不做任何处理
                    if (viewDuXinWorkOrder.GetFocusedRow() == null)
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

                    RptLabel rptLabel = new RptLabel();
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

        private void viewDuXinWorkOrder_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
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

            if (e.Column.FieldName == "OrderProp8")
            {
                e.Appearance.BackColor = System.Drawing.Color.Yellow;
                e.Appearance.ForeColor = System.Drawing.Color.Black;
            }

            if (e.Column.FieldName == "Quantity")
            {
                e.Appearance.BackColor = System.Drawing.Color.Yellow;
                e.Appearance.ForeColor = System.Drawing.Color.Black;
            }

            if (e.Column.FieldName == "ProductProp5")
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

        private void viewDuXinWorkOrder_CustomUnboundColumnData(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDataEventArgs e)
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
                            //读取Prop
                            //if (invs[0].InventoryPropItem != null)
                            //{
                            //    var items = invs[0].InventoryPropItem.ToList();
                            //    workOrder.ProductProp1 = items.Count < 1 ? string.Empty : items[0].InventoryPropValue;
                            //    workOrder.ProductProp2 = items.Count < 2 ? string.Empty : items[1].InventoryPropValue;
                            //    workOrder.ProductProp3 = items.Count < 3 ? string.Empty : items[2].InventoryPropValue;
                            //    workOrder.ProductProp4 = items.Count < 4 ? string.Empty : items[3].InventoryPropValue;
                            //    workOrder.ProductProp5 = items.Count < 5 ? string.Empty : items[4].InventoryPropValue;
                            //    workOrder.ProductProp6 = items.Count < 6 ? string.Empty : items[5].InventoryPropValue;
                            //}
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

        #endregion

        #region 捻股工单

        private void bpnlNianGuWorkOrder_ButtonClick(object sender, ButtonEventArgs e)
        {
            //执行相应的操作
            WindowsUIButton windowsUIButton = (WindowsUIButton)e.Button;
            //获取当前选中对象
            WorkOrder workOrder = null;
            if (viewNianGuWorkOrder.GetFocusedRow() != null)
                workOrder = viewNianGuWorkOrder.GetFocusedRow() as WorkOrder;
            switch (windowsUIButton.Caption)
            {
                case "数据刷新":
                    var id = 0;
                    if (viewNianGuWorkOrder.GetFocusedRowCellValue("WorkOrderID") != null)
                    {
                        id = Convert.ToInt32(viewNianGuWorkOrder.GetFocusedRowCellValue("WorkOrderID"));
                    }

                    LoadNianGuWorkOrderExecutionData();

                    if (id > 0)
                    {
                        for (int i = 0; i < viewNianGuWorkOrder.DataRowCount; i++)
                        {
                            object cellValue = viewNianGuWorkOrder.GetRowCellValue(i, "WorkOrderID");
                            if (cellValue != null && cellValue.ToString() == id.ToString())
                            {
                                int rowIndex = i;
                                viewNianGuWorkOrder.FocusedRowHandle = rowIndex;
                                break;
                            }
                        }
                    }
                    break;
                case "历史查找":
                    FormWoFilter filter = new FormWoFilter();
                    if (filter.ShowDialog() == DialogResult.OK)
                    {
                        _StartDateTime = filter._StartDateTime;
                        _EndDateTime = filter._EndDateTime;

                        LoadNianGuWorkOrderHistoryData(_StartDateTime, _EndDateTime);
                    }
                    break;
                case "绑定设备":
                    //未选中任何生产工单，不做任何处理
                    if (viewNianGuWorkOrder.GetFocusedRow() == null) return;
                    FormBindEquipment bindEquipment = new FormBindEquipment(4);
                    if (bindEquipment.ShowDialog() == DialogResult.OK)
                    {
                        EquipmentID = bindEquipment.EquipmentID;
                        EquipmentCode = bindEquipment.EquipmentCode;

                        try
                        {
                            var workOrderID = viewNianGuWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                            var operatorID = ConfigurationManager.AppSettings["UserID"];
                            //调用生产工单的启动接口
                            var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/BindEquipment?id=" + workOrderID + "&equipmentId=" + EquipmentID + "&operatorID=" + operatorID);
                            //判断接口返回的值
                            var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                            if (execResult.Status.ToString() != "Success")
                                throw new Exception(execResult.Message.MsgContent);
                        }
                        catch (System.Exception ex)
                        {
                            MessageBox.Show("启动生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    break;
                case "启动":
                    //未选中任何生产工单，不做任何处理
                    if (viewNianGuWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogStartResult = MessageBox.Show("是否确定启动当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogStartResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为审核
                    if (viewNianGuWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Checked).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是等待状态，不允许启动，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewNianGuWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的启动接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Start?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("启动生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "暂停":
                    //未选中任何生产工单，不做任何处理
                    if (viewNianGuWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogSuspendResult = MessageBox.Show("是否确定暂停当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogSuspendResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为执行
                    if (viewNianGuWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Execution).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是执行状态，不允许暂停，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewNianGuWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的暂停接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Suspend?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("暂停生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "恢复":
                    if (viewNianGuWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogResumeResult = MessageBox.Show("是否确定恢复当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogResumeResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为220
                    if (viewNianGuWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Suspended).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是暂停状态，不允许恢复，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewNianGuWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的恢复接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Resume?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("恢复生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "报工报产":
                    if (viewNianGuWorkOrder.GetFocusedRow() == null) return;
                    if (viewNianGuWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Execution).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是执行状态，不允许报产，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    FormWoOutputList workOrderOutput = new FormWoOutputList(1, workOrder);
                    workOrderOutput.ShowDialog();
                    break;
                case "完工关闭":
                    if (viewNianGuWorkOrder.GetFocusedRow() == null) return;
                    DialogResult dialogCloseResult = MessageBox.Show("是否确定关闭当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogCloseResult != DialogResult.Yes)
                        return;
                    try
                    {
                        var workOrderID = viewNianGuWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的恢复接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Complete?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("关闭生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "打印":
                    //未选中任何生产工单，不做任何处理
                    if (viewNianGuWorkOrder.GetFocusedRow() == null)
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

                    RptLabel rptLabel = new RptLabel();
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

        private void viewNianGuWorkOrder_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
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

            if (e.Column.FieldName == "OrderProp8")
            {
                e.Appearance.BackColor = System.Drawing.Color.Yellow;
                e.Appearance.ForeColor = System.Drawing.Color.Black;
            }

            if (e.Column.FieldName == "ProductProp4")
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

        private void viewNianGuWorkOrder_CustomUnboundColumnData(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDataEventArgs e)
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
                            //读取Prop
                            //if (invs[0].InventoryPropItem != null)
                            //{
                            //    var items = invs[0].InventoryPropItem.ToList();
                            //    workOrder.ProductProp1 = items.Count < 1 ? string.Empty : items[0].InventoryPropValue;
                            //    workOrder.ProductProp2 = items.Count < 2 ? string.Empty : items[1].InventoryPropValue;
                            //    workOrder.ProductProp3 = items.Count < 3 ? string.Empty : items[2].InventoryPropValue;
                            //    workOrder.ProductProp4 = items.Count < 4 ? string.Empty : items[3].InventoryPropValue;
                            //    workOrder.ProductProp5 = items.Count < 5 ? string.Empty : items[4].InventoryPropValue;
                            //    workOrder.ProductProp6 = items.Count < 6 ? string.Empty : items[5].InventoryPropValue;
                            //}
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

        #endregion

        #region 合绳工单

        private void bpnlHeShengWorkOrder_ButtonClick(object sender, ButtonEventArgs e)
        {
            //执行相应的操作
            WindowsUIButton windowsUIButton = (WindowsUIButton)e.Button;
            //获取当前选中对象
            WorkOrder workOrder = null;
            if (viewHeShengWorkOrder.GetFocusedRow() != null)
                workOrder = viewHeShengWorkOrder.GetFocusedRow() as WorkOrder;
            switch (windowsUIButton.Caption)
            {
                case "数据刷新":
                    var id = 0;
                    if (viewHeShengWorkOrder.GetFocusedRowCellValue("WorkOrderID") != null)
                    {
                        id = Convert.ToInt32(viewHeShengWorkOrder.GetFocusedRowCellValue("WorkOrderID"));
                    }

                    LoadHeShengWorkOrderExecutionData();

                    if (id > 0)
                    {
                        for (int i = 0; i < viewHeShengWorkOrder.DataRowCount; i++)
                        {
                            object cellValue = viewHeShengWorkOrder.GetRowCellValue(i, "WorkOrderID");
                            if (cellValue != null && cellValue.ToString() == id.ToString())
                            {
                                int rowIndex = i;
                                viewHeShengWorkOrder.FocusedRowHandle = rowIndex;
                                break;
                            }
                        }
                    }
                    break;
                case "历史查找":
                    FormWoFilter filter = new FormWoFilter();
                    if (filter.ShowDialog() == DialogResult.OK)
                    {
                        _StartDateTime = filter._StartDateTime;
                        _EndDateTime = filter._EndDateTime;

                        LoadHeShengWorkOrderHistoryData(_StartDateTime, _EndDateTime);
                    }
                    break;
                case "绑定设备":
                    //未选中任何生产工单，不做任何处理
                    if (viewHeShengWorkOrder.GetFocusedRow() == null) return;
                    FormBindEquipment bindEquipment = new FormBindEquipment(5);
                    if (bindEquipment.ShowDialog() == DialogResult.OK)
                    {
                        EquipmentID = bindEquipment.EquipmentID;
                        EquipmentCode = bindEquipment.EquipmentCode;

                        try
                        {
                            var workOrderID = viewHeShengWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                            var operatorID = ConfigurationManager.AppSettings["UserID"];
                            //调用生产工单的启动接口
                            var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/BindEquipment?id=" + workOrderID + "&equipmentId=" + EquipmentID + "&operatorID=" + operatorID);
                            //判断接口返回的值
                            var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                            if (execResult.Status.ToString() != "Success")
                                throw new Exception(execResult.Message.MsgContent);
                        }
                        catch (System.Exception ex)
                        {
                            MessageBox.Show("启动生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    break;
                case "启动":
                    //未选中任何生产工单，不做任何处理
                    if (viewHeShengWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogStartResult = MessageBox.Show("是否确定启动当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogStartResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为审核
                    if (viewHeShengWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Checked).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是等待状态，不允许启动，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewHeShengWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的启动接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Start?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("启动生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "暂停":
                    //未选中任何生产工单，不做任何处理
                    if (viewHeShengWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogSuspendResult = MessageBox.Show("是否确定暂停当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogSuspendResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为执行
                    if (viewHeShengWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Execution).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是执行状态，不允许暂停，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewHeShengWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的暂停接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Suspend?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("暂停生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "恢复":
                    if (viewHeShengWorkOrder.GetFocusedRow() == null) return;
                    //弹出提示框
                    DialogResult dialogResumeResult = MessageBox.Show("是否确定恢复当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogResumeResult != DialogResult.Yes)
                        return;
                    //判断生产工单的状态是否为220
                    if (viewHeShengWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Suspended).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是暂停状态，不允许恢复，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    try
                    {
                        var workOrderID = viewHeShengWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的恢复接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Resume?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("恢复生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "报工报产":
                    if (viewHeShengWorkOrder.GetFocusedRow() == null) return;
                    if (viewHeShengWorkOrder.GetFocusedRowCellValue("OrderStatus").ToString() != Convert.ToInt32(OrderStatus.Execution).ToString())
                    {
                        MessageBox.Show("当前选中的生产工单不是执行状态，不允许报产，请检查", "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    FormWoOutputList workOrderOutput = new FormWoOutputList(1, workOrder);
                    workOrderOutput.ShowDialog();
                    break;
                case "完工关闭":
                    if (viewHeShengWorkOrder.GetFocusedRow() == null) return;
                    DialogResult dialogCloseResult = MessageBox.Show("是否确定关闭当前选中的生产工单", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dialogCloseResult != DialogResult.Yes)
                        return;
                    try
                    {
                        var workOrderID = viewHeShengWorkOrder.GetFocusedRowCellValue("WorkOrderID").ToString();
                        var operatorID = ConfigurationManager.AppSettings["UserID"];
                        //调用生产工单的恢复接口
                        var result = HttpHelper.HttpGetDefault(@"api/WorkOrder/Complete?id=" + workOrderID + "&operatorID=" + operatorID);
                        //判断接口返回的值
                        var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                        if (execResult.Status.ToString() != "Success")
                            throw new Exception(execResult.Message.MsgContent);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("关闭生产工单失败：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "打印":
                    //未选中任何生产工单，不做任何处理
                    if (viewHeShengWorkOrder.GetFocusedRow() == null)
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

                    RptLabel rptLabel = new RptLabel();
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

        private void viewHeShengWorkOrder_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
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

            if (e.Column.FieldName == "OrderProp8")
            {
                e.Appearance.BackColor = System.Drawing.Color.Yellow;
                e.Appearance.ForeColor = System.Drawing.Color.Black;
            }

            if (e.Column.FieldName == "ProductProp4")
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

        private void viewHeShengWorkOrder_CustomUnboundColumnData(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDataEventArgs e)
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
                            //读取Prop
                            //if (invs[0].InventoryPropItem != null)
                            //{
                            //    var items = invs[0].InventoryPropItem.ToList();
                            //    workOrder.ProductProp1 = items.Count < 1 ? string.Empty : items[0].InventoryPropValue;
                            //    workOrder.ProductProp2 = items.Count < 2 ? string.Empty : items[1].InventoryPropValue;
                            //    workOrder.ProductProp3 = items.Count < 3 ? string.Empty : items[2].InventoryPropValue;
                            //    workOrder.ProductProp4 = items.Count < 4 ? string.Empty : items[3].InventoryPropValue;
                            //    workOrder.ProductProp5 = items.Count < 5 ? string.Empty : items[4].InventoryPropValue;
                            //    workOrder.ProductProp6 = items.Count < 6 ? string.Empty : items[5].InventoryPropValue;
                            //}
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

        #endregion
    }
}