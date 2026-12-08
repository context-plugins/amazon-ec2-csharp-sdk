using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayRouteTableApi;

/// <summary>
/// The inputs of the DeleteLocalGatewayRouteTable operation.
/// </summary>
public sealed record DeleteLocalGatewayRouteTableOperationRequest
{
    public required ActionDeleteLocalGatewayRouteTableRequest Body { get; init; }
}
