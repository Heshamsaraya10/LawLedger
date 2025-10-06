using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.BookingDtos
{
    public class ConsultationBookingDto
    {
        public int ClientId { get; set; }
        public int LawyerId { get; set; }
        public DateTime ScheduledAt { get; set; }
        public int DurationMinutes { get; set; } = 60;
        public string Notes { get; set; }


    }
}
