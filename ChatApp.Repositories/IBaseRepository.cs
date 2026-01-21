using ChatApp.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Repositories
{
    public interface IBaseRepository<T> where T : class
    {
        public Task<T?> GetByIdAsync(int id);
        public Task<T?> GetTokenByIdAsync(Guid id);
        public IQueryable<T> GetQueryable();
        public Task<IEnumerable<T>> GetAllIncludeAsync(Func<IQueryable<T>, IQueryable<T>> include = null);
        public Task<IEnumerable<T>> GetAllByInformationAsync(Expression<Func<T, bool>> where = null, bool asNoTracking = true);
        public Task<T?> GetByInformationAsync(Expression<Func<T, bool>> where, Func<IQueryable<T>, IQueryable<T>>? include = null, bool asNoTracking = true);
        public Task<IEnumerable<T>> GetDataAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IQueryable<T>> include = null);
        public Task<T> AddAsync(T entity);
        public Task UpdateAsync(T entity);
        public Task DeleteAsync(int id);
        public Task DeleteToken(Guid id);
        public Task<bool> ExistAsync(int id);
        public void DeleteRange(IEnumerable<T> entities);
    }
}
