namespace ChargePoint.ChargingPlatform.u0123456789.Shared.Domain.Model.ValueObjects;

/// <summary>
///     Value object that represents a period of time between a start date and an end date.
/// </summary>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public record Period
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="Period" /> record.
    /// </summary>
    /// <param name="startDate">The start date of the period.</param>
    /// <param name="endDate">The end date of the period.</param>
    /// <exception cref="ArgumentException">
    ///     Thrown when the end date is earlier than the start date.
    /// </exception>
    public Period(DateOnly startDate, DateOnly endDate)
    {
        if (endDate < startDate)
            throw new ArgumentException("The end date must not be earlier than the start date.", nameof(endDate));
        StartDate = startDate;
        EndDate = endDate;
    }

    /// <summary>
    ///     Gets the start date of the period.
    /// </summary>
    public DateOnly StartDate { get; init; }

    /// <summary>
    ///     Gets the end date of the period.
    /// </summary>
    public DateOnly EndDate { get; init; }

    /// <summary>
    ///     Checks whether the given date is within the period, both ends included.
    /// </summary>
    /// <param name="date">The date to check.</param>
    /// <returns><c>true</c> if the date is within the period; otherwise, <c>false</c>.</returns>
    public bool Contains(DateOnly date)
    {
        return date >= StartDate && date <= EndDate;
    }
}
