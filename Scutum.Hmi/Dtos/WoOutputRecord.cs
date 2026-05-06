using System;

namespace Scutum.Hmi.Dtos
{
    /// <summary>
    /// 工序产出
    /// </summary>
    public partial class WoOutputRecord
    {
        public int WoOutputRecordID { get; set; }
        public int WorkOrderID { get; set; }
        public int WorkShiftID { get; set; }
        public int WorkGroupID { get; set; }
        public int ProductID { get; set; }
        public string LotNO { get; set; }
        public decimal QualifiedQty { get; set; }
        public decimal UnQualifiedQty { get; set; }
        public decimal Quantity { get; set; }
        public int OperateUserID { get; set; }
        public DateTime OperateDateTime { get; set; }
        public string Memo { get; set; }

        //扩展
        public string ManufacturingOrderNO { get; set; }
        public string WorkOrderNO { get; set; }
        public string EquipmentName { get; set; }
        public string WorkShiftCode { get; set; }
        public string WorkShiftName { get; set; }
        public string WorkGroupCode { get; set; }
        public string WorkGroupName { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string UnitName { get; set; }
        public string OperateUserName { get; set; }
    }
}
