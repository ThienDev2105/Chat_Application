using ChatApp.BusinessObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Repositories
{
    public class BaseRepository<T>(AppDbContext _dbContext) : IBaseRepository<T> where T : class
    {
        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbContext.Set<T>().FindAsync(id);
        }
        public async Task<T?> GetTokenByIdAsync(Guid id)
        {
            return await _dbContext.Set<T>().FindAsync(id);
        }

        public IQueryable<T> GetQueryable()
        {
            return _dbContext.Set<T>().AsNoTracking();
        }
        public async Task<IEnumerable<T>> GetAllIncludeAsync(
    Func<IQueryable<T>, IQueryable<T>> include = null)
        {
            IQueryable<T> query = _dbContext.Set<T>();

            if (include != null)
            {
                query = include(query);
            }

            query = query.AsNoTracking(); //them

            return await query.ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAllByInformationAsync(Expression<Func<T, bool>> where = null, bool asNoTracking = true)
        {
            return asNoTracking
                ? await _dbContext.Set<T>().Where(where).AsNoTracking().ToListAsync()
                : await _dbContext.Set<T>().Where(where).ToListAsync();
        }
        public async Task<T?> GetByInformationAsync(
    Expression<Func<T, bool>> where,
    Func<IQueryable<T>, IQueryable<T>>? include = null,
    bool asNoTracking = true)
        {
            IQueryable<T> query = _dbContext.Set<T>();

            if (asNoTracking)
                query = query.AsNoTracking();

            if (include != null)
                query = include(query);

            return await query.FirstOrDefaultAsync(where);
        }

        public async Task<IEnumerable<T>> GetDataAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IQueryable<T>> include = null)
        {
            IQueryable<T> query = _dbContext.Set<T>();

            query = query.Where(predicate);

            // Nếu có include, thực hiện include các bảng liên quan
            if (include != null)
            {
                query = include(query);
            }
            return await query.AsNoTracking().ToListAsync();
        }
        public async Task<T> AddAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            return entity;
        }

        public async Task DeleteAsync(int id) 
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
                _dbContext.Set<T>().Remove(entity);
        }
        public async Task DeleteToken(Guid id)
        {
            var entity = await GetTokenByIdAsync(id);
            if (entity != null)
                _dbContext.Set<T>().Remove(entity);
        }


        public void DeleteRange(IEnumerable<T> entities)
        {
            _dbContext.Set<T>().RemoveRange(entities);
        }

        public async Task<bool> ExistAsync(int id)
        {
            var exists = await _dbContext.Set<T>().FindAsync(id) != null;
            return exists;
        }

        public Task UpdateAsync(T entity)
        {
            if (entity != null)
                _dbContext.Entry(entity).State = EntityState.Modified;
            return Task.CompletedTask;
        }
    }
}
