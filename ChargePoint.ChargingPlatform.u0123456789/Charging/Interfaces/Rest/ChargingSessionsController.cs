using System.Net.Mime;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Application.CommandServices;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Interfaces.Rest.Resources;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Interfaces.Rest.Transform;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Interfaces.Rest.ProblemDetails;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Resources.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Interfaces.Rest;

/// <summary>
///     Charging sessions controller.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
/// <param name="chargingSessionCommandService">
///     The <see cref="IChargingSessionCommandService" /> to use.
/// </param>
/// <param name="errorLocalizer">
///     The localizer of the error messages.
/// </param>
/// <param name="problemDetailsFactory">
///     The <see cref="ProblemDetailsFactory" /> to use.
/// </param>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Available Charging Session Endpoints.")]
public class ChargingSessionsController(
    IChargingSessionCommandService chargingSessionCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    /// <summary>
    ///     Creates a charging session.
    /// </summary>
    /// <param name="resource">The <see cref="CreateChargingSessionResource" /> resource.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created charging session resource.</returns>
    [HttpPost]
    [EndpointSummary("Create Charging Session")]
    [EndpointDescription(
        "Create a new charging session on an available charging station. The startedAt value must have the format yyyy-MM-dd HH:mm:ss (UTC) and the sessionStatus value must be InProgress, Completed or Cancelled.")]
    [ProducesResponseType(typeof(ChargingSessionResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateChargingSession(CreateChargingSessionResource resource,
        CancellationToken cancellationToken)
    {
        var createChargingSessionCommand =
            CreateChargingSessionCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await chargingSessionCommandService.Handle(createChargingSessionCommand, cancellationToken);

        return ChargingActionResultAssembler.ToActionResultFromCreateChargingSessionResult(
            this,
            result,
            errorLocalizer,
            problemDetailsFactory,
            createdChargingSession => StatusCode(StatusCodes.Status201Created,
                ChargingSessionResourceFromEntityAssembler.ToResourceFromEntity(createdChargingSession))
        );
    }
}
