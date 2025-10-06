using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class LawyerRating
    {
        public int Id { get; set; }
        public int LawyerId { get; set; }
        public Lawyer Lawyer { get; set; }

        public int ClientId { get; set; } 
        public string Comment { get; set; }
        public int Score { get; set; } // 1-5 stars

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
