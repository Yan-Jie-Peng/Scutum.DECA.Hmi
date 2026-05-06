using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Hmi.Dtos
{
    public class Attachment
    {
        public int AttachmentID { get; set; }
        public string SourceType { get; set; }
        public int SourceID { get; set; }
        public string ServerPath { get; set; }
        public string FileType { get; set; }
        public string FileName { get; set; }
        public string FileMD5 { get; set; }

        public string ServerFileName { get; set; }
        public DateTime UploadDateTime { get; set; }
        public string Memo { get; set; }
    }
}
