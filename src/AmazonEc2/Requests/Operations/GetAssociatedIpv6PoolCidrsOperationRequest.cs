using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetAssociatedIpv6PoolCidrs operation.
/// </summary>
public sealed record GetAssociatedIpv6PoolCidrsOperationRequest
{
    public required ActionGetAssociatedIpv6PoolCidrsRequest Body { get; init; }
}
