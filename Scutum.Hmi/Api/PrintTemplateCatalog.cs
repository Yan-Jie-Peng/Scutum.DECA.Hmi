using System;

namespace Scutum.Hmi.Api
{
    /// <summary>
    /// 打印模板约定：数据源取值与界面显示名。
    /// </summary>
    public static class PrintTemplateCatalog
    {
        public const string DataSourceWorkOrder = "WorkOrder";
        public const string DataSourceMfgOrder = "MfgOrder";
        public const string DataSourceFixedLabel = "FixedLabel";
        public const string DataSourceProdCpltOrder = "ProdCpltOrder";

        public static string GetDisplayNameForDto(string dtoTypeName)
        {
            if (string.Equals(dtoTypeName, nameof(WorkOrderDto), StringComparison.OrdinalIgnoreCase))
                return "周转箱标签";
            if (string.Equals(dtoTypeName, nameof(MfgOrderDto), StringComparison.OrdinalIgnoreCase))
                return "包装箱标签";
            if (string.Equals(dtoTypeName, nameof(FixedLabelDto), StringComparison.OrdinalIgnoreCase))
                return "固定标签";
            if (string.Equals(dtoTypeName, nameof(ProdCpltOrderDto), StringComparison.OrdinalIgnoreCase))
                return "完工入库单标签";
            return dtoTypeName ?? string.Empty;
        }

        public static string GetDisplayNameForDataSource(string dataSourceName)
        {
            if (string.Equals(dataSourceName, DataSourceWorkOrder, StringComparison.OrdinalIgnoreCase))
                return "周转箱标签";
            if (string.Equals(dataSourceName, DataSourceMfgOrder, StringComparison.OrdinalIgnoreCase))
                return "包装箱标签";
            if (string.Equals(dataSourceName, DataSourceFixedLabel, StringComparison.OrdinalIgnoreCase))
                return "固定标签";
            if (string.Equals(dataSourceName, DataSourceProdCpltOrder, StringComparison.OrdinalIgnoreCase))
                return "完工入库单标签";
            return dataSourceName ?? string.Empty;
        }
    }
}
