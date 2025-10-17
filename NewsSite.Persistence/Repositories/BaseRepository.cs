using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NewsSite.Domain.Interfaces;
using NewsSite.Domain.Models;

namespace NewsSite.Persistence.Repositories;

public abstract class BaseRepository<T>(NewsDbContext dbContext) : IBaseRepository<T> where T : BaseEntity
{
    public async Task<List<T>> FindAllAsync(bool trackChanges, CancellationToken cancellationToken = default)
    {
        return !trackChanges
            ? await dbContext.Set<T>().AsNoTracking().ToListAsync(cancellationToken)
            : await dbContext.Set<T>().ToListAsync(cancellationToken);
    }

    public async Task<List<T>> FindByConditionAsync(Expression<Func<T, bool>> expression, bool trackChanges, CancellationToken cancellationToken = default)
    {
        return !trackChanges
            ? await dbContext.Set<T>().Where(expression).AsNoTracking().ToListAsync(cancellationToken)
            : await dbContext.Set<T>().Where(expression).ToListAsync(cancellationToken);
    }

    public Task<T?> FindByIdAsync(int id, bool trackChanges, CancellationToken cancellationToken = default)
    {
        return !trackChanges 
            ? dbContext.Set<T>().AsNoTracking().SingleOrDefaultAsync(i => i.Id == id, cancellationToken)
            : dbContext.Set<T>().SingleOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public void Create(T entity)
    {
        dbContext.Set<T>().Add(entity);
    }

    public void Update(T entity)
    {
        dbContext.Set<T>().Update(entity);
    }

    public void Delete(T entity)
    {
        dbContext.Set<T>().Remove(entity);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}