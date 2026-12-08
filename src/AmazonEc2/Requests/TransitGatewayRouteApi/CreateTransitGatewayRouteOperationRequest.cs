using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteApi;

/// <summary>
/// The inputs of the CreateTransitGatewayRoute operation.
/// </summary>
public sealed record CreateTransitGatewayRouteOperationRequest
{
    public required ActionCreateTransitGatewayRouteRequest Body { get; init; }
}
