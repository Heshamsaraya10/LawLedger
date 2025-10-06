using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IGenericRepository<T> where T : class
    {
        T Add(T entity);
        Task AddAsync(T entity);
        IEnumerable<T> AddRange(IEnumerable<T> entities);
        Task<bool> AddRangeAsync(List<T> entities);
        IQueryable<T> GetAll();
        Task<T> GetAsync(Expression<Func<T, bool>> predict);
        Task<T> GetAsync(Expression<Func<T, bool>> predicate,
                 Func<IQueryable<T>, IIncludableQueryable<T, object>> include = null);
        Task<T> GetByIdAsync(int id);

        T Update(T entity);

        Task DeleteAsync(T entity);
        void DeleteRange(IEnumerable<T> entities);
        void Delete(T entity);
        Task<long> CountAsync(Expression<Func<T, bool>> predict);
        long Count(Expression<Func<T, bool>> predict);

        IQueryable<T> AsQueryable();
        IQueryable<T> AsQueryable(Expression<Func<T, bool>> predict);

        Task<T> FindAsync(params object[] keyValues);
    }
}

