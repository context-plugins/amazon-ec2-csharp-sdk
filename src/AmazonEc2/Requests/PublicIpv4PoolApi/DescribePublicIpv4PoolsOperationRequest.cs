using AmazonEc2.Models;

namespace AmazonEc2.Requests.PublicIpv4PoolApi;

/// <summary>
/// The inputs of the DescribePublicIpv4Pools operation.
/// </summary>
public sealed record DescribePublicIpv4PoolsOperationRequest
{
    public required ActionDescribePublicIpv4PoolsRequest Body { get; init; }
}
