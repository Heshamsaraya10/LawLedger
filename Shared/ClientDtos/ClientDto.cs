using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.ClientDtos
{
    public record ClientDto
    {
        public int Id { get; private set; }
        public string NameArabic { get; set; }
        public string NameEnglish { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }
        public string CaseName { get; set; }

    }
}
