using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayConnectPeerApi;

/// <summary>
/// The inputs of the DescribeTransitGatewayConnectPeers operation.
/// </summary>
public sealed record DescribeTransitGatewayConnectPeersOperationRequest
{
    public required ActionDescribeTransitGatewayConnectPeersRequest Body { get; init; }
}
