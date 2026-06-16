using DentalManager.Application.Common.Behaviors;
using DentalManager.Application.Features.Patients;
using DentalManager.Infrastructure;
using DentalManager.Infrastructure.Data;
using DentalManager.Infrastructure.Seeds;
using FluentValidation;
using Mapster;
using MapsterMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Serilog;

// === Serilog EARLY (before anything else) ===
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting DentalManager application");

    var builder = WebApplication.CreateBuilder(args);

    // === Serilog with full config ===
    builder.Host.ConfigureSerilog(builder.Configuration);

    // === Infrastructure DI ===
    builder.Services.AddInfrastructure(builder.Configuration);

    // === Mapster ===
    var config = TypeAdapterConfig.GlobalSettings;
    config.Scan(typeof(CreatePatientCommand).Assembly);
    builder.Services.AddSingleton(config);
    builder.Services.AddScoped<IMapper, Mapper>();

    // === MediatR ===
    var assembly = typeof(CreatePatientCommand).Assembly;
    builder.Services.AddMediatR(cfg =>
    {
        cfg.RegisterServicesFromAssembly(assembly);
        cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
        cfg.AddOpenBehavior(typeof(UnhandledExceptionBehavior<,>));
    });

    // === Validation ===
    builder.Services.AddValidatorsFromAssemblyContaining<CreatePatientCommandValidator>();

    // === Blazor + MVC ===
    builder.Services.AddRazorComponents().AddInteractiveServerComponents();
    builder.Services.AddServerSideBlazor();
    builder.Services.AddControllers();
    builder.Services.AddRazorPages();

    var app = builder.Build();

    // === Auto-migrate / seed ===
    using (var scope = app.Services.CreateScope())
    {
        var seeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
        await seeder.EnsureDatabaseCreatedAsync();
        await seeder.SeedAsync();
    }

    // === HTTP pipeline ===
    if (app.Environment.IsDevelopment())
        app.UseDeveloperExceptionPage();
    else
        app.UseExceptionHandler("/Error");

    app.UseHsts();
    app.UseStaticFiles();
    app.UseRouting();
    app.MapRazorPages();
    app.MapControllers();
    app.MapBlazorHub();
    app.MapFallbackToPage("/_Host");

    Log.Information("DentalManager started successfully");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
