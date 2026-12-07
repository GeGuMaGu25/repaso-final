using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Aggregates;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Commands;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Application.Model;

namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Application.CommandServices;

/// <summary>
///     Represents the charging session command service in the EV Charging Management Platform.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public interface IChargingSessionCommandService
{
    /// <summary>
    ///     Handles the create charging session command.
    /// </summary>
    /// <param name="command">The <see cref="CreateChargingSessionCommand" /> command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="Result{T}" /> with the created <see cref="ChargingSession" />.</returns>
    Task<Result<ChargingSession>> Handle(CreateChargingSessionCommand command, CancellationToken cancellationToken);
}
