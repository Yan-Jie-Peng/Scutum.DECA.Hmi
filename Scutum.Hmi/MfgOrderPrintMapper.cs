using System;
using Scutum.Hmi.Api;

namespace Scutum.Hmi
{
    public static class MfgOrderPrintMapper
    {
        public static WorkOrderDto ToWorkOrderDto(MfgOrderDto mo)
        {
            if (mo == null)
                return null;

            return new WorkOrderDto
            {
                MfgOrderId = mo.MfgOrderId,
                MfgOrderNo = mo.MfgOrderNo ?? string.Empty,
                ProductCode = mo.ProductCode ?? string.Empty,
                ProductName = mo.ProductName ?? string.Empty,
                ProductModelNo = mo.ProductModelNo ?? string.Empty,
                Qty = mo.Qty,
                Memo = mo.Memo ?? string.Empty,
                WorkOrderDate = mo.MfgOrderDate == default ? DateTime.Today : mo.MfgOrderDate.Date,
                AreaId = mo.AreaId,
                AreaCode = mo.AreaCode,
                AreaName = mo.AreaName,
            };
        }
    }
}
