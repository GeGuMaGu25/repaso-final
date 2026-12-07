using System.Globalization;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Aggregates;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Interfaces.Rest.Resources;

namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Interfaces.Rest.Transform;

/// <summary>
///     Assembler to create a <see cref="ChargingSessionResource" /> from a <see cref="ChargingSession" /> entity.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public static class ChargingSessionResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts a <see cref="ChargingSession" /> entity to a <see cref="ChargingSessionResource" />.
    /// </summary>
    /// <param name="entity">The <see cref="ChargingSession" /> entity.</param>
    /// <returns>The <see cref="ChargingSessionResource" /> resource.</returns>
    public static ChargingSessionResource ToResourceFromEntity(ChargingSession entity)
    {
        return new ChargingSessionResource(
            entity.Id,
            entity.StationId,
            entity.EnergyDeliveredInKwh,
            entity.SessionStatus.ToString(),
            entity.StartedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
    }
}
