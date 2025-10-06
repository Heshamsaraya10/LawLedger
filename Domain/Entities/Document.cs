using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Document
    {
        public int Id { get;  set; }
        public int CaseId { get;  set; }
        public string FileNameAr { get; set; }
        public string FileNameEn { get; set; }
        public string FilePath { get; set; } 
        public string ContentType { get; set; } 
        public long FileSize { get;  set; } 
        public DateTime UploadedAt { get;  set; } = DateTime.Now;
        public int UploadedByUserId { get;  set; }
        public Case Case { get;  set; }
        public bool IsDeleted { get; set; } 
    }
}
