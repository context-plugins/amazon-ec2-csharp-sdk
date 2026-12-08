using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteTablePropagationApi;

/// <summary>
/// The inputs of the EnableTransitGatewayRouteTablePropagation operation.
/// </summary>
public sealed record EnableTransitGatewayRouteTablePropagationOperationRequest
{
    public required ActionEnableTransitGatewayRouteTablePropagationRequest Body { get; init; }
}
