using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerApi;

/// <summary>
/// The inputs of the DisassociateRouteServer operation.
/// </summary>
public sealed record DisassociateRouteServerOperationRequest
{
    public required ActionDisassociateRouteServerRequest Body { get; init; }
}
