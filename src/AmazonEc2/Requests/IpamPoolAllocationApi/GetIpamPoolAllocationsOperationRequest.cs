using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPoolAllocationApi;

/// <summary>
/// The inputs of the GetIpamPoolAllocations operation.
/// </summary>
public sealed record GetIpamPoolAllocationsOperationRequest
{
    public required ActionGetIpamPoolAllocationsRequest Body { get; init; }
}
