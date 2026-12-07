using ChargePoint.ChargingPlatform.u0123456789.Shared.Domain.Model.Entities;

namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.Aggregates;

/// <summary>
///     Audit information of the <see cref="ChargingStation" /> aggregate root.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public partial class ChargingStation : IAuditableEntity
{
    /// <inheritdoc />
    public DateTimeOffset? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? UpdatedAt { get; set; }
}
