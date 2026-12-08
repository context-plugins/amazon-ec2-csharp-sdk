using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamDiscoveredPublicAddresses operation.
/// </summary>
public sealed record GetIpamDiscoveredPublicAddressesOperationRequest
{
    public required ActionGetIpamDiscoveredPublicAddressesRequest Body { get; init; }
}
