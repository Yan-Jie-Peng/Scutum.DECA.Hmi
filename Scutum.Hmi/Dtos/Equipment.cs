namespace Scutum.Hmi.Dtos
{
    /// <summary>
    /// 设备档案
    /// </summary>
    public partial class Equipment
    {
        public int EquipmentID { get; set; }
        public int WorkCenterID { get; set; }
        public int EquipmentClassID { get; set; }
        public string EquipmentCode { get; set; }
        public string EquipmentName { get; set; }
        public string EquipmentSpec { get; set; }
        public string Brand { get; set; }
        public bool IsEnable { get; set; }
        public string Memo { get; set; }
        public int EquipmentTypeID { get; set; }

        //扩展
        public string WorkCenterCode { get; set; }
        public string WorkCenterName { get; set; }
        public string EquipmentClassCode { get; set; }
        public string EquipmentClassName { get; set; }
        public int EquipmentStatus { get; set; }
        public string EquipmentTypeCode { get; set; }
        public string EquipmentTypeName { get; set; }
        public string EquipmentTypeIcon { get; set; }
    }
}
