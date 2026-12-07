using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Repositories;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Events;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Application.Internal.EventHandlers;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Domain.Repositories;

namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Application.Internal.EventHandlers;

/// <summary>
///     Event handler that responds to <see cref="SessionStartedEvent" /> in the Backbone bounded context.
///     Updates the active session of the charging station.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao.
///     It is idempotent: if the charging station already has the session as its active session, nothing changes.
///     It runs inside the transaction of the unit of work that dispatched the event, so the change
///     is persisted (or rolled back) together with the charging session.
/// </remarks>
/// <param name="chargingStationRepository">
///     The <see cref="IChargingStationRepository" /> to use.
/// </param>
/// <param name="unitOfWork">
///     The <see cref="IUnitOfWork" /> to use.
/// </param>
/// <param name="logger">
///     The logger.
/// </param>
public class SessionStartedEventHandler(
    IChargingStationRepository chargingStationRepository,
    IUnitOfWork unitOfWork,
    ILogger<SessionStartedEventHandler> logger)
    : IEventHandler<SessionStartedEvent>
{
    /// <inheritdoc />
    public async Task Handle(SessionStartedEvent domainEvent, CancellationToken cancellationToken)
    {
        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var chargingStation =
                await chargingStationRepository.FindByIdAsync(domainEvent.StationId, cancellationToken);
            if (chargingStation is null)
            {
                logger.LogWarning("Charging station {StationId} not found for session {SessionId}",
                    domainEvent.StationId, domainEvent.SessionId);
                return;
            }

            // Idempotency: the session was already assigned to the charging station
            if (chargingStation.ActiveSessionId == domainEvent.SessionId)
            {
                logger.LogInformation("Session {SessionId} is already active on charging station {StationId}",
                    domainEvent.SessionId, domainEvent.StationId);
                return;
            }

            chargingStation.AssignActiveSession(domainEvent.SessionId);
            chargingStationRepository.Update(chargingStation);

            logger.LogInformation("Session {SessionId} is now active on charging station {StationId}",
                domainEvent.SessionId, domainEvent.StationId);
        }, cancellationToken);
    }
}
