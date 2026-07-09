using System;
using System.Collections.Generic;
using Scutum.Hmi.Api;

namespace Scutum.Hmi.Services
{
    public static class FactoryModelService
    {
        public static List<AreaDto> GetAreas()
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
    }
}
