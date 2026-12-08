using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteTableApi;

/// <summary>
/// The inputs of the DeleteTransitGatewayRouteTable operation.
/// </summary>
public sealed record DeleteTransitGatewayRouteTableOperationRequest
{
    public required ActionDeleteTransitGatewayRouteTableRequest Body { get; init; }
}
