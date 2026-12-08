using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetTransitGatewayRouteTableAssociations operation.
/// </summary>
public sealed record GetTransitGatewayRouteTableAssociationsOperationRequest
{
    public required ActionGetTransitGatewayRouteTableAssociationsRequest Body { get; init; }
}
