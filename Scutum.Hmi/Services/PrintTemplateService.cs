using System;
using System.Collections.Generic;
using System.Linq;
using Scutum.Hmi.Api;

namespace Scutum.Hmi.Services
{
    public static class PrintTemplateService
    {
        public static QueryResult<PrintTemplateDto> Search(
            string printTemplateName = null,
            string dataSourceName = null,
            int pageIndex = 1,
            int pageSize = 100)
        {
            var filters = new List<QueryFilter>();
            if (!string.IsNullOrWhiteSpace(printTemplateName))
            {
                filters.Add(new QueryFilter
                {
                    FieldName = "PrintTemplateName",
                    FieldValues = new List<string> { printTemplateName.Trim() },
                    Operator = QueryFilterOperator.Contains,
                });
            }

            if (!string.IsNullOrWhiteSpace(dataSourceName))
            {
                filters.Add(new QueryFilter
                {
                    FieldName = "DataSourceName",
                    FieldValues = new List<string> { dataSourceName.Trim() },
                    Operator = QueryFilterOperator.Equals,
                });
            }

            var result = ApiClient.Post<QueryResult<PrintTemplateDto>>(
                "api/Reporting/GetPrintTemplateList",
                new QueryCondition(
                    filters.Count > 0 ? filters : null,
                    new List<QuerySorter>
                    {
                        new QuerySorter { FieldName = "PrintTemplateId", Operator = QuerySortMethod.DESC },
                    },
                    new QueryPager { PageIndex = pageIndex, PageSize = pageSize }));

            if (!result.IsSuccess)
                throw new InvalidOperationException(result.ExMsg ?? "查询打印模板列表失败");

            return result.Data ?? new QueryResult<PrintTemplateDto>
            {
                Collection = new List<PrintTemplateDto>(),
                TotalCount = 0,
                PageNumber = pageIndex,
                PageSize = pageSize,
                PageCount = 0,
            };
        }

        public static PrintTemplateDto GetById(int id)
        {
            var result = ApiClient.Get<PrintTemplateDto>("api/Reporting/GetPrintTemplateById?id=" + id);
            if (!result.IsSuccess)
                throw new InvalidOperationException(result.ExMsg ?? "获取打印模板失败");
            return result.Data;
        }

        public static void Create(PrintTemplateDto dto)
        {
            var result = ApiClient.Post("api/Reporting/CreatePrintTemplate", dto);
            if (!result.IsSuccess)
                throw new InvalidOperationException(result.ExMsg ?? "创建打印模板失败");
        }

        public static void Update(PrintTemplateDto dto)
        {
            var result = ApiClient.Post("api/Reporting/UpdatePrintTemplate", dto);
            if (!result.IsSuccess)
                throw new InvalidOperationException(result.ExMsg ?? "更新打印模板失败");
        }

        public static void Delete(int id)
        {
            var result = ApiClient.Get<object>("api/Reporting/DeletePrintTemplate?id=" + id);
            if (!result.IsSuccess)
                throw new InvalidOperationException(result.ExMsg ?? "删除打印模板失败");
        }

        /// <summary>
        /// 将 .repx 保存到 Attachment（SourceType=PrintTemplate，SourceId=模板 Id），不回写 PrintTemplate 表。
        /// </summary>
        public static void SaveTemplateFile(int printTemplateId, byte[] repxBytes)
        {
            var result = ApiClient.PostBytes(
                "api/Reporting/UpdateReportTemplateFile?id=" + printTemplateId,
                repxBytes);
            if (!result.IsSuccess)
                throw new InvalidOperationException(result.ExMsg ?? "保存模板文件失败");
        }

        public static IList<PrintTemplateDto> GetByDataSource(string dataSourceName)
        {
            var result = Search(dataSourceName: dataSourceName, pageSize: 200);
            return result.Collection ?? new List<PrintTemplateDto>();
        }

