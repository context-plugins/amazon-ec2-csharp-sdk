using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayRouteTableApi;

/// <summary>
/// The inputs of the CreateLocalGatewayRouteTable operation.
/// </summary>
public sealed record CreateLocalGatewayRouteTableOperationRequest
{
    public required ActionCreateLocalGatewayRouteTableRequest Body { get; init; }
}
