namespace Scutum.Hmi.Api
{
    /// <summary>
    /// 对齐后端 Scutum.Core.OrderType（仅保留标签打印用到的值）
    /// </summary>
    public static class OrderTypeCodes
    {
        public const int None = 0;
        public const int MfgOrder = 1010;
        public const int WorkOrder = 1020;
    }
}
