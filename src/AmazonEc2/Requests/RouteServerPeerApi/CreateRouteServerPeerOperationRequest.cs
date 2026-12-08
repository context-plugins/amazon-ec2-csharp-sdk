using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerPeerApi;

/// <summary>
/// The inputs of the CreateRouteServerPeer operation.
/// </summary>
public sealed record CreateRouteServerPeerOperationRequest
{
    public required ActionCreateRouteServerPeerRequest Body { get; init; }
}
