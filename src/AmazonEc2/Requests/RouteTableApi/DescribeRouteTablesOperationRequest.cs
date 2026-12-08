using AmazonEc2.Models;

namespace AmazonEc2.Requests.RouteTableApi;

/// <summary>
/// The inputs of the DescribeRouteTables operation.
/// </summary>
public sealed record DescribeRouteTablesOperationRequest
{
    public required ActionDescribeRouteTablesRequest Body { get; init; }
}
