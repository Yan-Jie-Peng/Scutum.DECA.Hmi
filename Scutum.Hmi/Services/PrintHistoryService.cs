using System;
using System.Collections.Generic;
using Scutum.Hmi.Api;

namespace Scutum.Hmi.Services
{
    public static class PrintHistoryService
    {
        /// <summary>
        /// 提交一次打印记录。PrintedAt / PrintedBy 由服务端写入。
        /// </summary>
        public static int Create(int printTemplateId, int orderType, int orderId, int pageCount, string dynamicFields = null)
        {
            var result = ApiClient.Post<int>(
                "api/Reporting/CreatePrintHistory",
                new PrintHistoryDto
                {
                    PrintTemplateId = printTemplateId,
                    OrderType = orderType,
                    OrderId = orderId,
                    PageCount = pageCount,
                    DynamicFields = dynamicFields,
                });

            if (!result.IsSuccess)
                throw new InvalidOperationException(result.ExMsg ?? "提交打印记录失败");

            return result.Data;
        }

        public static QueryResult<PrintHistoryDto> Search(
            string orderNo = null,
            int? areaId = null,
            string productCode = null,
            DateTime? printedFrom = null,
            DateTime? printedTo = null,
            int pageIndex = 1,
            int pageSize = 20)
        {
            var filters = new List<QueryFilter>();

            if (!string.IsNullOrWhiteSpace(orderNo))
            {
                filters.Add(new QueryFilter
                {
                    FieldName = "MfgOrderNo",
                    FieldValues = new List<string> { orderNo.Trim() },
                    Operator = QueryFilterOperator.Contains,
                });
            }

            if (areaId.HasValue && areaId.Value > 0)
            {
                filters.Add(new QueryFilter
                {
                    FieldName = "AreaId",
                    FieldValues = new List<string> { areaId.Value.ToString() },
                    Operator = QueryFilterOperator.Equals,
                });
            }

            if (!string.IsNullOrWhiteSpace(productCode))
            {
                filters.Add(new QueryFilter
                {
                    FieldName = "ProductCode",
                    FieldValues = new List<string> { productCode.Trim() },
                    Operator = QueryFilterOperator.Contains,
                });
            }

            if (printedFrom.HasValue)
            {
                filters.Add(new QueryFilter
                {
                    FieldName = "PrintedAt",
                    FieldValues = new List<string> { printedFrom.Value.Date.ToString("yyyy-MM-dd HH:mm:ss") },
                    Operator = QueryFilterOperator.IsGreaterThanOrEqaulTo,
                });
            }

            if (printedTo.HasValue)
            {
                // 结束日含当天全天：PrintedAt < 次日 0 点
                filters.Add(new QueryFilter
                {
                    FieldName = "PrintedAt",
                    FieldValues = new List<string> { printedTo.Value.Date.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss") },
                    Operator = QueryFilterOperator.IsLessThan,
                });
            }

            var result = ApiClient.Post<QueryResult<PrintHistoryDto>>(
                "api/Reporting/GetPrintHistoryList",
                new QueryCondition(
                    filters.Count > 0 ? filters : null,
                    new List<QuerySorter>
                    {
                        new QuerySorter { FieldName = "PrintedAt", Operator = QuerySortMethod.DESC },
                    },
                    new QueryPager { PageIndex = pageIndex, PageSize = pageSize }));

            if (!result.IsSuccess)
                throw new InvalidOperationException(result.ExMsg ?? "查询打印记录失败");

            return result.Data ?? new QueryResult<PrintHistoryDto>
            {
                Collection = new List<PrintHistoryDto>(),
                TotalCount = 0,
                PageNumber = pageIndex,
                PageSize = pageSize,
                PageCount = 0,
            };
        }
    }
}
