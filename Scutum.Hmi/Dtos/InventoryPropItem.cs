using System;
using System.Collections.Generic;

namespace Scutum.Hmi.Dtos
{
    public partial class InventoryPropItem
    {
        public int InventoryPropItemID { get; set; }
        public int InventoryID { get; set; }
        public int InventoryPropID { get; set; }
        public string InventoryPropValue { get; set; }

        public string InventoryPropCode { get; set; }
        public string InventoryPropName { get; set; }
    }
}
