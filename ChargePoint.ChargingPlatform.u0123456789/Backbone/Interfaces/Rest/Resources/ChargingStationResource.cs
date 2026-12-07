namespace ChargePoint.ChargingPlatform.u0123456789.Backbone.Interfaces.Rest.Resources;

/// <summary>
///     Resource that represents a charging station.
/// </summary>
/// <param name="Id">The identifier of the charging station.</param>
/// <param name="SerialCode">The serial code of the charging station.</param>
/// <param name="ConnectorModel">The connector model of the charging station.</param>
/// <param name="WarrantyStartDate">The start date of the warranty period (yyyy-MM-dd).</param>
/// <param name="WarrantyEndDate">The end date of the warranty period (yyyy-MM-dd).</param>
/// <param name="ActiveSessionId">The identifier of the charging session in progress, if any.</param>
/// <param name="OperationalStatus">The calculated operational status of the charging station.</param>
/// <param name="IsReadyForCharging">Whether the charging station is ready for charging.</param>
/// <remarks>
///     Author: Gustavo Alonso Olivares Lao
/// </remarks>
public record ChargingStationResource(
    int Id,
    string SerialCode,
    string ConnectorModel,
    string WarrantyStartDate,
    string WarrantyEndDate,
    int? ActiveSessionId,
    string OperationalStatus,
    bool IsReadyForCharging);
