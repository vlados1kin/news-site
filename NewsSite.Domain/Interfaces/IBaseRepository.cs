using System.Linq.Expressions;

namespace NewsSite.Domain.Interfaces;

public interface IBaseRepository<T> where T : class
{
    Task<List<T>> FindAllAsync(bool trackChanges, CancellationToken cancellationToken = default);
    Task<List<T>> FindByConditionAsync(Expression<Func<T, bool>> expression, bool trackChanges, CancellationToken cancellationToken = default);
    Task<T?> FindByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default);
    void Create(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}