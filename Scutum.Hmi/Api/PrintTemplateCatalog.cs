using System.Collections.Generic;

namespace Scutum.Hmi.Api
{
    /// <summary>
    /// 打印模板约定：数据源取值、常见模板名称（仅作兼容提示，列表改为动态加载）
    /// </summary>
    public static class PrintTemplateCatalog
    {
        public const string DataSourceWorkOrder = "WorkOrder";
        public const string DataSourceMfgOrder = "MfgOrder";
        public const string AttachmentSourceType = "PrintTemplate";

        public const string StandardPack = "标准产品包装箱";
        public const string DuplexContainer = "双联周转箱";
        public const string SimpleContainer = "单联周转箱";
        public const string MwPack = "明纬产品包装箱";
        public const string SimpleOldContainer = "单联周转箱-旧版";
        public const string Simple2Container = "单联周转箱-2";

        public static readonly IReadOnlyList<string> ContainerTemplateNames = new[]
        {
            DuplexContainer,
            SimpleContainer,
            SimpleOldContainer,
            Simple2Container,
        };

        public static readonly IReadOnlyList<string> PackageTemplateNames = new[]
        {
            StandardPack,
            MwPack,
        };

        public static readonly IReadOnlyList<string> AllTemplateNames = new[]
        {
            StandardPack,
            DuplexContainer,
            SimpleContainer,
            MwPack,
            SimpleOldContainer,
            Simple2Container,
        };
    }
}
