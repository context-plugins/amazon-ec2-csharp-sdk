using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AllocateIpamPoolCidr operation.
/// </summary>
public sealed record AllocateIpamPoolCidrOperationRequest
{
    public required ActionAllocateIpamPoolCidrRequest Body { get; init; }
}
