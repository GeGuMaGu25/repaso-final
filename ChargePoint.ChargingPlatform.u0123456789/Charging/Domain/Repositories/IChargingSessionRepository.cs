using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Aggregates;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Domain.Repositories;

namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Repositories;

/// <summary>
///     Represents the charging session repository in the EV Charging Management Platform.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public interface IChargingSessionRepository : IBaseRepository<ChargingSession>
{
    /// <summary>
    ///     Checks if a charging session with the given id exists.
    /// </summary>
    /// <param name="id">The id of the charging session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><c>true</c> if the charging session exists; otherwise, <c>false</c>.</returns>
    Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken);
}
