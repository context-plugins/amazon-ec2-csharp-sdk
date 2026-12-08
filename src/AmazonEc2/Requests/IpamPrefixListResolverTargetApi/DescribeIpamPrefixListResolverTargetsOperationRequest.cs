using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPrefixListResolverTargetApi;

/// <summary>
/// The inputs of the DescribeIpamPrefixListResolverTargets operation.
/// </summary>
public sealed record DescribeIpamPrefixListResolverTargetsOperationRequest
{
    public required ActionDescribeIpamPrefixListResolverTargetsRequest Body { get; init; }
}
