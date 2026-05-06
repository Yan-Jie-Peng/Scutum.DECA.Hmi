using System;
using System.Collections.Generic;

namespace Scutum.Hmi.Dtos
{
    /// <summary>
    /// 生产订单
    /// </summary>
    public partial class ManufacturingOrder
    {
        public ManufacturingOrder()
        {
            MoToPf = new List<MoToPf>();
        }

        public int ManufacturingOrderID { get; set; }
        public string SalesOrderNO { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderNO { get; set; }
        public string OrderStatus { get; set; }
        public bool IsOutsourcing { get; set; }
        public int ProductID { get; set; }
        public decimal Quantity { get; set; }
        public decimal CompletionQuantity { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public int HandleUserID { get; set; }
        public DateTime HandleDateTime { get; set; }
        public int? AuditUserID { get; set; }
        public DateTime? AuditDateTime { get; set; }
        public string Memo { get; set; }
        public string UserDefine1 { get; set; }
        public string UserDefine2 { get; set; }
        public string UserDefine3 { get; set; }
        public string UserDefine4 { get; set; }
        public string UserDefine5 { get; set; }

        public virtual IList<MoToPf> MoToPf { get; set; }

        //扩展
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductSpc { get; set; }
        public string ProcessFlowName { get; set; }
        public string ProcessFlowVersion { get; set; }
        public string HandleUserName { get; set; }
        public string AuditUserName { get; set; }
    }

    /// <summary>
    /// 工单与工艺关联
    /// </summary>
    public partial class MoToPf
    {
        public int MoToPfID { get; set; }
        public int ManufacturingOrderID { get; set; }
        public int ProcessFlowID { get; set; }

        //扩展
        public string ProcessFlowName { get; set; }
        public string ProcessFlowVersion { get; set; }
    }
}
