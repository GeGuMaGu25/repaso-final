namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Interfaces.Rest.Resources;

/// <summary>
///     Resource that represents a charging session.
/// </summary>
/// <param name="Id">The identifier of the charging session.</param>
/// <param name="StationId">The identifier of the charging station.</param>
/// <param name="EnergyDeliveredInKwh">The energy delivered in kWh.</param>
/// <param name="SessionStatus">The session status.</param>
/// <param name="StartedAt">The start date and time (UTC) with the format yyyy-MM-dd HH:mm:ss.</param>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public record ChargingSessionResource(
    int Id,
    int StationId,
    decimal EnergyDeliveredInKwh,
    string SessionStatus,
    string StartedAt);
