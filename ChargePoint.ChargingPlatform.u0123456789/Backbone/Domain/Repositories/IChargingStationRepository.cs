using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.Aggregates;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Domain.Repositories;

namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Repositories;

/// <summary>
///     Represents the charging station repository in the EV Charging Management Platform.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public interface IChargingStationRepository : IBaseRepository<ChargingStation>
{
}
