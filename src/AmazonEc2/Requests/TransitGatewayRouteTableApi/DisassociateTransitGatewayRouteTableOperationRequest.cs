using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayRouteTableApi;

/// <summary>
/// The inputs of the DisassociateTransitGatewayRouteTable operation.
/// </summary>
public sealed record DisassociateTransitGatewayRouteTableOperationRequest
{
    public required ActionDisassociateTransitGatewayRouteTableRequest Body { get; init; }
}
