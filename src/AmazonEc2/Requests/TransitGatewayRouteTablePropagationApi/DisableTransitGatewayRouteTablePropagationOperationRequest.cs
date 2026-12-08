using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteTablePropagationApi;

/// <summary>
/// The inputs of the DisableTransitGatewayRouteTablePropagation operation.
/// </summary>
public sealed record DisableTransitGatewayRouteTablePropagationOperationRequest
{
    public required ActionDisableTransitGatewayRouteTablePropagationRequest Body { get; init; }
}
