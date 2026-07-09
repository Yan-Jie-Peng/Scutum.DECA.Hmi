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

            var list = Search(mfgOrderNo.Trim(), null, null, null, 1, 1);
            return list.FirstOrDefault();
        }

        public static List<MfgOrderDto> Search(
            string mfgOrderNo = null,
            int? areaId = null,
            int? mfgOrderStatus = null,
            DateTime? mfgOrderDate = null,
            int pageIndex = 1,
            int pageSize = 100)
        {
            var filters = BuildFilters(mfgOrderNo, areaId, mfgOrderStatus, mfgOrderDate);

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

            return result.Data?.Collection ?? new List<MfgOrderDto>();
        }

        private static List<QueryFilter> BuildFilters(
            string mfgOrderNo,
            int? areaId,
            int? mfgOrderStatus,
            DateTime? mfgOrderDate)
        {
            var filters = new List<QueryFilter>();

            if (!string.IsNullOrWhiteSpace(mfgOrderNo))
            {
                filters.Add(new QueryFilter
                {
                    FieldName = "MfgOrderNo",
                    FieldValues = new List<string> { mfgOrderNo.Trim() },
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

            if (mfgOrderStatus.HasValue)
            {
                filters.Add(new QueryFilter
                {
                    FieldName = "MfgOrderStatus",
                    FieldValues = new List<string> { mfgOrderStatus.Value.ToString() },
                    Operator = QueryFilterOperator.Equals,
                });
            }

            if (mfgOrderDate.HasValue)
            {
                var day = mfgOrderDate.Value.Date;
                filters.Add(new QueryFilter
                {
                    FieldName = "MfgOrderDate",
                    FieldValues = new List<string> { day.ToString("yyyy-MM-dd") },
                    Operator = QueryFilterOperator.IsGreaterThanOrEqaulTo,
                });
                filters.Add(new QueryFilter
                {
                    FieldName = "MfgOrderDate",
                    FieldValues = new List<string> { day.AddDays(1).ToString("yyyy-MM-dd") },
                    Operator = QueryFilterOperator.IsLessThan,
                });
            }

            return filters;
        }
    }
}
