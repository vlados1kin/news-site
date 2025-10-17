using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NewsSite.Domain.Models;
using NewsSite.Persistence.Configurations;

namespace NewsSite.Persistence;

public class NewsDbContext(DbContextOptions<NewsDbContext> options) : IdentityDbContext(options)
{
    public DbSet<News> News { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new NewsConfiguration());
        
        base.OnModelCreating(builder);
    }
}