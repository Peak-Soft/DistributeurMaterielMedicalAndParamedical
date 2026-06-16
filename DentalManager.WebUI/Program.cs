using DentalManager.Application.Common.Behaviors;
using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Features.Patients;
using DentalManager.Domain.Interfaces;
using DentalManager.Infrastructure.Data;
using DentalManager.Infrastructure.Repositories;
using DentalManager.Infrastructure.Services;
using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Database - register DbContext with interface
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql("Host=localhost;Database=dentalmanager;Username=postgres;Password=password"));
builder.Services.AddScoped<IApplicationDbContext>(provider => 
    provider.GetRequiredService<ApplicationDbContext>());

// Mapster
var config = TypeAdapterConfig.GlobalSettings;
config.Scan(typeof(CreatePatientCommand).Assembly);
builder.Services.AddSingleton(config);
builder.Services.AddScoped<IMapper, Mapper>();

// MediatR
var assembly = typeof(CreatePatientCommand).Assembly;
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
    cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
    cfg.AddOpenBehavior(typeof(UnhandledExceptionBehavior<,>));
});

// Validation
builder.Services.AddValidatorsFromAssemblyContaining<CreatePatientCommandValidator>();

// Repositories
builder.Services.AddScoped<IPatientRepository, PatientRepository>();

// Services
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<ICurrentTenantService, CurrentTenantService>();
builder.Services.AddScoped<IDateTimeService, DateTimeService>();

// Blazor
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddServerSideBlazor();

// Razor Pages
builder.Services.AddControllers();
builder.Services.AddRazorPages();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
app.MapControllers();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();