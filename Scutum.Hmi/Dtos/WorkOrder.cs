using System;
using System.Collections.Generic;

namespace Scutum.Hmi.Dtos
{
    /// <summary>
    /// 生产工单
    /// </summary>
    public partial class WorkOrder
    {
        public WorkOrder()
        {
            WoToPs = new List<WoToPs>();
            WorkOrderEquipment = new List<WorkOrderEquipment>();
            WorkOrderPropItem = new HashSet<WorkOrderPropItem>();
        }

        public int WorkOrderID { get; set; }
        public int WorkCenterID { get; set; }
        public int? ManufacturingOrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderNO { get; set; }
        public string OrderStatus { get; set; }
        public bool IsAuto { get; set; }
        public int ProductID { get; set; }
        public decimal Quantity { get; set; }
        public decimal CompletionQuantity { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public bool IsMain { get; set; }
        public string BindingGuid { get; set; }
        public int HandleUserID { get; set; }
        public DateTime HandleDateTime { get; set; }
        public int? AuditUserID { get; set; }
        public DateTime? AuditDateTime { get; set; }
        public string Memo { get; set; }
        public string UserDefine1 { get; set; }
        public string UserDefine2 { get; set; }
        public string UserDefine3 { get; set; }
        public string UserDefine4 { get; set; }
        public string UserDefine5 { get; set; }
        public string ImageUrl { get; set; }

        public virtual IList<WoToPs> WoToPs { get; set; }
        public virtual IList<WorkOrderEquipment> WorkOrderEquipment { get; set; }
        public virtual ICollection<WorkOrderPropItem> WorkOrderPropItem { get; set; }

        //扩展
        public string OrderProp1 { get; set; }
        public string OrderProp2 { get; set; }
        public string OrderProp3 { get; set; }
        public string OrderProp4 { get; set; }
        public string OrderProp5 { get; set; }
        public string OrderProp6 { get; set; }
        public string OrderProp7 { get; set; }
        public string OrderProp8 { get; set; }
        public string OrderProp9 { get; set; }
        public string OrderProp10 { get; set; }
        public string OrderProp11 { get; set; }
        public string OrderProp12 { get; set; }
        public string OrderProp13 { get; set; }
        public string OrderProp14 { get; set; }
        public string OrderProp15 { get; set; }
        public int OriginalWorkOrderID { get; set; }
        public string WorkCenterCode { get; set; }
        public string WorkCenterName { get; set; }
        public string ManufacturingOrderNO { get; set; }
        public string MOProductName { get; set; }
        public string SalesOrderNO { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductSpc { get; set; }
        public string ProductProp1 { get; set; }
        public string ProductProp2 { get; set; }
        public string ProductProp3 { get; set; }
        public string ProductProp4 { get; set; }
        public string ProductProp5 { get; set; }
        public string ProductProp6 { get; set; }
        public string ProductProp7 { get; set; }
        public string ProductProp8 { get; set; }
        public string ProductProp9 { get; set; }
        public string ProductProp10 { get; set; }
        public string ProductProp11 { get; set; }
        public string ProductProp12 { get; set; }
        public string ProductProp13 { get; set; }
        public string ProductProp14 { get; set; }
        public string ProductProp15 { get; set; }
        public string HandleUserName { get; set; }
        public string AuditUserName { get; set; }
        public int? ProcessID { get; set; }
        public int ProcessSN { get; set; }
        public string ProcessCode { get; set; }
        public string ProcessName { get; set; }
        public int? EquipmentID { get; set; }
        public string EquipmentCode { get; set; }
        public string EquipmentName { get; set; }
        public int? MoldID { get; set; }
        public string MoldCode { get; set; }
        public string MoldName { get; set; }
        public DateTime? ActualStartDateTime { get; set; }
        public DateTime? ActualEndDateTime { get; set; }
    }

    /// <summary>
    /// 工单与工艺关联
    /// </summary>
    public partial class WoToPs
    {
        public int WoToPsID { get; set; }
        public int ProcessID { get; set; }
        public int WorkOrderID { get; set; }

        //扩展
        public int ProcessSN { get; set; }
        public string ProcessCode { get; set; }
        public string ProcessName { get; set; }
    }

    /// <summary>
    /// 工单与设备关联
    /// </summary>
    public partial class WorkOrderEquipment
    {
        public int WorkOrderEquipmentID { get; set; }
        public int WorkOrderID { get; set; }
        public int EquipmentID { get; set; }

        //扩展
        public string EquipmentCode { get; set; }
        public string EquipmentName { get; set; }
    }

    /// <summary>
    /// 工单与属性关联
    /// </summary>
    public partial class WorkOrderPropItem
    {
        public int WorkOrderPropItemID { get; set; }
        public int WorkOrderID { get; set; }
        public int WorkOrderPropID { get; set; }
        public string WorkOrderPropValue { get; set; }

        //扩展
        public string WorkOrderPropCode { get; set; }
        public string WorkOrderPropName { get; set; }
    }
}
