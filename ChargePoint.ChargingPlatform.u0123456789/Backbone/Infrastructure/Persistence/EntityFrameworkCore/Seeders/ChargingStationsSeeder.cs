using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.Aggregates;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Domain.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Infrastructure.Persistence.EntityFrameworkCore.Seeders;

/// <summary>
///     Seeds the initial charging stations of the EV Charging Management Platform.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public static class ChargingStationsSeeder
{
    /// <summary>
    ///     Seeds the initial charging stations when there are no charging stations yet.
    /// </summary>
    /// <param name="context">The database context.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    public static async Task SeedChargingStationsAsync(this DbContext context, CancellationToken cancellationToken)
    {
        var chargingStations = context.Set<ChargingStation>();
        if (await chargingStations.AnyAsync(cancellationToken)) return;

        chargingStations.AddRange(
            new ChargingStation(1, "CP-6001", "CCS1-Fast", new Period(new DateOnly(2026, 1, 1), new DateOnly(2027, 12, 31))),
            new ChargingStation(2, "CP-6002", "Type2-AC", new Period(new DateOnly(2026, 1, 1), new DateOnly(2028, 6, 15))),
            new ChargingStation(3, "CP-6003", "CHAdeMo-DC", new Period(new DateOnly(2026, 2, 1), new DateOnly(2027, 2, 1))),
            new ChargingStation(4, "CP-6004", "NACS-Ultra", new Period(new DateOnly(2026, 3, 15), new DateOnly(2029, 3, 15))),
            new ChargingStation(5, "CP-6005", "CCS2-Fleet", new Period(new DateOnly(2026, 5, 10), new DateOnly(2030, 5, 10))));

        await context.SaveChangesAsync(cancellationToken);
    }
}
