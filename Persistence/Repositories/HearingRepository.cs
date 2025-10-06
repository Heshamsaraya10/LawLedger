using Domain.Contracts;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    public class HearingRepository : GenericRepository<Hearing>, IHearingRepository
    {
        public HearingRepository(LowDbContext lowDbContext) : base(lowDbContext)
        {
            
        }
    }
}
