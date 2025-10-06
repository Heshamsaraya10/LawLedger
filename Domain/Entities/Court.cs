using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Court
    {
        public int Id { get; set; }
        public string NameArabic { get; set; }
        public string NameEnglish { get; set; }
        public string Location { get; set; }
        public ICollection<Hearing> Hearings { get; set; }

        public ICollection<Case> Cases { get; set; }
        public bool IsDeleted { get; set; }

    }
}
