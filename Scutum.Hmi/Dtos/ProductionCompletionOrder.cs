using System;

namespace Scutum.Hmi.Dtos
{
    /// <summary>
    /// 生产完工单
    /// </summary>
    public partial class ProductionCompletionOrder
    {
        public int ProductionCompletionOrderID { get; set; }
        public int ManufacturingOrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderNO { get; set; }
        public string OrderStatus { get; set; }
        public int ProductID { get; set; }
        public string LotNO { get; set; }
        public decimal QualifiedQty { get; set; }
        public decimal UnQualifiedQty { get; set; }
        public decimal Quantity { get; set; }
        public int HandleUserID { get; set; }
        public DateTime HandleDateTime { get; set; }
        public int? AuditUserID { get; set; }
        public DateTime? AuditDateTime { get; set; }
        public string Memo { get; set; }

        //扩展
        public string ManufacturingOrderNO { get; set; }
        public string SalesOrderNO { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductSpc { get; set; }
        public string HandleUserName { get; set; }
        public string AuditUserName { get; set; }
    }
}
