using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamResourceDiscoveryApi;

/// <summary>
/// The inputs of the ModifyIpamResourceDiscovery operation.
/// </summary>
public sealed record ModifyIpamResourceDiscoveryOperationRequest
{
    public required ActionModifyIpamResourceDiscoveryRequest Body { get; init; }
}
