using System.Collections.Generic;
using System.Linq;
using Scutum.Hmi.Api;

namespace Scutum.Hmi.Services
{
    public static class WorkOrderService
    {
        public static WorkOrderDto GetByNo(string workOrderNo)
        {
            if (string.IsNullOrWhiteSpace(workOrderNo))
                return null;

            var result = ApiClient.Post<QueryResult<WorkOrderDto>>(
                "api/OrderMgmt/GetWorkOrderList",
                new QueryCondition(
                    new List<QueryFilter>
                    {
                        new QueryFilter
                        {
                            FieldName = "WorkOrderNo",
                            FieldValues = new List<string> { workOrderNo.Trim() },
                            Operator = QueryFilterOperator.Equals,
                        },
                    },
                    new List<QuerySorter>
                    {
                        new QuerySorter { FieldName = "WorkOrderId", Operator = QuerySortMethod.DESC },
                    },
                    new QueryPager { PageIndex = 1, PageSize = 1 }));

            if (!result.IsSuccess)
                throw new System.InvalidOperationException(result.ExMsg ?? "查询工单失败");

            return result.Data?.Collection?.FirstOrDefault();
        }

        public static List<WorkOrderDto> Search(string keyword, int pageIndex = 1, int pageSize = 50)
        {
            var filters = new List<QueryFilter>();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                filters.Add(new QueryFilter
                {
                    FieldName = "WorkOrderNo",
                    FieldValues = new List<string> { keyword.Trim() },
                    Operator = QueryFilterOperator.Contains,
                });
            }

            var result = ApiClient.Post<QueryResult<WorkOrderDto>>(
                "api/OrderMgmt/GetWorkOrderList",
                new QueryCondition(
                    filters,
                    new List<QuerySorter>
                    {
                        new QuerySorter { FieldName = "WorkOrderId", Operator = QuerySortMethod.DESC },
                    },
                    new QueryPager { PageIndex = pageIndex, PageSize = pageSize }));

            if (!result.IsSuccess)
                throw new System.InvalidOperationException(result.ExMsg ?? "查询工单列表失败");

            return result.Data?.Collection ?? new List<WorkOrderDto>();
        }
    }
}
