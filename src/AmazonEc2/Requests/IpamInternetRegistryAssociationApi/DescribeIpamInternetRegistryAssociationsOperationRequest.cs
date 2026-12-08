using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamInternetRegistryAssociationApi;

/// <summary>
/// The inputs of the DescribeIpamInternetRegistryAssociations operation.
/// </summary>
public sealed record DescribeIpamInternetRegistryAssociationsOperationRequest
{
    public required ActionDescribeIpamInternetRegistryAssociationsRequest Body { get; init; }
}
