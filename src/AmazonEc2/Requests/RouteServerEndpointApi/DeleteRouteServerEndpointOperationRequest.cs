using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerEndpointApi;

/// <summary>
/// The inputs of the DeleteRouteServerEndpoint operation.
/// </summary>
public sealed record DeleteRouteServerEndpointOperationRequest
{
    public required ActionDeleteRouteServerEndpointRequest Body { get; init; }
}
