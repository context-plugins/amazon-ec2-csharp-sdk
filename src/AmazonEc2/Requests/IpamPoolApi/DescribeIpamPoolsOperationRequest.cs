using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPoolApi;

/// <summary>
/// The inputs of the DescribeIpamPools operation.
/// </summary>
public sealed record DescribeIpamPoolsOperationRequest
{
    public required ActionDescribeIpamPoolsRequest Body { get; init; }
}
