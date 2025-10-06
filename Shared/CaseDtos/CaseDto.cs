using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Shared.CaseDtos
{
    public record CaseDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public CaseStatus Status { get; set; }
        public int ClientId { get; set; }
        public int LawyerId { get; set; }
        public DateTime OpenedDate { get; set; }
        public DateTime? ClosedDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? NextHearingDate { get; set; }
        public string LawyerName { get; set; }
        public string CourtName { get; set; }
        public int CourtId { get; set; }

    }
}
