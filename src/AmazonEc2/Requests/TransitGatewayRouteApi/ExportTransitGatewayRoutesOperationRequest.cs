using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteApi;

/// <summary>
/// The inputs of the ExportTransitGatewayRoutes operation.
/// </summary>
public sealed record ExportTransitGatewayRoutesOperationRequest
{
    public required ActionExportTransitGatewayRoutesRequest Body { get; init; }
}
