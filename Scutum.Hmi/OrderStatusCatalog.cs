using System.Collections.Generic;

namespace Scutum.Hmi
{
    public sealed class StatusOption
    {
        public int? Value { get; set; }
        public string Name { get; set; }
    }

    /// <summary>
    /// HMI 状态显示/下拉选项，数值对齐后端 <c>Scutum.Core.SysDict</c>：
    /// <c>WorkOrderStatus</c>、<c>MfgOrderStatus</c>（MES 内部码，非 ErpOrderStatus）。
    /// </summary>
    public static class OrderStatusCatalog
    {
        /// <summary>
        /// 工单状态：100=创建、200=下达、210=进行、220=挂起、400=关闭
        /// </summary>
        public static readonly IReadOnlyList<StatusOption> WorkOrderStatuses = new[]
        {
            new StatusOption { Value = null, Name = "全部" },
            new StatusOption { Value = 100, Name = "创建" },
            new StatusOption { Value = 200, Name = "下达" },
            new StatusOption { Value = 210, Name = "进行" },
            new StatusOption { Value = 220, Name = "挂起" },
            new StatusOption { Value = 400, Name = "关闭" },
        };

        /// <summary>
        /// MES 制造订单内部状态：100=创建、200=下达、210=进行、300=完工、310=入库、400=关闭
        /// </summary>
        public static readonly IReadOnlyList<StatusOption> MfgOrderStatuses = new[]
        {
            new StatusOption { Value = null, Name = "全部" },
            new StatusOption { Value = 100, Name = "创建" },
            new StatusOption { Value = 200, Name = "下达" },
            new StatusOption { Value = 210, Name = "进行" },
            new StatusOption { Value = 300, Name = "完工" },
            new StatusOption { Value = 310, Name = "入库" },
            new StatusOption { Value = 400, Name = "关闭" },
        };
    }
}
