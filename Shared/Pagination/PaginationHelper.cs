using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Pagination
{
    public class PaginationHelper
    {
        public static async Task<PaginatedResult<TData>> CreateAsync<TData>(
          IQueryable<TData> source,
          int pageIndex,
          int pageSize = 10)
        {
            pageIndex = Math.Max(1, pageIndex);

            var totalCount = await source.CountAsync();

            var items = await source
               .Skip((pageIndex - 1) * pageSize)
               .Take(pageSize)
               .ToListAsync();

            return new PaginatedResult<TData>(pageIndex, pageSize, totalCount, items);
        }
    }
}
