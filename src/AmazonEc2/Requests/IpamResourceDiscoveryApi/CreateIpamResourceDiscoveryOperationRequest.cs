using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamResourceDiscoveryApi;

/// <summary>
/// The inputs of the CreateIpamResourceDiscovery operation.
/// </summary>
public sealed record CreateIpamResourceDiscoveryOperationRequest
{
    public required ActionCreateIpamResourceDiscoveryRequest Body { get; init; }
}
