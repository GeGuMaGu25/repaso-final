using System.Globalization;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Interfaces.Acl;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Application.CommandServices;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Aggregates;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Commands;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.ValueObjects;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Repositories;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Application.Model;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Domain.Repositories;

namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Application.Internal.CommandServices;

/// <summary>
///     Represents the charging session command service in the EV Charging Management Platform.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
/// <param name="chargingSessionRepository">
///     The <see cref="IChargingSessionRepository" /> to use.
/// </param>
/// <param name="backboneContextFacade">
///     The <see cref="IBackboneContextFacade" /> (anti-corruption layer) to use.
/// </param>
/// <param name="unitOfWork">
///     The <see cref="IUnitOfWork" /> to use.
/// </param>
public class ChargingSessionCommandService(
    IChargingSessionRepository chargingSessionRepository,
    IBackboneContextFacade backboneContextFacade,
    IUnitOfWork unitOfWork)
    : IChargingSessionCommandService
{
    private const string StartedAtFormat = "yyyy-MM-dd HH:mm:ss";
    private const string MaintenanceRequiredStatus = "MaintenanceRequired";

    /// <inheritdoc />
    public async Task<Result<ChargingSession>> Handle(CreateChargingSessionCommand command,
        CancellationToken cancellationToken)
    {
        if (!TryParseSessionStatus(command.SessionStatus, out var sessionStatus))
            return Result<ChargingSession>.Failure(ChargingError.InvalidSessionStatus,
                "The session status must be one of: InProgress, Completed or Cancelled.");

        if (!TryParseStartedAt(command.StartedAt, out var startedAt))
            return Result<ChargingSession>.Failure(ChargingError.InvalidStartedAtFormat,
                $"The start date and time must have the format {StartedAtFormat}.");

        // Anti-corruption layer: check the operational status of the charging station in the Backbone context
        var operationalStatus =
            await backboneContextFacade.FetchOperationalStatusByChargingStationId(command.StationId,
                cancellationToken);
        if (string.IsNullOrEmpty(operationalStatus))
            return Result<ChargingSession>.Failure(ChargingError.ChargingStationNotFound,
                "The specified charging station was not found.");
        if (operationalStatus == MaintenanceRequiredStatus)
            return Result<ChargingSession>.Failure(ChargingError.ChargingStationUnderMaintenance,
                "The charging station requires maintenance, so the charging session cannot be registered.");

        ChargingSession chargingSession;
        try
        {
            chargingSession = new ChargingSession(command.StationId, command.EnergyDeliveredInKwh, sessionStatus,
                startedAt);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            return Result<ChargingSession>.Failure(ChargingError.InvalidEnergyDelivered, exception.Message);
        }
        catch (ArgumentException exception)
        {
            return Result<ChargingSession>.Failure(ChargingError.StartedAtInFuture, exception.Message);
        }

        // Register the charging session and emit the SessionStartedEvent within an atomic transaction
        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await chargingSessionRepository.AddAsync(chargingSession, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);

            // Idempotency: the event is emitted only once the session id exists
            if (!await chargingSessionRepository.ExistsByIdAsync(chargingSession.Id, cancellationToken))
                throw new InvalidOperationException("The charging session was not registered.");

            chargingSession.Start();
            await unitOfWork.CompleteAsync(cancellationToken);
        }, cancellationToken);

        // Return the created charging session
        return Result<ChargingSession>.Success(chargingSession);
    }

    /// <summary>
    ///     Converts the session status text into a <see cref="ESessionStatus" />, accepting only its names.
    /// </summary>
    /// <param name="sessionStatusText">The session status text to convert.</param>
    /// <param name="sessionStatus">The resulting <see cref="ESessionStatus" />.</param>
    /// <returns><c>true</c> if the session status text is valid; otherwise, <c>false</c>.</returns>
    private static bool TryParseSessionStatus(string? sessionStatusText, out ESessionStatus sessionStatus)
    {
        sessionStatus = default;
        if (string.IsNullOrWhiteSpace(sessionStatusText)) return false;
        var sessionStatusName = Enum.GetNames<ESessionStatus>()
            .FirstOrDefault(name => name.Equals(sessionStatusText.Trim(), StringComparison.OrdinalIgnoreCase));
        return sessionStatusName is not null && Enum.TryParse(sessionStatusName, out sessionStatus);
    }

    /// <summary>
    ///     Converts the start date and time text (yyyy-MM-dd HH:mm:ss, UTC) into a <see cref="DateTime" />.
    /// </summary>
    /// <param name="startedAtText">The start date and time text to convert.</param>
    /// <param name="startedAt">The resulting UTC <see cref="DateTime" />.</param>
    /// <returns><c>true</c> if the text has the expected format; otherwise, <c>false</c>.</returns>
    private static bool TryParseStartedAt(string? startedAtText, out DateTime startedAt)
    {
        startedAt = default;
        return !string.IsNullOrWhiteSpace(startedAtText) &&
               DateTime.TryParseExact(startedAtText.Trim(), StartedAtFormat, CultureInfo.InvariantCulture,
                   DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out startedAt);
    }
}
