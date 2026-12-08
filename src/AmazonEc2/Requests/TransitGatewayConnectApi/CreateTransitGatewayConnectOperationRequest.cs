using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayConnectApi;

/// <summary>
/// The inputs of the CreateTransitGatewayConnect operation.
/// </summary>
public sealed record CreateTransitGatewayConnectOperationRequest
{
    public required ActionCreateTransitGatewayConnectRequest Body { get; init; }
}
