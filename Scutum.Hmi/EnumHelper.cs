using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace Scutum.Hmi
{
    /// <summary>
    /// 枚举类型的帮助类
    /// </summary>
    public static class EnumHelper
    {
        public static List<EnumEntry> ConvertToEntryList<T>(IEnumerable<T> excludes = null, Func<string, string, string> resProvider = null)
        {
            var enumType = typeof(T);
            var list = new List<EnumEntry>();
            if (enumType.IsEnum == false) return list;

            T[] aryEnum = Enum.GetValues(enumType) as T[];
            if (aryEnum == null) return list;

            var lstEnums = aryEnum;
            if (excludes != null)
            {
                lstEnums = aryEnum.Except(excludes).ToArray();
            }
           
            foreach (var item in lstEnums)
            {
                string strEnum = item.ToString();
                int rawVal = (int)Convert.ChangeType(item, typeof(int));
                Enum objEnum = Enum.Parse(enumType, strEnum) as Enum;
                var entry = new EnumEntry();
                entry.Key = string.Format("{0}.{1}", enumType.Name, strEnum);
                entry.Value = rawVal;
                if (resProvider != null)
                {
                    entry.Name = resProvider(entry.Key, "Name");
                    entry.Description = resProvider(entry.Key, "Description");
                }
                else
                {
                    entry.Name = strEnum;
                    entry.Description = GetDescription(objEnum);
                }
                list.Add(entry);
            }

            list = list.OrderBy(l => l.Value).ToList();
            return list;
        }

        /// <summary>
        /// 取得枚举类型的说明文字
        /// </summary>
        /// <param name="objEnum"></param>
        /// <returns></returns>
        public static string GetDescription(Enum objEnum)
        {
            Type typeDescription = typeof(DescriptionAttribute);
            Type typeField = objEnum.GetType();
            string strDesc = string.Empty;
            try
            {
                FieldInfo field = typeField.GetField(objEnum.ToString());
                var arr = field.GetCustomAttributes(typeDescription, true);
                if (arr.Length > 0)
                {
                    strDesc = (arr[0] as DescriptionAttribute).Description;
                }
                else
                {
                    strDesc = field.Name;
                }
            }
            catch
            {
                strDesc = string.Empty;
            }

            return strDesc;
        }

        /// <summary>
        /// 取得枚举类型的Display属性
        /// </summary>
        /// <param name="objEnum"></param>
        /// <returns></returns>
        public static DisplayAttribute[] GetDisplayAttributs(Enum objEnum)
        {
            var typeDisplayName = typeof(DisplayAttribute);
            var typeField = objEnum.GetType();
            try
            {
                var field = typeField.GetField(objEnum.ToString());
                var arr = field.GetCustomAttributes(typeDisplayName, true);
                return arr.OfType<DisplayAttribute>().ToArray();
            }
            catch
            {
                return new DisplayAttribute[0];
            }
        }

        /// <summary>
        /// 把值转换为相应的枚举类型
        /// </summary>
        /// <typeparam name="T">枚举类型</typeparam>
        /// <param name="rawVal">值</param>
        /// <param name="defVal">默认值</param>
        /// <returns></returns>
        public static T ConvertToEnum<T>(string rawVal, T defVal = default) where T : struct
        {
            T objEnum;
            Type typeEnum = typeof(T);
            if (string.IsNullOrEmpty(rawVal)) return defVal;
            //objEnum = (T)Enum.Parse(typeEnum, rawVal.ToString());
            if (!Enum.TryParse(rawVal, out objEnum) || !Enum.IsDefined(typeEnum, objEnum))
            {
                objEnum = defVal;
            }
            return objEnum;
        }

    }

}
