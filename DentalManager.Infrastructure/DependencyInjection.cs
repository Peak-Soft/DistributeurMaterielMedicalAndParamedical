using DentalManager.Application.Common.Interfaces;
using DentalManager.Domain.Interfaces;
using DentalManager.Infrastructure.Audit;
using DentalManager.Infrastructure.Data;
using DentalManager.Infrastructure.Events;
using DentalManager.Infrastructure.Files;
using DentalManager.Infrastructure.Repositories;
using DentalManager.Infrastructure.Seeds;
using DentalManager.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;

namespace DentalManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ===== Database =====
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Database=dentalmanager;Username=postgres;Password=password";

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.EnableRetryOnFailure(3, TimeSpan.FromSeconds(10), null);
                npgsql.CommandTimeout(30);
            });
        });

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        // ===== Repositories =====
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<StockRepository>();
        services.AddScoped<PurchaseRepository>();
        services.AddScoped<TreasuryRepository>();

        // ===== Unit of Work =====
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // ===== Domain Events =====
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        // ===== Application Services =====
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<ICurrentTenantService, CurrentTenantService>();
        services.AddScoped<IDateTimeService, DateTimeService>();
        services.AddScoped<ICounterService, CounterService>();

        // ===== Infrastructure Services =====
        var fileStoragePath = configuration["FileStorage:Path"] ?? Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        services.AddSingleton<IFileService>(sp =>
            new LocalFileService(fileStoragePath, sp.GetRequiredService<ILogger<LocalFileService>>()));

        services.AddSingleton<IExcelService>(sp =>
            new ExcelService(sp.GetRequiredService<ILogger<ExcelService>>()));

        services.AddScoped<IPdfService, PdfService>();
        services.AddScoped<IAuditService, AuditService>();

        // ===== Seeding =====
        services.AddScoped<IDataSeeder, DataSeeder>();

        return services;
    }

    public static void ConfigureSerilog(this IHostBuilder hostBuilder, IConfiguration configuration)
    {
        hostBuilder.UseSerilog((context, loggerConfig) =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "Host=localhost;Database=dentalmanager;Username=postgres;Password=password";

            loggerConfig
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.Hosting.Lifetime", Serilog.Events.LogEventLevel.Information)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("Application", "DentalManager")
                .Enrich.WithProperty("Environment", context.HostingEnvironment.EnvironmentName)

                // Console — always
                .WriteTo.Console(
                    outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")

                // File — rotate daily, keep 30 days
                .WriteTo.File(
                    path: "logs/dentalmanager-.log",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}",
                    shared: true);
        });
    }
}
