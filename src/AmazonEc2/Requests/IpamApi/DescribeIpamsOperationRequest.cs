using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamApi;

/// <summary>
/// The inputs of the DescribeIpams operation.
/// </summary>
public sealed record DescribeIpamsOperationRequest
{
    public required ActionDescribeIpamsRequest Body { get; init; }
}
