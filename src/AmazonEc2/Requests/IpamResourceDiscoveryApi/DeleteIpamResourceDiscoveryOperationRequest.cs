using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamResourceDiscoveryApi;

/// <summary>
/// The inputs of the DeleteIpamResourceDiscovery operation.
/// </summary>
public sealed record DeleteIpamResourceDiscoveryOperationRequest
{
    public required ActionDeleteIpamResourceDiscoveryRequest Body { get; init; }
}
