using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DentalManager.Infrastructure.Data;

public static class ApplicationDbContextExtensions
{
    public static DbContextOptionsBuilder UseApplicationDbContext(
        this DbContextOptionsBuilder builder,
        string connectionString)
    {
        return builder.UseNpgsql(connectionString);
    }
    
    public static IServiceCollection AddApplicationDbContext(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));
        
        return services;
    }
}