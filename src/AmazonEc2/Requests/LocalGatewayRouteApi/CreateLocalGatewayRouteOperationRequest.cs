using AmazonEc2.Models;

namespace AmazonEc2.Requests.LocalGatewayRouteApi;

/// <summary>
/// The inputs of the CreateLocalGatewayRoute operation.
/// </summary>
public sealed record CreateLocalGatewayRouteOperationRequest
{
    public required ActionCreateLocalGatewayRouteRequest Body { get; init; }
}
