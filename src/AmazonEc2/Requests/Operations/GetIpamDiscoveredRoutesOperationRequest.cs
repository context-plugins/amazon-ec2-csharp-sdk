using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamDiscoveredRoutes operation.
/// </summary>
public sealed record GetIpamDiscoveredRoutesOperationRequest
{
    public required ActionGetIpamDiscoveredRoutesRequest Body { get; init; }
}
