namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Interfaces.Rest.Resources;

/// <summary>
///     Resource to create a charging session.
/// </summary>
/// <param name="StationId">The identifier of the charging station.</param>
/// <param name="EnergyDeliveredInKwh">The energy delivered in kWh.</param>
/// <param name="SessionStatus">The session status: InProgress, Completed or Cancelled.</param>
/// <param name="StartedAt">The start date and time (UTC) with the format yyyy-MM-dd HH:mm:ss.</param>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public record CreateChargingSessionResource(
    int StationId,
    decimal EnergyDeliveredInKwh,
    string? SessionStatus,
    string? StartedAt);
