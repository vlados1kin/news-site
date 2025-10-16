using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NewsSite.Domain.Models;

namespace NewsSite.Persistence;

public class NewsDbContext(DbContextOptions<NewsDbContext> options) : IdentityDbContext(options)
{
    public DbSet<News> News { get; set; }
}