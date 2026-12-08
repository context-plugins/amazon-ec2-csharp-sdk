using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerApi;

/// <summary>
/// The inputs of the AssociateRouteServer operation.
/// </summary>
public sealed record AssociateRouteServerOperationRequest
{
    public required ActionAssociateRouteServerRequest Body { get; init; }
}
