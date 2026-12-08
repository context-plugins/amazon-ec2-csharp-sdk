using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerPropagationApi;

/// <summary>
/// The inputs of the GetRouteServerPropagations operation.
/// </summary>
public sealed record GetRouteServerPropagationsOperationRequest
{
    public required ActionGetRouteServerPropagationsRequest Body { get; init; }
}
