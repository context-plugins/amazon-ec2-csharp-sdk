using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerEndpointApi;

/// <summary>
/// The inputs of the CreateRouteServerEndpoint operation.
/// </summary>
public sealed record CreateRouteServerEndpointOperationRequest
{
    public required ActionCreateRouteServerEndpointRequest Body { get; init; }
}
