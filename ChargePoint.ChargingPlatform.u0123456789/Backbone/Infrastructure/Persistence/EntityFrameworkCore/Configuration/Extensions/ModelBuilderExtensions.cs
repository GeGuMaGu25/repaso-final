using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
///     Model builder extensions for the Backbone bounded context.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public static class ModelBuilderExtensions
{
    /// <summary>
    ///     Applies the Backbone bounded context configuration to the model builder.
    /// </summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplyBackboneConfiguration(this ModelBuilder builder)
    {
        // Backbone Context

        builder.Entity<ChargingStation>().HasKey(s => s.Id);
        builder.Entity<ChargingStation>().Property(s => s.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<ChargingStation>().Property(s => s.SerialCode).IsRequired().HasMaxLength(20);
        builder.Entity<ChargingStation>().Property(s => s.ConnectorModel).IsRequired().HasMaxLength(50);
        builder.Entity<ChargingStation>().OwnsOne(s => s.WarrantyPeriod,
            p =>
            {
                p.WithOwner().HasForeignKey("Id");
                p.Property(w => w.StartDate).HasColumnName("WarrantyStartDate").IsRequired();
                p.Property(w => w.EndDate).HasColumnName("WarrantyEndDate").IsRequired();
            });
        builder.Entity<ChargingStation>().Navigation(s => s.WarrantyPeriod).IsRequired();
        builder.Entity<ChargingStation>().Property(s => s.ActiveSessionId);

        // The operational status is calculated as an invariant, so it is not persisted
        builder.Entity<ChargingStation>().Ignore(s => s.OperationalStatus);
    }
}
