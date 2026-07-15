using System;
using System.Collections.Generic;
using Scutum.Hmi.Api;

namespace Scutum.Hmi.Services
{
    public static class PrintTemplateService
    {
        public static QueryResult<PrintTemplateDto> Search(
            string printTemplateName = null,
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
    }
}