        public static Dictionary<string, string> GetDataSourceOptions()
        {
            // 优先调用后端；失败时回落到 HMI 已知数据源，保证设计器可用
            try
            {
                var result = ApiClient.Post<Dictionary<string, string>>("api/Reporting/GetDataSourceList");
                if (result.IsSuccess && result.Data != null && result.Data.Count > 0)
                {
                    var filtered = result.Data
                        .Where(kv =>
                            string.Equals(kv.Value, PrintTemplateCatalog.DataSourceWorkOrder, StringComparison.OrdinalIgnoreCase)
                            || string.Equals(kv.Value, PrintTemplateCatalog.DataSourceMfgOrder, StringComparison.OrdinalIgnoreCase)
                            || string.Equals(kv.Value, PrintTemplateCatalog.DataSourceFixedLabel, StringComparison.OrdinalIgnoreCase)
                            || string.Equals(kv.Value, PrintTemplateCatalog.DataSourceProdCpltOrder, StringComparison.OrdinalIgnoreCase)
                            || string.Equals(kv.Key, nameof(WorkOrderDto), StringComparison.OrdinalIgnoreCase)
                            || string.Equals(kv.Key, nameof(MfgOrderDto), StringComparison.OrdinalIgnoreCase)
                            || string.Equals(kv.Key, nameof(FixedLabelDto), StringComparison.OrdinalIgnoreCase)
                            || string.Equals(kv.Key, nameof(ProdCpltOrderDto), StringComparison.OrdinalIgnoreCase))
                        .ToDictionary(kv => kv.Key, kv => kv.Value);

                    if (filtered.Count > 0)
                        return NormalizeDataSourceOptions(filtered);
                }
            }
            catch
            {
                // ignore, use fallback
            }

            return new Dictionary<string, string>
            {
                { nameof(WorkOrderDto), PrintTemplateCatalog.DataSourceWorkOrder },
                { nameof(MfgOrderDto), PrintTemplateCatalog.DataSourceMfgOrder },
                { nameof(FixedLabelDto), PrintTemplateCatalog.DataSourceFixedLabel },
                { nameof(ProdCpltOrderDto), PrintTemplateCatalog.DataSourceProdCpltOrder },
            };
        }

        private static Dictionary<string, string> NormalizeDataSourceOptions(Dictionary<string, string> source)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var kv in source)
            {
                if (kv.Key.IndexOf("WorkOrder", StringComparison.OrdinalIgnoreCase) >= 0
                    || string.Equals(kv.Value, PrintTemplateCatalog.DataSourceWorkOrder, StringComparison.OrdinalIgnoreCase))
                    map[nameof(WorkOrderDto)] = PrintTemplateCatalog.DataSourceWorkOrder;
                else if (kv.Key.IndexOf("MfgOrder", StringComparison.OrdinalIgnoreCase) >= 0
                    || string.Equals(kv.Value, PrintTemplateCatalog.DataSourceMfgOrder, StringComparison.OrdinalIgnoreCase))
                    map[nameof(MfgOrderDto)] = PrintTemplateCatalog.DataSourceMfgOrder;
                else if (kv.Key.IndexOf("FixedLabel", StringComparison.OrdinalIgnoreCase) >= 0
                    || string.Equals(kv.Value, PrintTemplateCatalog.DataSourceFixedLabel, StringComparison.OrdinalIgnoreCase))
                    map[nameof(FixedLabelDto)] = PrintTemplateCatalog.DataSourceFixedLabel;
                else if (kv.Key.IndexOf("ProdCpltOrder", StringComparison.OrdinalIgnoreCase) >= 0
                    || string.Equals(kv.Value, PrintTemplateCatalog.DataSourceProdCpltOrder, StringComparison.OrdinalIgnoreCase))
                    map[nameof(ProdCpltOrderDto)] = PrintTemplateCatalog.DataSourceProdCpltOrder;
            }

            if (!map.ContainsKey(nameof(WorkOrderDto)))
                map[nameof(WorkOrderDto)] = PrintTemplateCatalog.DataSourceWorkOrder;
            if (!map.ContainsKey(nameof(MfgOrderDto)))
                map[nameof(MfgOrderDto)] = PrintTemplateCatalog.DataSourceMfgOrder;
            if (!map.ContainsKey(nameof(FixedLabelDto)))
                map[nameof(FixedLabelDto)] = PrintTemplateCatalog.DataSourceFixedLabel;
            if (!map.ContainsKey(nameof(ProdCpltOrderDto)))
                map[nameof(ProdCpltOrderDto)] = PrintTemplateCatalog.DataSourceProdCpltOrder;
            return map;
        }
    }
}
