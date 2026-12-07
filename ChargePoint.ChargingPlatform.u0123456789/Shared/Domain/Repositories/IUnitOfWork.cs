namespace ChargePoint.ChargingPlatform.u0123456789.Shared.Domain.Repositories;

/// <summary>
///     Unit of work interface for all repositories
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    ///     Save changes to the repository
    /// </summary>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns></returns>
    Task CompleteAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Execute an operation within an atomic database transaction
    /// </summary>
    /// <remarks>
    ///     If a transaction is already in progress, the operation joins it.
    ///     Otherwise, a new transaction is committed when the operation succeeds and rolled back when it fails.
    /// </remarks>
    /// <param name="operation">The operation to execute</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns></returns>
    Task ExecuteInTransactionAsync(Func<Task> operation, CancellationToken cancellationToken = default);
}
