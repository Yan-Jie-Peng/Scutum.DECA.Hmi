using System;
using System.Collections.Generic;
using System.Linq;
using Scutum.Hmi.Api;

namespace Scutum.Hmi.Services
{
    public static class FactoryModelService
    {
        /// <summary>按当前用户 Area 权限过滤后的车间列表（下拉框用）。</summary>
        public static List<AreaDto> GetAreas()
        {
            var list = GetAreasUnfiltered();
            if (!DataPermissionService.IsLoaded)
                return new List<AreaDto>();

            return list.Where(a => a != null && DataPermissionService.IsAreaAllowed(a.AreaId)).ToList();
        }

        /// <summary>不过滤权限的车间列表（仅权限解析内部使用）。</summary>
        public static List<AreaDto> GetAreasUnfiltered()
        {
            var result = ApiClient.Post<QueryResult<AreaDto>>(
                "api/FactoryModel/GetAreaList",
                new QueryCondition(
                    null,
                    new List<QuerySorter>
                    {
                        new QuerySorter { FieldName = "AreaId", Operator = QuerySortMethod.ASC },
                    },
                    new QueryPager { PageIndex = 1, PageSize = 500 }));

            if (!result.IsSuccess)
                throw new InvalidOperationException(result.ExMsg ?? "查询车间列表失败");

            return result.Data?.Collection ?? new List<AreaDto>();
        }

        public static List<int> GetAreaIdsByWorkCenterIds(IList<int> workCenterIds)
        {
            if (workCenterIds == null || workCenterIds.Count == 0)
                return new List<int>();

            var result = ApiClient.Post<QueryResult<WorkCenterAreaRefDto>>(
                "api/FactoryModel/GetWorkCenterList",
                new QueryCondition(
                    new List<QueryFilter>
                    {
                        new QueryFilter
                        {
                            FieldName = "WorkCenterId",
                            FieldValues = workCenterIds.Select(id => id.ToString()).ToList(),
                            Operator = QueryFilterOperator.Or,
                        },
                    },
                    null,
                    new QueryPager { PageIndex = 1, PageSize = 500 }));

            if (!result.IsSuccess)
                throw new InvalidOperationException(result.ExMsg ?? "查询工作中心失败");

            return (result.Data?.Collection ?? new List<WorkCenterAreaRefDto>())
                .Where(w => w != null && w.AreaId > 0)
                .Select(w => w.AreaId)
                .Distinct()
                .ToList();
        }

        /// <summary>仅取 WorkCenterId / AreaId，避免引入完整 WorkCenterDto。</summary>
        private class WorkCenterAreaRefDto
        {
            public int WorkCenterId { get; set; }
            public int AreaId { get; set; }
        }
    }
}
