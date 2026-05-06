namespace Scutum.Hmi.Dtos
{
    /// <summary>
    /// 工序
    /// </summary>
    public partial class Process
    {
        public int ProcessID { get; set; }
        public int ProcessFlowID { get; set; }
        public int ProcessSN { get; set; }
        public string ProcessCode { get; set; }
        public string ProcessName { get; set; }
        public string Memo { get; set; }

        //扩展
        public string ProcessFlowName { get; set; }
        public string ProcessFlowVersion { get; set; }
        public string ProcessFlowStatus { get; set; }
    }
}
