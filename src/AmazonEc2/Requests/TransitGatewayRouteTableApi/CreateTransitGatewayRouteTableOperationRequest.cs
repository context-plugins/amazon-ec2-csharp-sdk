using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteTableApi;

/// <summary>
/// The inputs of the CreateTransitGatewayRouteTable operation.
/// </summary>
public sealed record CreateTransitGatewayRouteTableOperationRequest
{
    public required ActionCreateTransitGatewayRouteTableRequest Body { get; init; }
}
