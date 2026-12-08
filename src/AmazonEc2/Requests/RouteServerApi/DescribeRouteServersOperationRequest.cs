using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteServerApi;

/// <summary>
/// The inputs of the DescribeRouteServers operation.
/// </summary>
public sealed record DescribeRouteServersOperationRequest
{
    public required ActionDescribeRouteServersRequest Body { get; init; }
}
