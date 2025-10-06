using Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly LowDbContext _context;
        private readonly DbSet<T> _dbSet;
        public GenericRepository(LowDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public T Add(T entity)
        {
            var result = _dbSet.Add(entity);
            return result.Entity;
        }

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

        public IEnumerable<T> AddRange(IEnumerable<T> entities)
        {
            _dbSet.AddRange(entities);
            return entities;
        }

        public async Task<bool> AddRangeAsync(List<T> entities)
        {
            await _dbSet.AddRangeAsync(entities);
            return true;
        }

        public IQueryable<T> AsQueryable()
        {
            return _dbSet.AsQueryable();
        }

        public IQueryable<T> AsQueryable(Expression<Func<T, bool>> predict)
        {
            return _dbSet.AsQueryable().Where(predict);
        }

        public long Count(Expression<Func<T, bool>> predict)
        {
            return _dbSet.Where(predict).Count();
        }

        public async Task<long> CountAsync(Expression<Func<T, bool>> predict)
        {
            return _dbSet.Where(predict).Count();
        }

        public void Delete(T entity)
        {
            var exist = _dbSet.Find(entity);
            if (exist == null)
                throw new Exception("Entity not found");
            _dbSet.Remove(exist);
        }

        public void Delete(object id)
        {
            var exist = _dbSet.Find(id);
            if (exist == null)
                throw new Exception("Entity not found");
            _dbSet.Remove(exist);
        }

        public void Delete(long id)
        {
            var exist = _dbSet.Find(id);

            if (exist == null)
                throw new Exception("Entity not found");

            _dbSet.Remove(exist);
        }

        public async Task DeleteAsync(object id)
        {
            var exist = _dbSet.Find(id);
            if (exist == null)
                throw new Exception("Entity not found");
            _dbSet.Remove(exist);
        }

        public async Task DeleteAsync(T entity)
        {
            var exist = await _dbSet.FindAsync(entity);
            if (exist == null)
                throw new Exception("Entity not found");
            _dbSet.Remove(exist);
        }

        public void DeleteRange(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
        }

        public async Task<T> FindAsync(params object[] keyValues)
        {
            return await _dbSet.FindAsync(keyValues);
        }

        public IQueryable<T> GetAll()
        {
            return _dbSet;
        }

        public async Task<T> GetAsync(Expression<Func<T, bool>> predict)
        {
            return await _dbSet.AsNoTracking().Where(predict).FirstOrDefaultAsync(predict);
        }

        public async Task<T> GetAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IIncludableQueryable<T, object>> include = null)
        {
            IQueryable<T> query = _dbSet;
            if (include != null)
            {
                query = include(query);
            }

            return await query.FirstOrDefaultAsync(predicate); 
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public T Update(T entity)
        {
            var result = _dbSet.Update(entity);
            return result.Entity;
        }
    }
}
