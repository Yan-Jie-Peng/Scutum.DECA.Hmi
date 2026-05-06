using System;

namespace Scutum.Hmi.Dtos
{
    public partial class WorkShift
    {
        public int WorkShiftID { get; set; }
        public string WorkShiftCode { get; set; }
        public string WorkShiftName { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int IsCrossDay { get; set; }
        public string Memo { get; set; }
    }
}
