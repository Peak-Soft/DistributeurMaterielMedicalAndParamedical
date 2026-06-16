using DentalManager.Application.Common.Interfaces;
using DentalManager.Infrastructure.Data;
using DentalManager.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Design-time factory used by 'dotnet ef migrations' commands.
/// Avoids needing real HTTP context / tenant at design time.
/// </summary>
public static class DesignTimeDbContextFactory
{
    public static ApplicationDbContext CreateDbContext(string[] args)
    {
        var basePath = Directory.GetCurrentDirectory();

        // Try WebUI folder first (where dotnet ef is typically run from)
        var webUiPath = Path.Combine(basePath, "DentalManager.WebUI");
        var configPath = File.Exists(Path.Combine(webUiPath, "appsettings.json"))
            ? webUiPath
            : basePath;

        var configuration = new ConfigurationBuilder()
            .SetBasePath(configPath)
            .AddJsonFile(Path.Combine(configPath, "appsettings.json"), optional: false)
            .AddJsonFile(Path.Combine(configPath, "appsettings.Development.json"), optional: true)
            .AddEnvironmentVariables()
            .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Database=dentalmanager;Username=postgres;Password=ounmadhr";

        var services = new ServiceCollection();

        // Minimal design-time services (no HTTP context needed)
        services.AddScoped<ICurrentUserService, DesignTimeCurrentUserService>();
        services.AddScoped<ICurrentTenantService, DesignTimeCurrentTenantService>();
        services.AddScoped<IDateTimeService, DesignTimeDateTimeService>();

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

        var serviceProvider = services.BuildServiceProvider();

        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        return context;
    }
}

// Design-time stubs — no real HTTP needed
public class DesignTimeCurrentUserService : ICurrentUserService
{
    public Guid UserId => Guid.Empty;
    public string? UserName => "design-time";
    public Guid? TenantId => Guid.Empty;
    public bool IsAuthenticated => false;
    public IEnumerable<string> Roles => Enumerable.Empty<string>();
}

public class DesignTimeCurrentTenantService : ICurrentTenantService
{
    public Guid TenantId => Guid.Empty;
    public void SetTenantId(Guid tenantId) { }
}

public class DesignTimeDateTimeService : IDateTimeService
{
    public DateTime Now => DateTime.Now;
    public DateTime UtcNow => DateTime.UtcNow;
}
