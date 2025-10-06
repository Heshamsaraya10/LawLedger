using Domain.Contracts;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    public class DocumentRepository : GenericRepository<Document> , IDocumentRepository
    {
        public DocumentRepository(LowDbContext lowDbContext) : base(lowDbContext)
        {

        }
    }
}
