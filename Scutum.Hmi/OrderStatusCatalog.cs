using System.Collections.Generic;

namespace Scutum.Hmi
{
    public sealed class StatusOption
    {
        public int? Value { get; set; }
        public string Name { get; set; }
    }

    /// <summary>
    /// HMI 查询下拉使用的订单状态（值对齐后端 SystemDictionary）
    /// </summary>
    public static class OrderStatusCatalog
    {
        public static readonly IReadOnlyList<StatusOption> WorkOrderStatuses = new[]
        {
            new StatusOption { Value = null, Name = "全部" },
            new StatusOption { Value = 100, Name = "创建" },
            new StatusOption { Value = 200, Name = "下达" },
            new StatusOption { Value = 210, Name = "进行" },
            new StatusOption { Value = 220, Name = "挂起" },
            new StatusOption { Value = 400, Name = "关闭" },
        };

        public static readonly IReadOnlyList<StatusOption> MfgOrderStatuses = new[]
        {
            new StatusOption { Value = null, Name = "全部" },
            new StatusOption { Value = 1, Name = "创建" },
            new StatusOption { Value = 2, Name = "下达" },
            new StatusOption { Value = 3, Name = "备料" },
            new StatusOption { Value = 5, Name = "进行" },
            new StatusOption { Value = 6, Name = "完工" },
            new StatusOption { Value = 7, Name = "入库" },
            new StatusOption { Value = 8, Name = "关闭" },
        };
    }
}
