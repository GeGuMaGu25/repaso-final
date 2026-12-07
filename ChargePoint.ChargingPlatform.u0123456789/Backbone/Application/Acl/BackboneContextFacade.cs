using ChargePoint.ChargingPlatform.u0123456789.Backbone.Application.QueryServices;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.Queries;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Interfaces.Acl;

namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Application.Acl;

/// <summary>
///     Facade for the backbone context
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
/// <param name="chargingStationQueryService">
///     The charging station query service
/// </param>
public class BackboneContextFacade(IChargingStationQueryService chargingStationQueryService)
    : IBackboneContextFacade
{
    // inheritedDoc
    public async Task<string> FetchOperationalStatusByChargingStationId(int chargingStationId,
        CancellationToken cancellationToken)
    {
        var getChargingStationByIdQuery = new GetChargingStationByIdQuery(chargingStationId);
        var chargingStation = await chargingStationQueryService.Handle(getChargingStationByIdQuery, cancellationToken);
        return chargingStation?.OperationalStatus.ToString() ?? string.Empty;
    }
}
