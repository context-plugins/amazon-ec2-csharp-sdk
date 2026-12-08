using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteTablePropagationApi;

/// <summary>
/// The inputs of the GetTransitGatewayRouteTablePropagations operation.
/// </summary>
public sealed record GetTransitGatewayRouteTablePropagationsOperationRequest
{
    public required ActionGetTransitGatewayRouteTablePropagationsRequest Body { get; init; }
}
