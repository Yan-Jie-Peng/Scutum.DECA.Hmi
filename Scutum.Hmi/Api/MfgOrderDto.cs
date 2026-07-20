using System;

namespace Scutum.Hmi.Api
{
    /// <summary>
    /// 制造订单（对齐后端 MfgOrderDto，日期字段使用 DateTime 便于 .NET 4.8 反序列化）
    /// </summary>
    public class MfgOrderDto
    {
        public int MfgOrderId { get; set; }
        public int MfgOrderTypeId { get; set; }
        public string MfgOrderTypeCode { get; set; }
        public string MfgOrderTypeName { get; set; }
        public int SiteId { get; set; }
        public string SiteCode { get; set; }
        public string SiteName { get; set; }
        public int AreaId { get; set; }
        public string AreaCode { get; set; }
        public string AreaName { get; set; }
        public int DeptId { get; set; }
        public string DeptCode { get; set; }
        public string DeptName { get; set; }
        public string ProdOrderNo { get; set; }
        public string MfgOrderNo { get; set; }
        public int MfgOrderStatus { get; set; }
        public DateTime MfgOrderDate { get; set; }

        /// <summary>
        /// 兼容旧包装箱模板表达式 [WorkOrderDate]（与 MfgOrderDate 同步）。
        /// </summary>
        public DateTime WorkOrderDate
        {
            get => MfgOrderDate;
            set => MfgOrderDate = value;
        }

        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductModelNo { get; set; }
        public string ProductUnitName { get; set; }
        public decimal Qty { get; set; }
        public decimal CpltQty { get; set; }

        /// <summary>
        /// 当前登录用户姓名（打印参数，供标签模板绑定）。
        /// </summary>
        public string CurrentUserName { get; set; }

        public DateTime PlanStartAt { get; set; }
        public DateTime PlanEndAt { get; set; }
        public string Memo { get; set; }
    }
}
