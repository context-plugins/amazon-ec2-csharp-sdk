using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteApi;

/// <summary>
/// The inputs of the SearchTransitGatewayRoutes operation.
/// </summary>
public sealed record SearchTransitGatewayRoutesOperationRequest
{
    public required ActionSearchTransitGatewayRoutesRequest Body { get; init; }
}
