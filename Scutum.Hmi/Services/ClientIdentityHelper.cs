using System;
using System.Management;

namespace Scutum.Hmi.Services
{
    /// <summary>
    /// 读取本机硬件标识，供打印模板客户端白名单校验。
    /// </summary>
    public static class ClientIdentityHelper
    {
        private static string _cpuId;
        private static bool _loaded;

        /// <summary>本机 CPUID（Win32_Processor.ProcessorId）；读取失败返回空字符串。</summary>
        public static string GetCpuId()
        {
            if (_loaded)
                return _cpuId ?? string.Empty;

            _loaded = true;
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor"))
                using (var results = searcher.Get())
                {
                    foreach (ManagementObject obj in results)
                    {
                        using (obj)
                        {
                            var id = (obj["ProcessorId"] as string)?.Trim();
                            if (!string.IsNullOrEmpty(id))
                            {
                                _cpuId = id;
                                return _cpuId;
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // WMI 不可用时视为无法识别客户端
            }

            _cpuId = string.Empty;
            return _cpuId;
        }
    }
}
