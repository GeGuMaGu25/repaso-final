namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Commands;

/// <summary>
///     Command to create a charging session.
/// </summary>
/// <param name="StationId">The identifier of the charging station.</param>
/// <param name="EnergyDeliveredInKwh">The energy delivered in kWh.</param>
/// <param name="SessionStatus">The session status as text (InProgress, Completed or Cancelled).</param>
/// <param name="StartedAt">The start date and time as text, with the format yyyy-MM-dd HH:mm:ss (UTC).</param>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public record CreateChargingSessionCommand(
    int StationId,
    decimal EnergyDeliveredInKwh,
    string? SessionStatus,
    string? StartedAt);
