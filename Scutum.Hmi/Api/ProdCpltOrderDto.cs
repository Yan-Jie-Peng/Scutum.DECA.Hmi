using System;

namespace Scutum.Hmi.Api
{
    /// <summary>
    /// 成品完工单 / 完工入库单（对齐后端 ProdCpltOrderDto 常用字段，日期用 DateTime 便于 .NET 4.8）
    /// </summary>
    public class ProdCpltOrderDto
    {
        public int ProdCpltOrderId { get; set; }
        public string OrderNo { get; set; }
        public DateTime OrderDate { get; set; }
        public string MfgOrderNo { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductModelNo { get; set; }
        public string AreaCode { get; set; }
        public string AreaName { get; set; }
        public string DeptCode { get; set; }
        public string DeptName { get; set; }
        public string StorageZoneCode { get; set; }
        public string StorageZoneName { get; set; }
        public string StorageCellName { get; set; }
        public decimal Qty { get; set; }
        public string Memo { get; set; }
        public string CreatedByName { get; set; }

        public string ErpStockInOrderNo { get; set; }
        public string ErpInspOrderNo { get; set; }

        /// <summary>
        /// 当前登录用户姓名（打印参数，供标签模板绑定）。
        /// </summary>
        public string CurrentUserName { get; set; }
    }
}
