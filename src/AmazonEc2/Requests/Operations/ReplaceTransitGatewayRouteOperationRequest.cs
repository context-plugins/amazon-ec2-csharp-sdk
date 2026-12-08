using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ReplaceTransitGatewayRoute operation.
/// </summary>
public sealed record ReplaceTransitGatewayRouteOperationRequest
{
    public required ActionReplaceTransitGatewayRouteRequest Body { get; init; }
}
