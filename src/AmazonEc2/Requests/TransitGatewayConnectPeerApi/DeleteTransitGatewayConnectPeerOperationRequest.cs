using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayConnectPeerApi;

/// <summary>
/// The inputs of the DeleteTransitGatewayConnectPeer operation.
/// </summary>
public sealed record DeleteTransitGatewayConnectPeerOperationRequest
{
    public required ActionDeleteTransitGatewayConnectPeerRequest Body { get; init; }
}
