using ChargePoint.ChargingPlatform.u0123456789.Shared.Domain.Model.Events;

namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Events;

/// <summary>
///     Domain event raised when a charging session is registered on a charging station.
/// </summary>
/// <param name="SessionId">The identifier of the registered charging session.</param>
/// <param name="StationId">The identifier of the charging station.</param>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public record SessionStartedEvent(int SessionId, int StationId) : IEvent;
