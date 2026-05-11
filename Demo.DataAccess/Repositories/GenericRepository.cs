using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Models.Shared;
using System.Linq.Expressions;

namespace Demo.DataAccess.Repositories
{
    public class GenericRepository<TEntity>(ApplicationDbContext _dbContext)
        : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        public void Add(TEntity entity) => _dbContext.Set<TEntity>().Add(entity);

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool WithTracking = false)
            => WithTracking ? await _dbContext.Set<TEntity>().Where(E => E.IsDeleted != true).ToListAsync()
            : await _dbContext.Set<TEntity>().Where(E => E.IsDeleted != true).AsNoTracking().ToListAsync();

        public async Task<TEntity?> GetByIdAsync(int id)
            => await _dbContext.Set<TEntity>().FindAsync(id);

        public void Update(TEntity entity)
            => _dbContext.Set<TEntity>().Update(entity);

        public void Remove(TEntity entity)
            => _dbContext.Set<TEntity>().Remove(entity);

        public IEnumerable<TResult> GetAll<TResult>(Expression<Func<TEntity, TResult>> selector)
            => _dbContext.Set<TEntity>().Where(E => E.IsDeleted != true).Select(selector).ToList();

        public IEnumerable<TEntity> GetAll(Expression<Func<TEntity, bool>> Predicate)
            => _dbContext.Set<TEntity>().Where(Predicate).Where(E => E.IsDeleted != true).ToList();
    }
}