using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayConnectPeerApi;

/// <summary>
/// The inputs of the CreateTransitGatewayConnectPeer operation.
/// </summary>
public sealed record CreateTransitGatewayConnectPeerOperationRequest
{
    public required ActionCreateTransitGatewayConnectPeerRequest Body { get; init; }
}
