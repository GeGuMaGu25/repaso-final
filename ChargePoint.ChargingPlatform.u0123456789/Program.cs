using ChargePoint.ChargingPlatform.u0123456789.Backbone.Application.Acl;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Application.Internal.QueryServices;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Application.QueryServices;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Repositories;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Interfaces.Acl;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Application.CommandServices;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Application.Internal.CommandServices;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Repositories;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Domain.Repositories;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Infrastructure.Mediator.Cortex.Configuration;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Infrastructure.Pipeline.Middleware.Extensions;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Resources;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Resources.Errors;
using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Scalar.AspNetCore;
using ProblemDetailsFactory = ChargePoint.ChargingPlatform.u0123456789.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization();

// Add Database Connection

// Configure Database Context and route EF logs through the app logger pipeline.
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionStringTemplate = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionStringTemplate))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    var connectionString = Environment.ExpandEnvironmentVariables(connectionStringTemplate);
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    options.UseMySQL(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .AddInterceptors(serviceProvider.GetRequiredService<DispatchDomainEventsInterceptor>())
        .EnableDetailedErrors();

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

// Resources are resolved by the full name of their marker classes (e.g. Shared.Resources.Errors.ErrorMessages)
builder.Services.AddLocalization();

// Explicitly register IStringLocalizer for ErrorMessages and Commons
builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services.AddSingleton<IStringLocalizer<CommonMessages>, StringLocalizer<CommonMessages>>();

// Register the custom ProblemDetailsFactory
builder.Services.AddSingleton<ProblemDetailsFactory>();

// OpenAPI / Scalar documentation
builder.Services.AddOpenApi();

// Dependency Injection

// Shared Bounded Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<DispatchDomainEventsInterceptor>();

// Backbone Bounded Context
builder.Services.AddScoped<IChargingStationRepository, ChargingStationRepository>();
builder.Services.AddScoped<IChargingStationQueryService, ChargingStationQueryService>();
builder.Services.AddScoped<IBackboneContextFacade, BackboneContextFacade>();

// Charging Bounded Context
builder.Services.AddScoped<IChargingSessionRepository, ChargingSessionRepository>();
builder.Services.AddScoped<IChargingSessionCommandService, ChargingSessionCommandService>();

// Mediator Configuration

// Add Mediator Injection Configuration
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(LoggingCommandBehavior<>));
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(ExceptionHandlingCommandBehavior<>));
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(TransactionCommandBehavior<>));

// Add Cortex Mediator for Event Handling
builder.Services.AddCortexMediator(
    [typeof(Program)]);

var app = builder.Build();

// Apply pending migrations and seed the initial data on startup (safe to call even when schema is up to date)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
app.UseGlobalExceptionHandler();

var supportedCultures = new[] { "en", "en-US", "es", "es-PE" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
