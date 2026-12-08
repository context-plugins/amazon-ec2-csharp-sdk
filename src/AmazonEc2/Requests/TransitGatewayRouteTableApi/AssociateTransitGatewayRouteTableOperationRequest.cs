using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteTableApi;

/// <summary>
/// The inputs of the AssociateTransitGatewayRouteTable operation.
/// </summary>
public sealed record AssociateTransitGatewayRouteTableOperationRequest
{
    public required ActionAssociateTransitGatewayRouteTableRequest Body { get; init; }
}
