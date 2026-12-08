using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerPropagationApi;

/// <summary>
/// The inputs of the EnableRouteServerPropagation operation.
/// </summary>
public sealed record EnableRouteServerPropagationOperationRequest
{
    public required ActionEnableRouteServerPropagationRequest Body { get; init; }
}
