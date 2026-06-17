using System.Collections.Generic;
using Scutum.Hmi.Api;

namespace Scutum.Hmi
{
    public static class WorkOrderPrintHelper
    {
        public static List<WorkOrderDto> CloneForPrint(WorkOrderDto source, int labelCount)
        {
            var list = new List<WorkOrderDto>();
            if (source == null || labelCount <= 0)
                return list;
            for (int i = 0; i < labelCount; i++)
                list.Add(source);
            return list;
        }
    }
}
