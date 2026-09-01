using System;

namespace Scutum.Hmi.Api
{
    /// <summary>
    /// 打印历史（对齐后端 PrintHistoryDto）
    /// </summary>
    public class PrintHistoryDto
    {
        public int Id { get; set; }

        /// <summary>
        /// 打印模板 ID
        /// </summary>
        public int PrintTemplateId { get; set; }

        /// <summary>
        /// 单据类型（OrderType 枚举值）
        /// </summary>
        public int OrderType { get; set; }

        /// <summary>
        /// 单据 ID
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int PageCount { get; set; }

        /// <summary>
        /// 动态字段快照（JSON 对象字符串，最大 500 字符）
        /// </summary>
        public string DynamicFields { get; set; }

        /// <summary>
        /// 打印时间
        /// </summary>
        public DateTime PrintedAt { get; set; }

        /// <summary>
        /// 打印人 ID
        /// </summary>
        public int PrintedBy { get; set; }

        public string PrintTemplateName { get; set; }
        public string OrderTypeName { get; set; }
        public string OrderNo { get; set; }
        public string MfgOrderNo { get; set; }
        public int AreaId { get; set; }
        public string AreaName { get; set; }
        public string ProductCode { get; set; }
        public string PrintedByName { get; set; }
    }
}
