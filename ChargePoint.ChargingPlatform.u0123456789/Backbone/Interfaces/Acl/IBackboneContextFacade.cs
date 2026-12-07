namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Interfaces.Acl;

/// <summary>
///     Facade for the backbone context
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public interface IBackboneContextFacade
{
    /// <summary>
    ///     Fetch the operational status of a charging station by its id
    /// </summary>
    /// <param name="chargingStationId">
    ///     The id of the charging station
    /// </param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    ///     The operational status of the charging station (Available or MaintenanceRequired) if found,
    ///     an empty string otherwise
    /// </returns>
    Task<string> FetchOperationalStatusByChargingStationId(int chargingStationId,
        CancellationToken cancellationToken);
}
