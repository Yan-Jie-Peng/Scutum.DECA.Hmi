namespace Scutum.Hmi.Dtos
{
    public partial class WorkCenter
    {
        public int WorkCenterID { get; set; }
        public int AreaID { get; set; }
        public string WorkCenterCode { get; set; }
        public string WorkCenterName { get; set; }
        public string Memo { get; set; }

        public string AreaCode { get; set; }
        public string AreaName { get; set; }
    }
}
