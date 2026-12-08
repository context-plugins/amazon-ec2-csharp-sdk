using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerPeerApi;

/// <summary>
/// The inputs of the DescribeRouteServerPeers operation.
/// </summary>
public sealed record DescribeRouteServerPeersOperationRequest
{
    public required ActionDescribeRouteServerPeersRequest Body { get; init; }
}
