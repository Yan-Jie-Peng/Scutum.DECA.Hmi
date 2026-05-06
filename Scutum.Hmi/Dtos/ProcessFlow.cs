using System;
using System.Collections.Generic;

namespace Scutum.Hmi.Dtos
{
    /// <summary>
    /// 工艺路线
    /// </summary>
    public partial class ProcessFlow
    {
        public ProcessFlow()
        {
            Process = new List<Process>();
        }

        public int ProcessFlowID { get; set; }
        public int ProductID { get; set; }
        public string ProcessFlowName { get; set; }
        public string ProcessFlowVersion { get; set; }
        public string ProcessFlowStatus { get; set; }
        public string Operator { get; set; }
        public DateTime OperateDateTime { get; set; }
        public string Verifier { get; set; }
        public DateTime? VerifyDateTime { get; set; }
        public string Publisher { get; set; }
        public DateTime? PublishDateTime { get; set; }
        public string LastUpdateUser { get; set; }
        public DateTime LastUpdateDateTime { get; set; }
        public string Memo { get; set; }

        public virtual IList<Process> Process { get; set; }

        //扩展
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
    }
}
