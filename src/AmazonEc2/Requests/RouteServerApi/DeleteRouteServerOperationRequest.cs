using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerApi;

/// <summary>
/// The inputs of the DeleteRouteServer operation.
/// </summary>
public sealed record DeleteRouteServerOperationRequest
{
    public required ActionDeleteRouteServerRequest Body { get; init; }
}
