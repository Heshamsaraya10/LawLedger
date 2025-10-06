using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.CourtDtos
{
    public class HearingDto
    {
        public int CaseId { get; set; }
        public int CourtId { get; set; }
        public string CaseName { get; set; }
        public DateTime HearingDate { get; set; }
        public string Outcome { get; set; }
        public string JudgeNameAr { get; set; }
        public string JudgeNameEn { get; set; }
    }
}
