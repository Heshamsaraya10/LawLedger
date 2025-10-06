using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Hearing
    {
        public int Id { get; set; }
        public int CaseId { get; set; }
        public Case Case { get; set; }
        public DateTime HearingDate { get; set; }
        public string Outcome { get; set; }
        public string JudgeNameAr { get; set; }
        public string JudgeNameEn { get; set; }
        public int CourtId { get; set; }
        public Court Court { get; set; }
        public bool IsDeleted { get; set; }

    }
}
