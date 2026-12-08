using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamByoasn;

/// <summary>
/// The inputs of the DescribeIpamByoasn operation.
/// </summary>
public sealed record DescribeIpamByoasnOperationRequest
{
    public required ActionDescribeIpamByoasnRequest Body { get; init; }
}
