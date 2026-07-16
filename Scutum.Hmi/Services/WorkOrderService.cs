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

            var result = Search(workOrderNo: workOrderNo.Trim(), pageIndex: 1, pageSize: 1);
            return result.Collection?.FirstOrDefault();
        }

        public static QueryResult<WorkOrderDto> Search(
            int? areaId = null,
            string workCenterName = null,
            string mfgOrderNo = null,
            string workOrderNo = null,
            string productCode = null,
            int pageIndex = 1,
            int pageSize = 20)
        {
            var filters = BuildFilters(areaId, workCenterName, mfgOrderNo, workOrderNo, productCode);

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

            return result.Data ?? new QueryResult<WorkOrderDto>
            {
                Collection = new List<WorkOrderDto>(),
                TotalCount = 0,
                PageNumber = pageIndex,
                PageSize = pageSize,
                PageCount = 0,
            };
        }

        private static List<QueryFilter> BuildFilters(
            int? areaId,
            string workCenterName,
            string mfgOrderNo,
            string workOrderNo,
            string productCode)
        {
            var filters = new List<QueryFilter>();

            if (areaId.HasValue && areaId.Value > 0)
            {
                filters.Add(new QueryFilter
                {
                    FieldName = "AreaId",
                    FieldValues = new List<string> { areaId.Value.ToString() },
                    Operator = QueryFilterOperator.Equals,
                });
            }
            else
            {
                AddAllowedAreaFilter(filters);
            }

            AddContainsFilter(filters, "WorkCenterName", workCenterName);
            AddContainsFilter(filters, "MfgOrderNo", mfgOrderNo);
            AddContainsFilter(filters, "WorkOrderNo", workOrderNo);
            AddContainsFilter(filters, "ProductCode", productCode);

            // 排除「创建」(100)、「下达」(200)
            filters.Add(new QueryFilter
            {
                FieldName = "WorkOrderStatus",
                FieldValues = new List<string> { "100" },
                Operator = QueryFilterOperator.DoesNotEqual,
            });
            filters.Add(new QueryFilter
            {
                FieldName = "WorkOrderStatus",
                FieldValues = new List<string> { "200" },
                Operator = QueryFilterOperator.DoesNotEqual,
            });

            return filters;
        }

        private static void AddContainsFilter(List<QueryFilter> filters, string fieldName, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            filters.Add(new QueryFilter
            {
                FieldName = fieldName,
                FieldValues = new List<string> { value.Trim() },
                Operator = QueryFilterOperator.Contains,
            });
        }

        private static void AddAllowedAreaFilter(List<QueryFilter> filters)
        {
            if (!DataPermissionService.IsLoaded)
            {
                // 权限未加载时不放开全部数据
                filters.Add(new QueryFilter
                {
                    FieldName = "AreaId",
                    FieldValues = new List<string> { "0" },
                    Operator = QueryFilterOperator.Equals,
                });
                return;
            }

            var allowed = DataPermissionService.AllowedAreaIds;
            if (allowed == null || allowed.Count == 0)
            {
                filters.Add(new QueryFilter
                {
                    FieldName = "AreaId",
                    FieldValues = new List<string> { "0" },
                    Operator = QueryFilterOperator.Equals,
                });
                return;
            }

            filters.Add(new QueryFilter
            {
                FieldName = "AreaId",
                FieldValues = allowed.Select(id => id.ToString()).ToList(),
                Operator = QueryFilterOperator.Or,
            });
        }
    }
}
