namespace Scutum.Hmi.Api
{
    /// <summary>
    /// 数据权限规则（对齐后端 RoleDataRightDto）
    /// </summary>
    public class RoleDataRightDto
    {
        public int Id { get; set; }
        public int RoleId { get; set; }

        /// <summary>0=Site, 1=Area, 2=WorkCenter</summary>
        public int DataScopeType { get; set; }

        public int DataScopeId { get; set; }

        /// <summary>0=OrderMgmt, 1=QualityMgmt</summary>
        public int DataEntityType { get; set; }
    }
}
