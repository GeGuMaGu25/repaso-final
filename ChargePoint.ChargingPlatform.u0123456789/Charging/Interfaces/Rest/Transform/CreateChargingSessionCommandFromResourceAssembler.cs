using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Commands;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Interfaces.Rest.Resources;

namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Interfaces.Rest.Transform;

/// <summary>
///     Assembler to create a <see cref="CreateChargingSessionCommand" /> from a
///     <see cref="CreateChargingSessionResource" />.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public static class CreateChargingSessionCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts a <see cref="CreateChargingSessionResource" /> to a <see cref="CreateChargingSessionCommand" />.
    /// </summary>
    /// <param name="resource">The <see cref="CreateChargingSessionResource" /> resource.</param>
    /// <returns>The <see cref="CreateChargingSessionCommand" /> command.</returns>
    public static CreateChargingSessionCommand ToCommandFromResource(CreateChargingSessionResource resource)
    {
        return new CreateChargingSessionCommand(
            resource.StationId,
            resource.EnergyDeliveredInKwh,
            resource.SessionStatus,
            resource.StartedAt);
    }
}
