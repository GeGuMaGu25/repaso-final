using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
///     Model builder extensions for the Charging bounded context.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public static class ModelBuilderExtensions
{
    /// <summary>
    ///     Applies the Charging bounded context configuration to the model builder.
    /// </summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplyChargingConfiguration(this ModelBuilder builder)
    {
        // Charging Context

        builder.Entity<ChargingSession>().HasKey(s => s.Id);
        builder.Entity<ChargingSession>().Property(s => s.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<ChargingSession>().Property(s => s.StationId).IsRequired();
        builder.Entity<ChargingSession>().Property(s => s.EnergyDeliveredInKwh).IsRequired().HasPrecision(10, 3);
        builder.Entity<ChargingSession>().Property(s => s.SessionStatus).IsRequired().HasConversion<string>()
            .HasMaxLength(20);
        builder.Entity<ChargingSession>().Property(s => s.StartedAt).IsRequired();
    }
}
