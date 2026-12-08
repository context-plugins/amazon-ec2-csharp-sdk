using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayConnectApi;

/// <summary>
/// The inputs of the DeleteTransitGatewayConnect operation.
/// </summary>
public sealed record DeleteTransitGatewayConnectOperationRequest
{
    public required ActionDeleteTransitGatewayConnectRequest Body { get; init; }
}
