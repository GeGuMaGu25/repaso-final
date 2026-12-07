using ChargePoint.ChargingPlatform.u0123456789.Backbone.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Infrastructure.Persistence.EntityFrameworkCore.Seeders;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace ChargePoint.ChargingPlatform.u0123456789.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>
///     Application database context for the EV Charging Management Platform
/// </summary>
/// <param name="options">
///     The options for the database context
/// </param>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        // Apply audit timestamp interceptor for all IAuditableEntity implementations
        builder.AddInterceptors(new AuditableEntityInterceptor());

        // Seed the initial charging stations asynchronously when the database is migrated
        builder.UseAsyncSeeding(async (context, _, cancellationToken) =>
            await context.SeedChargingStationsAsync(cancellationToken));

        base.OnConfiguring(builder);
    }

    /// <summary>
    ///     On creating the database model
    /// </summary>
    /// <remarks>
    ///     This method is used to create the database model for the application.
    /// </remarks>
    /// <param name="builder">
    ///     The model builder for the database context
    /// </param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Backbone Context
        builder.ApplyBackboneConfiguration();

        // Charging Context
        builder.ApplyChargingConfiguration();


        // General Naming Convention for the database objects
        builder.UseSnakeCaseNamingConvention();
    }
}
