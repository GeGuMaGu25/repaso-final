using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.Aggregates;
using ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Repositories;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Charging station repository implementation
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
/// <param name="context">
///     The database context
/// </param>
public class ChargingStationRepository(AppDbContext context)
    : BaseRepository<ChargingStation>(context), IChargingStationRepository;
