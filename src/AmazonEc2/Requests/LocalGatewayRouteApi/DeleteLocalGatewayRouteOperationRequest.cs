using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayRouteApi;

/// <summary>
/// The inputs of the DeleteLocalGatewayRoute operation.
/// </summary>
public sealed record DeleteLocalGatewayRouteOperationRequest
{
    public required ActionDeleteLocalGatewayRouteRequest Body { get; init; }
}
