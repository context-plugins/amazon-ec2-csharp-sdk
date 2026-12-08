using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerApi;

/// <summary>
/// The inputs of the CreateRouteServer operation.
/// </summary>
public sealed record CreateRouteServerOperationRequest
{
    public required ActionCreateRouteServerRequest Body { get; init; }
}
