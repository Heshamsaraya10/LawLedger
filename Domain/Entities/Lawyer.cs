using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Lawyer
    {
        public int Id { get;  set; }
        public string NameArabic { get;  set; }
        public string NameEnglish { get;  set; }
        public string Email { get;  set; }
        public string PhoneNumber { get;  set; }
        public string BarLicenseNumber { get;  set; } 
        public DateTime JoinedDate { get;  set; }
        public ICollection<Case> Cases { get;  set; }

        public ICollection<LawyerRating> Ratings { get; set; }
        public ICollection<ConsultationBooking> Bookings { get; set; }
        public ICollection<LawyerAvailability> Availabilities { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsDeleted { get; set; } 
    }
}
