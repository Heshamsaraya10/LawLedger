using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Shared.Pagination
{
    public record PaginatedResult<TData>(int pageInex, int pageSize, int totalCount, IEnumerable<TData> data)
    { 
        public int TotalPages => (int)Math.Ceiling(totalCount / (double)pageSize);
    } 
}