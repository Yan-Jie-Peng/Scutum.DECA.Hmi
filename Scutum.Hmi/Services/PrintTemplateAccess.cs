using System;
using System.Collections.Generic;
using System.Linq;
using Scutum.Hmi.Api;

namespace Scutum.Hmi.Services
{
    /// <summary>
    /// 打印模板客户端白名单：复用 PrintTemplateDto.Memo，逗号分隔 CPUID；空=不限制。
    /// </summary>
    public static class PrintTemplateAccess
    {
        private static readonly char[] Separators = { ',', '，', ';', '；' };

        public static bool IsAllowed(PrintTemplateDto template, string cpuId = null)
        {
            if (template == null)
                return false;

            var memo = template.Memo?.Trim();
            if (string.IsNullOrEmpty(memo))
                return true;

            cpuId = (cpuId ?? ClientIdentityHelper.GetCpuId())?.Trim();
            if (string.IsNullOrEmpty(cpuId))
                return false;

            return memo.Split(Separators, StringSplitOptions.RemoveEmptyEntries)
                .Any(part => string.Equals(part.Trim(), cpuId, StringComparison.OrdinalIgnoreCase));
        }

        public static IList<PrintTemplateDto> FilterForCurrentClient(IEnumerable<PrintTemplateDto> templates)
        {
            var cpuId = ClientIdentityHelper.GetCpuId();
            return (templates ?? Enumerable.Empty<PrintTemplateDto>())
                .Where(t => IsAllowed(t, cpuId))
                .ToList();
        }

        public static void EnsureAllowed(PrintTemplateDto template)
        {
            if (IsAllowed(template))
                return;

            var name = template?.PrintTemplateName ?? "?";
            var cpu = ClientIdentityHelper.GetCpuId();
            throw new InvalidOperationException(
                "当前客户端无权使用模板「" + name + "」。本机 CPUID："
                + (string.IsNullOrEmpty(cpu) ? "(无法读取)" : cpu));
        }
    }
}
