namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Domain.Model.Queries;

/// <summary>
///     Query to get a charging station by its identifier.
/// </summary>
/// <param name="ChargingStationId">The identifier of the charging station.</param>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public record GetChargingStationByIdQuery(int ChargingStationId);
