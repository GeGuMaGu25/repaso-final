using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Model.Aggregates;
using ChargePoint.ChargingPlatform.u0123456789.Charging.Domain.Repositories;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using ChargePoint.ChargingPlatform.u0123456789.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ChargePoint.ChargingPlatform.u0123456789.Charging.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Charging session repository implementation
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
/// <param name="context">
///     The database context
/// </param>
public class ChargingSessionRepository(AppDbContext context)
    : BaseRepository<ChargingSession>(context), IChargingSessionRepository
{
    /// <inheritdoc />
    public async Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await Context.Set<ChargingSession>().AnyAsync(s => s.Id == id, cancellationToken);
    }
}
