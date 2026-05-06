using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Hmi
{
    /// <summary>
    /// 枚举实体类
    /// </summary>
    public class EnumEntry
    {
        /// <summary>
        /// 枚举类型Key
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// 枚举类型的名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 枚举值
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// 枚举类型的文字描述
        /// </summary>
        public string Description { get; set; }

    }

}
