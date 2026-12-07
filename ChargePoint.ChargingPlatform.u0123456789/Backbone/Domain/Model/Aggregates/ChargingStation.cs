using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.ValueObjects;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Domain.Model.Aggregates.Internal;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Domain.Model.ValueObjects;

namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.Aggregates;

/// <summary>
///     Represents a charging station aggregate root in the EV Charging Management Platform.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public partial class ChargingStation : AggregateRoot
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ChargingStation" /> class for Entity Framework Core.
    /// </summary>
    protected ChargingStation()
    {
        SerialCode = string.Empty;
        ConnectorModel = string.Empty;
        WarrantyPeriod = null!;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ChargingStation" /> class.
    /// </summary>
    /// <param name="id">The identifier of the charging station.</param>
    /// <param name="serialCode">The serial code of the charging station.</param>
    /// <param name="connectorModel">The connector model of the charging station.</param>
    /// <param name="warrantyPeriod">The warranty period of the charging station.</param>
    /// <exception cref="ArgumentException">
    ///     Thrown when the serial code or the connector model is null or blank.
    /// </exception>
    public ChargingStation(int id, string serialCode, string connectorModel, Period warrantyPeriod)
    {
        if (string.IsNullOrWhiteSpace(serialCode))
            throw new ArgumentException("The serial code must not be null or blank.", nameof(serialCode));
        if (string.IsNullOrWhiteSpace(connectorModel))
            throw new ArgumentException("The connector model must not be null or blank.", nameof(connectorModel));
        Id = id;
        SerialCode = serialCode;
        ConnectorModel = connectorModel;
        WarrantyPeriod = warrantyPeriod ?? throw new ArgumentNullException(nameof(warrantyPeriod));
    }

    /// <summary>
    ///     Gets the identifier of the charging station.
    /// </summary>
    public int Id { get; private set; }

    /// <summary>
    ///     Gets the serial code of the charging station.
    /// </summary>
    public string SerialCode { get; private set; }

    /// <summary>
    ///     Gets the connector model of the charging station.
    /// </summary>
    public string ConnectorModel { get; private set; }

    /// <summary>
    ///     Gets the warranty period of the charging station.
    /// </summary>
    public Period WarrantyPeriod { get; private set; }

    /// <summary>
    ///     Gets the identifier of the charging session in progress, if any.
    /// </summary>
    public int? ActiveSessionId { get; private set; }

    /// <summary>
    ///     Gets the operational status of the charging station.
    /// </summary>
    /// <remarks>
    ///     It is not persisted: it is calculated as an invariant. The station is
    ///     <see cref="EOperationalStatus.Available" /> while the current UTC date is within the warranty period;
    ///     otherwise, it is <see cref="EOperationalStatus.MaintenanceRequired" />.
    /// </remarks>
    public EOperationalStatus OperationalStatus =>
        WarrantyPeriod.Contains(DateOnly.FromDateTime(DateTime.UtcNow))
            ? EOperationalStatus.Available
            : EOperationalStatus.MaintenanceRequired;

    /// <summary>
    ///     Checks whether the charging station is ready for charging.
    /// </summary>
    /// <returns>
    ///     <c>false</c> while <see cref="ActiveSessionId" /> contains a value (a session is in progress);
    ///     otherwise, <c>true</c>.
    /// </returns>
    public bool IsReadyForCharging()
    {
        return !ActiveSessionId.HasValue;
    }

    /// <summary>
    ///     Assigns the charging session in progress to the charging station.
    /// </summary>
    /// <param name="sessionId">The identifier of the charging session in progress.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown when the session identifier is not greater than zero.
    /// </exception>
    public void AssignActiveSession(int sessionId)
    {
        if (sessionId <= 0)
            throw new ArgumentOutOfRangeException(nameof(sessionId), "The session id must be greater than zero.");
        ActiveSessionId = sessionId;
    }
}
