namespace Scutum.Hmi
{
    public class ExecResult
    {
        /// <summary>
        /// 调用状态
        /// </summary>
        public ExecStatus Status { get; set; }

        /// <summary>
        /// 解释调用结果，预留
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 返回的数据
        /// </summary>
        public string Data { get; set; }
        /// <summary>
        /// 返回的消息
        /// </summary>
        public ExecMessage Message { get; set; }
    }

    /// <summary>
    /// 异常状态
    /// </summary>
    public enum ExecStatus
    {
        /// <summary>
        /// 成功
        /// </summary>
        Success = 200,
        /// <summary>
        /// 失败
        /// </summary>
        Fail = 400,
        /// <summary>
        /// 异常
        /// </summary>
        Error = 500
    }

    public class ExecMessage
    {
        public string MsgCode { get; set; }
        public string MsgContent { get; set; }
        public object MsgInnerContent { get; set; }

    }
}