using System;
using System.Collections.Generic;

namespace Scutum.Hmi.Api
{
    public class PrintTemplateDto
    {
        public int PrintTemplateId { get; set; }
        public string PrintTemplateName { get; set; }
        public string DataSourceName { get; set; }
        public string ServerPath { get; set; }
        public string FileType { get; set; }
        public string FileName { get; set; }
        public string FileMD5 { get; set; }
        public string ServerFileName { get; set; }
        public byte[] TemplateFile { get; set; }
        public DateTime? UploadDateTime { get; set; }
        public string Memo { get; set; }

        /// <summary>
        /// 模板自定义字段
        /// </summary>
        public List<TemplateCustomFieldDto> TemplateCustomField { get; set; } = new List<TemplateCustomFieldDto>();
    }
}
