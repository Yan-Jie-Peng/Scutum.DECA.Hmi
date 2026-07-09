using System;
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

            var list = Search(workOrderNo.Trim(), null, null, null, 1, 1);
            return list.FirstOrDefault();
        }

        public static List<WorkOrderDto> Search(
            string workOrderNo = null,
            int? areaId = null,
            int? workOrderStatus = null,
            DateTime? workOrderDate = null,
            int pageIndex = 1,
            int pageSize = 100)
        {
            var filters = BuildFilters(workOrderNo, areaId, workOrderStatus, workOrderDate);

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
                throw new InvalidOperationException(result.ExMsg ?? "查询工单列表失败");

            return result.Data?.Collection ?? new List<WorkOrderDto>();
        }

        private static List<QueryFilter> BuildFilters(
            string workOrderNo,
            int? areaId,
            int? workOrderStatus,
            DateTime? workOrderDate)
        {
            var filters = new List<QueryFilter>();

            if (!string.IsNullOrWhiteSpace(workOrderNo))
            {
                filters.Add(new QueryFilter
                {
                    FieldName = "WorkOrderNo",
                    FieldValues = new List<string> { workOrderNo.Trim() },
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

            if (workOrderStatus.HasValue)
            {
                filters.Add(new QueryFilter
                {
                    FieldName = "WorkOrderStatus",
                    FieldValues = new List<string> { workOrderStatus.Value.ToString() },
                    Operator = QueryFilterOperator.Equals,
                });
            }

            if (workOrderDate.HasValue)
            {
                var day = workOrderDate.Value.Date;
                filters.Add(new QueryFilter
                {
                    FieldName = "WorkOrderDate",
                    FieldValues = new List<string> { day.ToString("yyyy-MM-dd") },
                    Operator = QueryFilterOperator.IsGreaterThanOrEqaulTo,
                });
                filters.Add(new QueryFilter
                {
                    FieldName = "WorkOrderDate",
                    FieldValues = new List<string> { day.AddDays(1).ToString("yyyy-MM-dd") },
                    Operator = QueryFilterOperator.IsLessThan,
                });
            }

            return filters;
        }
    }
}
