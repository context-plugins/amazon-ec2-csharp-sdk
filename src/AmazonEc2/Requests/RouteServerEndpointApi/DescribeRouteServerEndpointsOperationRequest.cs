using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerEndpointApi;

/// <summary>
/// The inputs of the DescribeRouteServerEndpoints operation.
/// </summary>
public sealed record DescribeRouteServerEndpointsOperationRequest
{
    public required ActionDescribeRouteServerEndpointsRequest Body { get; init; }
}
