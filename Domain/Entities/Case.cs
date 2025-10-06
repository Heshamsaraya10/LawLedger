using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Case
    {
        public int Id { get;  set; }
        public string Title { get;  set; }
        public string Description { get;  set; }
        public int ClientId { get;  set; }
        public int AssignedLawyerId { get;  set; }
        public CaseStatus Status { get; set; }
        public DateTime OpenedDate { get; set; }
        public DateTime? ClosedDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public Lawyer Lawyer { get; set; }
        public int LawyerId { get; set; }
        public Client Client { get; set; }
        public ICollection<Document> Documents { get;  set; }
        public DateTime? NextHearingDate { get; set; }
        public ICollection<Hearing> Hearings { get; set; }
        public int CourtId { get; set; }
        public Court Court { get; set; }
        public bool IsDeleted { get; set; }
    }
}
