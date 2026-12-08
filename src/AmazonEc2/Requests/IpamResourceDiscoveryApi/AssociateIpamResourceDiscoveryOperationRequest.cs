using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamResourceDiscoveryApi;

/// <summary>
/// The inputs of the AssociateIpamResourceDiscovery operation.
/// </summary>
public sealed record AssociateIpamResourceDiscoveryOperationRequest
{
    public required ActionAssociateIpamResourceDiscoveryRequest Body { get; init; }
}
