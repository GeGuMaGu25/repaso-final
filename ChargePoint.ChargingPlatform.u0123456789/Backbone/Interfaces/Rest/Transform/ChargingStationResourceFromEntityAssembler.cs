using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.Aggregates;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Interfaces.Rest.Resources;

namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Interfaces.Rest.Transform;

/// <summary>
///     Assembler to create a <see cref="ChargingStationResource" /> from a <see cref="ChargingStation" /> entity.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public static class ChargingStationResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts a <see cref="ChargingStation" /> entity to a <see cref="ChargingStationResource" />.
    /// </summary>
    /// <param name="entity">The <see cref="ChargingStation" /> entity.</param>
    /// <returns>The <see cref="ChargingStationResource" /> resource.</returns>
    public static ChargingStationResource ToResourceFromEntity(ChargingStation entity)
    {
        return new ChargingStationResource(
            entity.Id,
            entity.SerialCode,
            entity.ConnectorModel,
            entity.WarrantyPeriod.StartDate.ToString("yyyy-MM-dd"),
            entity.WarrantyPeriod.EndDate.ToString("yyyy-MM-dd"),
            entity.ActiveSessionId,
            entity.OperationalStatus.ToString(),
            entity.IsReadyForCharging());
    }
}
