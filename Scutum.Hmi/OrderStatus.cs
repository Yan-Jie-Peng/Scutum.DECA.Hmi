using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Hmi
{
    public enum OrderStatus
    {
        /// <summary>
        /// 创建
        /// </summary>
        [Description("创建")]
        Created = 100,
        /// <summary>
        /// 审核
        /// </summary>
        [Description("审核")]
        Checked = 200,
        /// <summary>
        /// 执行
        /// </summary>
        [Description("执行")]
        Execution = 210,
        /// <summary>
        /// 暂停
        /// </summary>
        [Description("暂停")]
        Suspended = 220,
        /// <summary>
        /// 完成
        /// </summary>
        [Description("完成")]
        Completed = 300,
        /// <summary>
        /// 关闭
        /// </summary>
        [Description("关闭")]
        Closed = 400
    }
}
