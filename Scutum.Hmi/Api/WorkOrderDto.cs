using System;

namespace Scutum.Hmi.Api
{
    /// <summary>
    /// 生产工单（对齐后端 WorkOrderDto，WorkOrderDate 用 DateTime 便于 .NET 4.8 反序列化）
    /// </summary>
    public class WorkOrderDto
    {
        public int WorkOrderId { get; set; }
        public int MfgOrderId { get; set; }
        public string MfgOrderNo { get; set; }
        public string ProdOrderNo { get; set; }
        public int WorkOrderType { get; set; }
        public int? LinkedWorkOrderId { get; set; }
        public int? OperationId { get; set; }
        public string OperationName { get; set; }
        public int OperationSn { get; set; }
        public int SiteId { get; set; }
        public string SiteCode { get; set; }
        public string SiteName { get; set; }
        public int AreaId { get; set; }
        public string AreaCode { get; set; }
        public string AreaName { get; set; }
        public int WorkCenterId { get; set; }
        public string WorkCenterCode { get; set; }
        public string WorkCenterName { get; set; }
        public DateTime WorkOrderDate { get; set; }
        public string WorkOrderNo { get; set; }
        public int WorkOrderStatus { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductModelNo { get; set; }
        public decimal CavityQty { get; set; }
        public string UnitName { get; set; }
        public decimal Qty { get; set; }
        public decimal CpltQty { get; set; }

        /// <summary>
        /// 当前登录用户姓名（打印参数，供标签模板绑定）。
        /// </summary>
        public string CurrentUserName { get; set; }

        public decimal UnReviewedCpltQty { get; set; }
        public decimal ReviewedCpltQty { get; set; }
        public decimal CpltBadQty { get; set; }
        public decimal UnReviewedCpltBadQty { get; set; }
        public decimal ReviewedCpltBadQty { get; set; }
        public DateTime PlanStartAt { get; set; }
        public DateTime PlanEndAt { get; set; }
        public string Memo { get; set; }
        public int OpUserId { get; set; }
        public string OpUserName { get; set; }
        public DateTime OpDateTime { get; set; }
        public int RcdStatus { get; set; }
        public DateTime RcdTimestamp { get; set; }
    }
}
