using System;
using System.Collections.Generic;

namespace Scutum.Hmi.Dtos
{
    /// <summary>
    /// 存货档案
    /// </summary>
    public partial class Inventory
    {
        public Inventory()
        {
            InventoryImage = new List<Attachment>();
            InventoryPropItem = new HashSet<InventoryPropItem>();
        }
        public virtual ICollection<InventoryPropItem> InventoryPropItem { get; set; }

        public int InventoryID { get; set; }
        public int InventoryClassID { get; set; }
        public int InventoryTypeID { get; set; }
        public string InventoryCode { get; set; }
        public string InventoryName { get; set; }
        public string InventorySpc { get; set; }
        public string InventoryExternalCode { get; set; }
        public string GTIN { get; set; }
        public string UPC { get; set; }
        public string EAN { get; set; }
        public string Brand { get; set; }
        public string Origin { get; set; }
        public int UnitGroupID { get; set; }
        public int MainUnitID { get; set; }
        public int StockUnitID { get; set; }
        public decimal NetWeight { get; set; }
        public decimal GrossWeight { get; set; }
        public decimal Depth { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool HasBatch { get; set; }
        public int BatchMode { get; set; }
        public bool HasSN { get; set; }
        public bool HasShelfLife { get; set; }
        public int ShelfLifeDays { get; set; }
        public bool IsSelf { get; set; }
        public bool IsPurchase { get; set; }
        public bool IsSale { get; set; }
        public bool IsOutsourcing { get; set; }
        public string Memo { get; set; }

        //扩展
        public string InventoryClassCode { get; set; }
        public string InventoryClassName { get; set; }
        public string UnitGroupName { get; set; }
        public string MainUnitName { get; set; }
        public string StockUnitName { get; set; }
        public string InventoryTypeCode { get; set; }
        public string InventoryTypeName { get; set; }
        public string InventoryTypeIcon { get; set; }
        public IList<Attachment> InventoryImage { get; set; }

    }
}
