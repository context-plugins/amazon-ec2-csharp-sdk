using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteApi;

/// <summary>
/// The inputs of the DeleteTransitGatewayRoute operation.
/// </summary>
public sealed record DeleteTransitGatewayRouteOperationRequest
{
    public required ActionDeleteTransitGatewayRouteRequest Body { get; init; }
}
