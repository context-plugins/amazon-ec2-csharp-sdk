using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamPoolCidrs operation.
/// </summary>
public sealed record GetIpamPoolCidrsOperationRequest
{
    public required ActionGetIpamPoolCidrsRequest Body { get; init; }
}
