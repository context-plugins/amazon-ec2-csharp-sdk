using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamResourceDiscoveryApi;

/// <summary>
/// The inputs of the DisassociateIpamResourceDiscovery operation.
/// </summary>
public sealed record DisassociateIpamResourceDiscoveryOperationRequest
{
    public required ActionDisassociateIpamResourceDiscoveryRequest Body { get; init; }
}
