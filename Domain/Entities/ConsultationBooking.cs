using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ConsultationBooking
    {
        public int Id { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; }

        public int LawyerId { get; set; }
        public Lawyer Lawyer { get; set; }
        public DateTime ScheduledAt { get; set; }  
        public int DurationMinutes { get; set; } = 60;
        public string Notes { get; set; } 
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public bool IsDeleted { get; set; }

    }
}
