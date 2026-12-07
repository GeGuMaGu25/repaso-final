namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model;

/// <summary>
///     Errors of the Charging bounded context.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public enum ChargingError
{
    None,
    ChargingStationNotFound,
    ChargingStationUnderMaintenance,
    InvalidSessionStatus,
    InvalidStartedAtFormat,
    StartedAtInFuture,
    InvalidEnergyDelivered,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
