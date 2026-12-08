using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerPropagationApi;

/// <summary>
/// The inputs of the DisableRouteServerPropagation operation.
/// </summary>
public sealed record DisableRouteServerPropagationOperationRequest
{
    public required ActionDisableRouteServerPropagationRequest Body { get; init; }
}
