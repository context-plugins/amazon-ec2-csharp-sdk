using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeIpv6Pools operation.
/// </summary>
public sealed record DescribeIpv6PoolsOperationRequest
{
    public required ActionDescribeIpv6PoolsRequest Body { get; init; }
}
