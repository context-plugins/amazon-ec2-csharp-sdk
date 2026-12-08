using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerApi;

/// <summary>
/// The inputs of the ModifyRouteServer operation.
/// </summary>
public sealed record ModifyRouteServerOperationRequest
{
    public required ActionModifyRouteServerRequest Body { get; init; }
}
