using Domain.Contracts;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    public class LawyerAvailabilityRepository : GenericRepository<LawyerAvailability> , ILawyerAvailabilityRepository
    {
        public LawyerAvailabilityRepository(LowDbContext lowDbContext) : base(lowDbContext)
        {
            
        }
    }
}
