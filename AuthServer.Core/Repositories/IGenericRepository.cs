using System.Linq.Expressions;

namespace AuthServer.Core.Repositories
{
   public interface IGenericRepository<TEntity> where TEntity : class
    {
        Task<TEntity?> GetByIdAsync(int id);
        Task<IEnumerable<TEntity>> GetAllAsync();

        IQueryable<TEntity> Where(Expression<Func<TEntity, bool>> predicate);

        Task AddAsync(TEntity entity);
        // Bir entity silenene kadar statei delete olarak isaretler. Ondan dolayi asenkron metodu yoktur.
        // Savechange cagrilirna kadar entity silinmez. Savechange cagirilinca entity silinir.
        void Remove(TEntity entity);
        TEntity Update(TEntity entity);
    }
}
