using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.Aggregates;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.Queries;

namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Application.QueryServices;

/// <summary>
///     Represents the charging station query service in the EV Charging Management Platform.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public interface IChargingStationQueryService
{
    /// <summary>
    ///     Handles the get all charging stations query.
    /// </summary>
    /// <param name="query">The <see cref="GetAllChargingStationsQuery" /> query.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list of <see cref="ChargingStation" /> objects.</returns>
    Task<IEnumerable<ChargingStation>> Handle(GetAllChargingStationsQuery query, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles the get charging station by id query.
    /// </summary>
    /// <param name="query">The <see cref="GetChargingStationByIdQuery" /> query.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="ChargingStation" /> object if found; otherwise, null.</returns>
    Task<ChargingStation?> Handle(GetChargingStationByIdQuery query, CancellationToken cancellationToken);
}
