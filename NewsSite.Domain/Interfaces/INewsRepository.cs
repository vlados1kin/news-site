using NewsSite.Domain.Models;

namespace NewsSite.Domain.Interfaces;

public interface INewsRepository : IBaseRepository<News>
{
    Task<List<News>> GetLatestNewsAsync(int quantity, bool trackChanges, CancellationToken cancellationToken);
}