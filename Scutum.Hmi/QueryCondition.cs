using System.Collections.Generic;

namespace Scutum.Hmi
{
    public class QueryCondition
    {
        public QueryCondition(List<QueryFilter> filters = null, List<QuerySorter> sorters = null,QueryPager pager = null)
        { 
            FilterConditions = filters;
            SortConditions = sorters;
            PageCondition = pager;
        }

        /// <summary>
        /// 过滤条件
        /// </summary>
        public List<QueryFilter> FilterConditions { get; set; }

        /// <summary>
        /// 排序规则
        /// </summary>
        public List<QuerySorter> SortConditions { get; set; }

        /// <summary>
        /// 分页要求
        /// </summary>
        public QueryPager PageCondition { get; set; }
    }

    public class QueryFilter
    {
        /// <summary>
        /// 字段名称
        /// </summary>
        public string FieldName { get; set; }

        /// <summary>
        /// 字段值
        /// </summary>
        public List<string> FieldValues { get; set; }

        /// <summary>
        /// 过滤运算符
        /// </summary>
        public QueryFilterOperator Operator { get; set; }
    }

    public enum QueryFilterOperator
    {
        Equals,
        DoesNotEqual,
        IsGreaterThan,
        IsGreaterThanOrEqaulTo,
        IsLessThan,
        IsLessThanOrEqaulTo,
        Contains,
        Or
    }

    public class QuerySorter
    {
        /// <summary>
        /// 字段名称
        /// </summary>
        public string FieldName { get; set; }

        /// <summary>
        /// 排序方法
        /// </summary>
        public QuerySortMethod Operator { get; set; }
    }

    public enum QuerySortMethod
    {
        ASC,
        DESC
    }

    public class QueryPager
    {
        /// <summary>
        /// 查询页的显示结果数量
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 查询页的索引
        /// </summary>
        public int PageIndex { get; set; }
    }
}
