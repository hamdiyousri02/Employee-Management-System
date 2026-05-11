using Demo.DataAccess.Models.Shared;
using System.Linq.Expressions;

namespace Demo.DataAccess.Repositories
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(bool WithTracking = false);

        IEnumerable<TResult> GetAll<TResult>(Expression<Func<TEntity, TResult>> selector);

        IEnumerable<TEntity> GetAll(Expression<Func<TEntity, bool>> Predicate);

        Task<TEntity?> GetByIdAsync(int id);

        void Add(TEntity entity);

        void Update(TEntity entity);

        void Remove(TEntity entity);
    }
}