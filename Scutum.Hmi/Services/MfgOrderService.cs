using System;
using System.Collections.Generic;
using System.Linq;
using Scutum.Hmi.Api;

namespace Scutum.Hmi.Services
{
    public static class MfgOrderService
    {
        public static MfgOrderDto GetByNo(string mfgOrderNo)
        {
            if (string.IsNullOrWhiteSpace(mfgOrderNo))
                return null;

            var result = Search(mfgOrderNo: mfgOrderNo.Trim(), pageIndex: 1, pageSize: 1);
            return result.Collection?.FirstOrDefault();
        }

        public static QueryResult<MfgOrderDto> Search(
            int? areaId = null,
            string prodOrderNo = null,
            string mfgOrderNo = null,
            string productCode = null,
            int pageIndex = 1,
            int pageSize = 20)
        {
            var filters = BuildFilters(areaId, prodOrderNo, mfgOrderNo, productCode);

            var result = ApiClient.Post<QueryResult<MfgOrderDto>>(
                "api/OrderMgmt/GetMfgOrderList",
                new QueryCondition(
                    filters,
                    new List<QuerySorter>
                    {
                        new QuerySorter { FieldName = "MfgOrderId", Operator = QuerySortMethod.DESC },
                    },
                    new QueryPager { PageIndex = pageIndex, PageSize = pageSize }));

            if (!result.IsSuccess)
                throw new InvalidOperationException(result.ExMsg ?? "查询制造订单列表失败");

            return result.Data ?? new QueryResult<MfgOrderDto>
            {
                Collection = new List<MfgOrderDto>(),
                TotalCount = 0,
                PageNumber = pageIndex,
                PageSize = pageSize,
                PageCount = 0,
            };
        }

        private static List<QueryFilter> BuildFilters(
            int? areaId,
            string prodOrderNo,
            string mfgOrderNo,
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

            AddContainsFilter(filters, "ProdOrderNo", prodOrderNo);
            AddContainsFilter(filters, "MfgOrderNo", mfgOrderNo);
            AddContainsFilter(filters, "ProductCode", productCode);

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
