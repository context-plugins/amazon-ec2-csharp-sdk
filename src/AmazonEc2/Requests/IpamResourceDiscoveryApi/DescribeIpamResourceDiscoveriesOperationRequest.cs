using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamResourceDiscoveryApi;

/// <summary>
/// The inputs of the DescribeIpamResourceDiscoveries operation.
/// </summary>
public sealed record DescribeIpamResourceDiscoveriesOperationRequest
{
    public required ActionDescribeIpamResourceDiscoveriesRequest Body { get; init; }
}
