using Microsoft.EntityFrameworkCore;
using NewsSite.Domain.Interfaces;
using NewsSite.Domain.Models;

namespace NewsSite.Persistence.Repositories;

public sealed class NewsRepository(NewsDbContext dbContext) : BaseRepository<News>(dbContext), INewsRepository
{
    private readonly NewsDbContext _dbContext = dbContext;

    public Task<List<News>> GetLatestNewsAsync(int quantity, bool trackChanges, CancellationToken cancellationToken)
    {
        var query = _dbContext.News.OrderByDescending(news => news.CreatedAt).Take(quantity);

        return trackChanges ? query.ToListAsync(cancellationToken) : query.AsNoTracking().ToListAsync(cancellationToken);
    }
}