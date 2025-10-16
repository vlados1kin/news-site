using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace NewsSite.Persistence.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddNewsDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<NewsDbContext>(options => options.UseSqlite(connectionString));
        
        services.AddIdentityCore<IdentityUser>().AddEntityFrameworkStores<NewsDbContext>();

        return services;
    }
}