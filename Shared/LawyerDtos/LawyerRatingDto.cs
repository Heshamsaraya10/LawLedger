using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.LawyerDtos
{
    public class LawyerRatingDto
    {
        public int Id { get; set; }
        public int LawyerId { get; set; }
        public int ClientId { get; set; }
        public string Comment { get; set; }
        public int Score { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
