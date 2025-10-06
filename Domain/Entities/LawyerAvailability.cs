using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class LawyerAvailability
    {
        public int Id { get; set; }
        public int LawyerId { get; set; }
        public Lawyer Lawyer { get; set; }

        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}
