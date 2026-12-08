using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeIpamResourceDiscoveryAssociations operation.
/// </summary>
public sealed record DescribeIpamResourceDiscoveryAssociationsOperationRequest
{
    public required ActionDescribeIpamResourceDiscoveryAssociationsRequest Body { get; init; }
}
