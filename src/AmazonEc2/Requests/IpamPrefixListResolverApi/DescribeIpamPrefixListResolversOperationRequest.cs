using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPrefixListResolverApi;

/// <summary>
/// The inputs of the DescribeIpamPrefixListResolvers operation.
/// </summary>
public sealed record DescribeIpamPrefixListResolversOperationRequest
{
    public required ActionDescribeIpamPrefixListResolversRequest Body { get; init; }
}
