using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamDiscoveredResourceCidrs operation.
/// </summary>
public sealed record GetIpamDiscoveredResourceCidrsOperationRequest
{
    public required ActionGetIpamDiscoveredResourceCidrsRequest Body { get; init; }
}
