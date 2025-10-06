using Domain.Contracts;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    public class ClientRepository : GenericRepository<Client> , IClientRepository
    {
        public ClientRepository(LowDbContext lowDbContext) : base(lowDbContext)
        {
            
        }
    }
}
