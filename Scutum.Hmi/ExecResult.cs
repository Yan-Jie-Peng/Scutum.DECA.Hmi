namespace Scutum.Hmi
{
    public class ExecResult<T>
    {
        public ExecStatus Status { get; set; }
        public string Code { get; set; }
        public T Data { get; set; }
        public string ExCode { get; set; }
        public string ExMsg { get; set; }
        public object ExInnerMsg { get; set; }

        public bool IsSuccess => Status == ExecStatus.Success;
    }

    public class ExecResult : ExecResult<object>
    {
    }

    public enum ExecStatus
    {
        Success = 200,
        Fail = 400,
        Error = 500
    }
}
