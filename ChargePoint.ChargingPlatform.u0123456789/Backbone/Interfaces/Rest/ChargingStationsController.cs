using System.Net.Mime;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Application.QueryServices;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.Queries;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Interfaces.Rest.Resources;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;

namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Interfaces.Rest;

/// <summary>
///     Charging stations controller.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
/// <param name="chargingStationQueryService">
///     The <see cref="IChargingStationQueryService" /> to use.
/// </param>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Available Charging Station Endpoints.")]
public class ChargingStationsController(IChargingStationQueryService chargingStationQueryService) : ControllerBase
{
    /// <summary>
    ///     Gets all the charging stations.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list of charging station resources.</returns>
    [HttpGet]
    [EndpointSummary("Get All Charging Stations")]
    [EndpointDescription("Get all the charging stations, including their calculated operational status.")]
    [ProducesResponseType(typeof(IEnumerable<ChargingStationResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllChargingStations(CancellationToken cancellationToken)
    {
        var getAllChargingStationsQuery = new GetAllChargingStationsQuery();
        var chargingStations = await chargingStationQueryService.Handle(getAllChargingStationsQuery, cancellationToken);
        var chargingStationResources =
            chargingStations.Select(ChargingStationResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(chargingStationResources);
    }
}
