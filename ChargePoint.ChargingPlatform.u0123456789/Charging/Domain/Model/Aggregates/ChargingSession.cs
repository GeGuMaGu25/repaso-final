using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Events;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.ValueObjects;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Domain.Model.Aggregates.Internal;

namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Aggregates;

/// <summary>
///     Represents a charging session aggregate root in the EV Charging Management Platform.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public partial class ChargingSession : AggregateRoot
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ChargingSession" /> class for Entity Framework Core.
    /// </summary>
    protected ChargingSession()
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ChargingSession" /> class.
    /// </summary>
    /// <param name="stationId">The identifier of the charging station.</param>
    /// <param name="energyDeliveredInKwh">The energy delivered in kWh.</param>
    /// <param name="sessionStatus">The session status.</param>
    /// <param name="startedAt">The start date and time (UTC).</param>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when the energy delivered is negative.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     Thrown when the start date and time is later than the current UTC date and time.
    /// </exception>
    public ChargingSession(int stationId, decimal energyDeliveredInKwh, ESessionStatus sessionStatus,
        DateTime startedAt)
    {
        if (energyDeliveredInKwh < decimal.Zero)
            throw new ArgumentOutOfRangeException(nameof(energyDeliveredInKwh),
                "The energy delivered in kWh must not be negative.");
        if (startedAt > DateTime.UtcNow)
            throw new ArgumentException("The start date and time must not be later than the current UTC date and time.",
                nameof(startedAt));
        StationId = stationId;
        EnergyDeliveredInKwh = energyDeliveredInKwh;
        SessionStatus = sessionStatus;
        StartedAt = startedAt;
    }

    /// <summary>
    ///     Gets the identifier of the charging session.
    /// </summary>
    public int Id { get; private set; }

    /// <summary>
    ///     Gets the identifier of the charging station.
    /// </summary>
    public int StationId { get; private set; }

    /// <summary>
    ///     Gets the energy delivered in kWh.
    /// </summary>
    public decimal EnergyDeliveredInKwh { get; private set; }

    /// <summary>
    ///     Gets the session status.
    /// </summary>
    public ESessionStatus SessionStatus { get; private set; }

    /// <summary>
    ///     Gets the start date and time (UTC).
    /// </summary>
    public DateTime StartedAt { get; private set; }

    /// <summary>
    ///     Records the <see cref="SessionStartedEvent" /> of the registered charging session.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when the charging session has not been persisted yet (it has no id).
    /// </exception>
    public void Start()
    {
        if (Id <= 0)
            throw new InvalidOperationException("The charging session must be registered before it is started.");
        AddDomainEvent(new SessionStartedEvent(Id, StationId));
    }
}
