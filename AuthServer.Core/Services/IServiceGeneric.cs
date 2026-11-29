using SharedLibrary.Models;
using System.Linq.Expressions;

namespace AuthServer.Core.Services
{
    public interface IServiceGeneric<TEntity,TDto> where TEntity : class where TDto : class
    {
        Task<Response<TDto>> GetByIdAsync(int id);
 
        Task<Response<IEnumerable<TDto>>> GetAllAsync();

        Task<Response<IEnumerable<TDto>>> Where(Expression<Func<TEntity, bool>> predicate);

        Task AddAsync(TEntity entity);
        // Bir entity silenene kadar statei delete olarak isaretler. Ondan dolayi asenkron metodu yoktur.
        // Savechange cagrilirna kadar entity silinmez. Savechange cagirilinca entity silinir.
        Task<Response<NoDataDto>> Remove(TEntity entity);
        Task<Response<NoDataDto>> Update(TEntity entity);
    }
}
