using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerPeerApi;

/// <summary>
/// The inputs of the DeleteRouteServerPeer operation.
/// </summary>
public sealed record DeleteRouteServerPeerOperationRequest
{
    public required ActionDeleteRouteServerPeerRequest Body { get; init; }
}
