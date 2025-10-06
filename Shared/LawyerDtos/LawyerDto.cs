using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.LawyerDtos
{
    public class LawyerDto
    {

        public int Id { get; private set; }

        public string NameArabic { get; set; }
        public string NameEnglish { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string BarLicenseNumber { get; set; }
        public string CasesName { get; set; }


    }
}
