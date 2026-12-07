using ChargePoint.ChargingPlatform.u0123456789.Backbone.Application.QueryServices;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.Aggregates;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.Queries;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Repositories;

namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Application.Internal.QueryServices;

/// <summary>
///     Represents the charging station query service in the EV Charging Management Platform.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
/// <param name="chargingStationRepository">
///     The <see cref="IChargingStationRepository" /> to use.
/// </param>
public class ChargingStationQueryService(IChargingStationRepository chargingStationRepository)
    : IChargingStationQueryService
{
    /// <inheritdoc />
    public async Task<IEnumerable<ChargingStation>> Handle(GetAllChargingStationsQuery query,
        CancellationToken cancellationToken)
    {
        return await chargingStationRepository.ListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ChargingStation?> Handle(GetChargingStationByIdQuery query, CancellationToken cancellationToken)
    {
        return await chargingStationRepository.FindByIdAsync(query.ChargingStationId, cancellationToken);
    }
}
