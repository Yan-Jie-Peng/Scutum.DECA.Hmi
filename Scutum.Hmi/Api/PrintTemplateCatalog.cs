using System.Collections.Generic;

namespace Scutum.Hmi.Api
{
    /// <summary>
    /// HMI 六种标签模板名称（与云端 PrintTemplateName 一致）
    /// </summary>
    public static class PrintTemplateCatalog
    {
        public const string DataSourceWorkOrder = "WorkOrder";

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
