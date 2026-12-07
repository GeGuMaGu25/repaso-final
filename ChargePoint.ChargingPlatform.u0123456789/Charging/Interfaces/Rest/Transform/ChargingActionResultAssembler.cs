using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Aggregates;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Application.Model;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Interfaces.Rest.ProblemDetails;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Resources.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Interfaces.Rest.Transform;

/// <summary>
///     Assembler to create action results from the results of the Charging bounded context.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public static class ChargingActionResultAssembler
{
    // --- Helper for transforming ChargingError to StatusCode ---
    private static int ToStatusCodeFromChargingError(ChargingError error)
    {
        return error switch
        {
            ChargingError.ChargingStationNotFound => StatusCodes.Status404NotFound,
            ChargingError.ChargingStationUnderMaintenance => StatusCodes.Status400BadRequest,
            ChargingError.InvalidSessionStatus => StatusCodes.Status400BadRequest,
            ChargingError.InvalidStartedAtFormat => StatusCodes.Status400BadRequest,
            ChargingError.StartedAtInFuture => StatusCodes.Status400BadRequest,
            ChargingError.InvalidEnergyDelivered => StatusCodes.Status400BadRequest,
            ChargingError.OperationCancelled => StatusCodes.Status409Conflict,
            ChargingError.DatabaseError => StatusCodes.Status500InternalServerError,
            ChargingError.InternalServerError => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status400BadRequest // Default
        };
    }

    // --- Specific Assembler Methods ---

    /// <summary>
    ///     Converts the result of the create charging session command into an action result.
    /// </summary>
    /// <param name="controller">The controller.</param>
    /// <param name="result">The result of the command.</param>
    /// <param name="errorLocalizer">The localizer of the error messages.</param>
    /// <param name="problemDetailsFactory">The problem details factory.</param>
    /// <param name="successAction">The action to run when the result is successful.</param>
    /// <returns>The action result.</returns>
    public static IActionResult ToActionResultFromCreateChargingSessionResult(
        ControllerBase controller,
        Result<ChargingSession> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<ChargingSession, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);

        var error = (ChargingError)result.Error!;
        var statusCode = ToStatusCodeFromChargingError(error);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error,
            errorLocalizer[$"{nameof(ChargingError)}.{error}"]);
    }
}
